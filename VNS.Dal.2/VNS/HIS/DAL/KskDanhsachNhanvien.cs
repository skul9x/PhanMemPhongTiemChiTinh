using System;
using System.ComponentModel;
using System.Data;
using System.Threading;
using System.Web;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200013B RID: 315
	[Serializable]
	public class KskDanhsachNhanvien : ActiveRecord<KskDanhsachNhanvien>, IActiveRecord, IRecordBase
	{
		// Token: 0x06002A5F RID: 10847 RVA: 0x000A1A24 File Offset: 0x0009FC24
		public KskDanhsachNhanvien()
		{
			KskDanhsachNhanvien.SetSQLProps();
			this.InitSetDefaults();
			base.MarkNew();
		}

		// Token: 0x06002A60 RID: 10848 RVA: 0x000A1A43 File Offset: 0x0009FC43
		private void InitSetDefaults()
		{
			this.SetDefaults();
		}

		// Token: 0x06002A61 RID: 10849 RVA: 0x000A1A50 File Offset: 0x0009FC50
		public KskDanhsachNhanvien(bool useDatabaseDefaults)
		{
			KskDanhsachNhanvien.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x06002A62 RID: 10850 RVA: 0x000A1A82 File Offset: 0x0009FC82
		public KskDanhsachNhanvien(object keyID)
		{
			KskDanhsachNhanvien.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByKey(keyID);
		}

		// Token: 0x06002A63 RID: 10851 RVA: 0x000A1AA2 File Offset: 0x0009FCA2
		public KskDanhsachNhanvien(string columnName, object columnValue)
		{
			KskDanhsachNhanvien.SetSQLProps();
			this.InitSetDefaults();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x06002A64 RID: 10852 RVA: 0x000A1AC3 File Offset: 0x0009FCC3
		protected static void SetSQLProps()
		{
			KskDanhsachNhanvien.GetTableSchema();
		}

		// Token: 0x06002A65 RID: 10853 RVA: 0x000A1ACC File Offset: 0x0009FCCC
		public static Query CreateQuery()
		{
			return new Query(KskDanhsachNhanvien.Schema);
		}

		// Token: 0x1700108E RID: 4238
		// (get) Token: 0x06002A66 RID: 10854 RVA: 0x000A1AE8 File Offset: 0x0009FCE8
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<KskDanhsachNhanvien>.BaseSchema == null)
				{
					KskDanhsachNhanvien.SetSQLProps();
				}
				return RecordBase<KskDanhsachNhanvien>.BaseSchema;
			}
		}

		// Token: 0x06002A67 RID: 10855 RVA: 0x000A1B14 File Offset: 0x0009FD14
		private static void GetTableSchema()
		{
			if (!RecordBase<KskDanhsachNhanvien>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("ksk_danhsach_nhanvien", TableType.Table, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "IdNhanVien";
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
				tableColumn2.ColumnName = "MaNhanVien";
				tableColumn2.DataType = DbType.String;
				tableColumn2.MaxLength = 50;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = true;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				tableColumn2.DefaultSetting = "";
				tableColumn2.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "TenNhanVien";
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
				tableColumn4.ColumnName = "NamSinh";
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
				tableColumn5.ColumnName = "NgaySinh";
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
				tableColumn6.ColumnName = "GioiTinh";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 50;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = true;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				tableColumn6.DefaultSetting = "";
				tableColumn6.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "IdGioiTinh";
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
				tableColumn8.ColumnName = "NgheNghiep";
				tableColumn8.DataType = DbType.String;
				tableColumn8.MaxLength = 50;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				tableColumn8.DefaultSetting = "";
				tableColumn8.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "SoDienThoai";
				tableColumn9.DataType = DbType.String;
				tableColumn9.MaxLength = 20;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = true;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				tableColumn9.DefaultSetting = "";
				tableColumn9.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "CoQuan";
				tableColumn10.DataType = DbType.String;
				tableColumn10.MaxLength = 100;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				tableColumn10.DefaultSetting = "";
				tableColumn10.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "Email";
				tableColumn11.DataType = DbType.String;
				tableColumn11.MaxLength = 100;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				tableColumn11.DefaultSetting = "";
				tableColumn11.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "CMT";
				tableColumn12.DataType = DbType.String;
				tableColumn12.MaxLength = 20;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				tableColumn12.DefaultSetting = "";
				tableColumn12.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "DiaChi";
				tableColumn13.DataType = DbType.String;
				tableColumn13.MaxLength = 100;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				tableColumn13.DefaultSetting = "";
				tableColumn13.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "DanToc";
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
				tableColumn15.ColumnName = "TonGiao";
				tableColumn15.DataType = DbType.String;
				tableColumn15.MaxLength = 30;
				tableColumn15.AutoIncrement = false;
				tableColumn15.IsNullable = true;
				tableColumn15.IsPrimaryKey = false;
				tableColumn15.IsForeignKey = false;
				tableColumn15.IsReadOnly = false;
				tableColumn15.DefaultSetting = "";
				tableColumn15.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "NguoiTiepDon";
				tableColumn16.DataType = DbType.String;
				tableColumn16.MaxLength = 30;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = true;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				tableColumn16.DefaultSetting = "";
				tableColumn16.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "NgayTao";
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
				tableColumn18.ColumnName = "NguoiTao";
				tableColumn18.DataType = DbType.String;
				tableColumn18.MaxLength = 30;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = true;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				tableColumn18.DefaultSetting = "";
				tableColumn18.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn18);
				TableSchema.TableColumn tableColumn19 = new TableSchema.TableColumn(table);
				tableColumn19.ColumnName = "NgaySua";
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
				tableColumn20.ColumnName = "NguoiSua";
				tableColumn20.DataType = DbType.String;
				tableColumn20.MaxLength = 30;
				tableColumn20.AutoIncrement = false;
				tableColumn20.IsNullable = true;
				tableColumn20.IsPrimaryKey = false;
				tableColumn20.IsForeignKey = false;
				tableColumn20.IsReadOnly = false;
				tableColumn20.DefaultSetting = "";
				tableColumn20.ForeignKeyTableName = "";
				table.Columns.Add(tableColumn20);
				RecordBase<KskDanhsachNhanvien>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("ksk_danhsach_nhanvien", table);
			}
		}

		// Token: 0x1700108F RID: 4239
		// (get) Token: 0x06002A68 RID: 10856 RVA: 0x000A252C File Offset: 0x000A072C
		// (set) Token: 0x06002A69 RID: 10857 RVA: 0x000A2549 File Offset: 0x000A0749
		[Bindable(true)]
		[XmlAttribute("IdNhanVien")]
		public long IdNhanVien
		{
			get
			{
				return base.GetColumnValue<long>(KskDanhsachNhanvien.Columns.IdNhanVien);
			}
			set
			{
				base.SetColumnValue(KskDanhsachNhanvien.Columns.IdNhanVien, value);
			}
		}

		// Token: 0x17001090 RID: 4240
		// (get) Token: 0x06002A6A RID: 10858 RVA: 0x000A2560 File Offset: 0x000A0760
		// (set) Token: 0x06002A6B RID: 10859 RVA: 0x000A257D File Offset: 0x000A077D
		[XmlAttribute("MaNhanVien")]
		[Bindable(true)]
		public string MaNhanVien
		{
			get
			{
				return base.GetColumnValue<string>(KskDanhsachNhanvien.Columns.MaNhanVien);
			}
			set
			{
				base.SetColumnValue(KskDanhsachNhanvien.Columns.MaNhanVien, value);
			}
		}

		// Token: 0x17001091 RID: 4241
		// (get) Token: 0x06002A6C RID: 10860 RVA: 0x000A2590 File Offset: 0x000A0790
		// (set) Token: 0x06002A6D RID: 10861 RVA: 0x000A25AD File Offset: 0x000A07AD
		[XmlAttribute("TenNhanVien")]
		[Bindable(true)]
		public string TenNhanVien
		{
			get
			{
				return base.GetColumnValue<string>(KskDanhsachNhanvien.Columns.TenNhanVien);
			}
			set
			{
				base.SetColumnValue(KskDanhsachNhanvien.Columns.TenNhanVien, value);
			}
		}

		// Token: 0x17001092 RID: 4242
		// (get) Token: 0x06002A6E RID: 10862 RVA: 0x000A25C0 File Offset: 0x000A07C0
		// (set) Token: 0x06002A6F RID: 10863 RVA: 0x000A25DD File Offset: 0x000A07DD
		[XmlAttribute("NamSinh")]
		[Bindable(true)]
		public short? NamSinh
		{
			get
			{
				return base.GetColumnValue<short?>(KskDanhsachNhanvien.Columns.NamSinh);
			}
			set
			{
				base.SetColumnValue(KskDanhsachNhanvien.Columns.NamSinh, value);
			}
		}

		// Token: 0x17001093 RID: 4243
		// (get) Token: 0x06002A70 RID: 10864 RVA: 0x000A25F4 File Offset: 0x000A07F4
		// (set) Token: 0x06002A71 RID: 10865 RVA: 0x000A2611 File Offset: 0x000A0811
		[Bindable(true)]
		[XmlAttribute("NgaySinh")]
		public DateTime? NgaySinh
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KskDanhsachNhanvien.Columns.NgaySinh);
			}
			set
			{
				base.SetColumnValue(KskDanhsachNhanvien.Columns.NgaySinh, value);
			}
		}

		// Token: 0x17001094 RID: 4244
		// (get) Token: 0x06002A72 RID: 10866 RVA: 0x000A2628 File Offset: 0x000A0828
		// (set) Token: 0x06002A73 RID: 10867 RVA: 0x000A2645 File Offset: 0x000A0845
		[Bindable(true)]
		[XmlAttribute("GioiTinh")]
		public string GioiTinh
		{
			get
			{
				return base.GetColumnValue<string>(KskDanhsachNhanvien.Columns.GioiTinh);
			}
			set
			{
				base.SetColumnValue(KskDanhsachNhanvien.Columns.GioiTinh, value);
			}
		}

		// Token: 0x17001095 RID: 4245
		// (get) Token: 0x06002A74 RID: 10868 RVA: 0x000A2658 File Offset: 0x000A0858
		// (set) Token: 0x06002A75 RID: 10869 RVA: 0x000A2675 File Offset: 0x000A0875
		[XmlAttribute("IdGioiTinh")]
		[Bindable(true)]
		public byte? IdGioiTinh
		{
			get
			{
				return base.GetColumnValue<byte?>(KskDanhsachNhanvien.Columns.IdGioiTinh);
			}
			set
			{
				base.SetColumnValue(KskDanhsachNhanvien.Columns.IdGioiTinh, value);
			}
		}

		// Token: 0x17001096 RID: 4246
		// (get) Token: 0x06002A76 RID: 10870 RVA: 0x000A268C File Offset: 0x000A088C
		// (set) Token: 0x06002A77 RID: 10871 RVA: 0x000A26A9 File Offset: 0x000A08A9
		[XmlAttribute("NgheNghiep")]
		[Bindable(true)]
		public string NgheNghiep
		{
			get
			{
				return base.GetColumnValue<string>(KskDanhsachNhanvien.Columns.NgheNghiep);
			}
			set
			{
				base.SetColumnValue(KskDanhsachNhanvien.Columns.NgheNghiep, value);
			}
		}

		// Token: 0x17001097 RID: 4247
		// (get) Token: 0x06002A78 RID: 10872 RVA: 0x000A26BC File Offset: 0x000A08BC
		// (set) Token: 0x06002A79 RID: 10873 RVA: 0x000A26D9 File Offset: 0x000A08D9
		[Bindable(true)]
		[XmlAttribute("SoDienThoai")]
		public string SoDienThoai
		{
			get
			{
				return base.GetColumnValue<string>(KskDanhsachNhanvien.Columns.SoDienThoai);
			}
			set
			{
				base.SetColumnValue(KskDanhsachNhanvien.Columns.SoDienThoai, value);
			}
		}

		// Token: 0x17001098 RID: 4248
		// (get) Token: 0x06002A7A RID: 10874 RVA: 0x000A26EC File Offset: 0x000A08EC
		// (set) Token: 0x06002A7B RID: 10875 RVA: 0x000A2709 File Offset: 0x000A0909
		[XmlAttribute("CoQuan")]
		[Bindable(true)]
		public string CoQuan
		{
			get
			{
				return base.GetColumnValue<string>(KskDanhsachNhanvien.Columns.CoQuan);
			}
			set
			{
				base.SetColumnValue(KskDanhsachNhanvien.Columns.CoQuan, value);
			}
		}

		// Token: 0x17001099 RID: 4249
		// (get) Token: 0x06002A7C RID: 10876 RVA: 0x000A271C File Offset: 0x000A091C
		// (set) Token: 0x06002A7D RID: 10877 RVA: 0x000A2739 File Offset: 0x000A0939
		[Bindable(true)]
		[XmlAttribute("Email")]
		public string Email
		{
			get
			{
				return base.GetColumnValue<string>(KskDanhsachNhanvien.Columns.Email);
			}
			set
			{
				base.SetColumnValue(KskDanhsachNhanvien.Columns.Email, value);
			}
		}

		// Token: 0x1700109A RID: 4250
		// (get) Token: 0x06002A7E RID: 10878 RVA: 0x000A274C File Offset: 0x000A094C
		// (set) Token: 0x06002A7F RID: 10879 RVA: 0x000A2769 File Offset: 0x000A0969
		[Bindable(true)]
		[XmlAttribute("Cmt")]
		public string Cmt
		{
			get
			{
				return base.GetColumnValue<string>(KskDanhsachNhanvien.Columns.Cmt);
			}
			set
			{
				base.SetColumnValue(KskDanhsachNhanvien.Columns.Cmt, value);
			}
		}

		// Token: 0x1700109B RID: 4251
		// (get) Token: 0x06002A80 RID: 10880 RVA: 0x000A277C File Offset: 0x000A097C
		// (set) Token: 0x06002A81 RID: 10881 RVA: 0x000A2799 File Offset: 0x000A0999
		[Bindable(true)]
		[XmlAttribute("DiaChi")]
		public string DiaChi
		{
			get
			{
				return base.GetColumnValue<string>(KskDanhsachNhanvien.Columns.DiaChi);
			}
			set
			{
				base.SetColumnValue(KskDanhsachNhanvien.Columns.DiaChi, value);
			}
		}

		// Token: 0x1700109C RID: 4252
		// (get) Token: 0x06002A82 RID: 10882 RVA: 0x000A27AC File Offset: 0x000A09AC
		// (set) Token: 0x06002A83 RID: 10883 RVA: 0x000A27C9 File Offset: 0x000A09C9
		[Bindable(true)]
		[XmlAttribute("DanToc")]
		public string DanToc
		{
			get
			{
				return base.GetColumnValue<string>(KskDanhsachNhanvien.Columns.DanToc);
			}
			set
			{
				base.SetColumnValue(KskDanhsachNhanvien.Columns.DanToc, value);
			}
		}

		// Token: 0x1700109D RID: 4253
		// (get) Token: 0x06002A84 RID: 10884 RVA: 0x000A27DC File Offset: 0x000A09DC
		// (set) Token: 0x06002A85 RID: 10885 RVA: 0x000A27F9 File Offset: 0x000A09F9
		[Bindable(true)]
		[XmlAttribute("TonGiao")]
		public string TonGiao
		{
			get
			{
				return base.GetColumnValue<string>(KskDanhsachNhanvien.Columns.TonGiao);
			}
			set
			{
				base.SetColumnValue(KskDanhsachNhanvien.Columns.TonGiao, value);
			}
		}

		// Token: 0x1700109E RID: 4254
		// (get) Token: 0x06002A86 RID: 10886 RVA: 0x000A280C File Offset: 0x000A0A0C
		// (set) Token: 0x06002A87 RID: 10887 RVA: 0x000A2829 File Offset: 0x000A0A29
		[XmlAttribute("NguoiTiepDon")]
		[Bindable(true)]
		public string NguoiTiepDon
		{
			get
			{
				return base.GetColumnValue<string>(KskDanhsachNhanvien.Columns.NguoiTiepDon);
			}
			set
			{
				base.SetColumnValue(KskDanhsachNhanvien.Columns.NguoiTiepDon, value);
			}
		}

		// Token: 0x1700109F RID: 4255
		// (get) Token: 0x06002A88 RID: 10888 RVA: 0x000A283C File Offset: 0x000A0A3C
		// (set) Token: 0x06002A89 RID: 10889 RVA: 0x000A2859 File Offset: 0x000A0A59
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime? NgayTao
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KskDanhsachNhanvien.Columns.NgayTao);
			}
			set
			{
				base.SetColumnValue(KskDanhsachNhanvien.Columns.NgayTao, value);
			}
		}

		// Token: 0x170010A0 RID: 4256
		// (get) Token: 0x06002A8A RID: 10890 RVA: 0x000A2870 File Offset: 0x000A0A70
		// (set) Token: 0x06002A8B RID: 10891 RVA: 0x000A288D File Offset: 0x000A0A8D
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return base.GetColumnValue<string>(KskDanhsachNhanvien.Columns.NguoiTao);
			}
			set
			{
				base.SetColumnValue(KskDanhsachNhanvien.Columns.NguoiTao, value);
			}
		}

		// Token: 0x170010A1 RID: 4257
		// (get) Token: 0x06002A8C RID: 10892 RVA: 0x000A28A0 File Offset: 0x000A0AA0
		// (set) Token: 0x06002A8D RID: 10893 RVA: 0x000A28BD File Offset: 0x000A0ABD
		[XmlAttribute("NgaySua")]
		[Bindable(true)]
		public DateTime? NgaySua
		{
			get
			{
				return base.GetColumnValue<DateTime?>(KskDanhsachNhanvien.Columns.NgaySua);
			}
			set
			{
				base.SetColumnValue(KskDanhsachNhanvien.Columns.NgaySua, value);
			}
		}

		// Token: 0x170010A2 RID: 4258
		// (get) Token: 0x06002A8E RID: 10894 RVA: 0x000A28D4 File Offset: 0x000A0AD4
		// (set) Token: 0x06002A8F RID: 10895 RVA: 0x000A28F1 File Offset: 0x000A0AF1
		[XmlAttribute("NguoiSua")]
		[Bindable(true)]
		public string NguoiSua
		{
			get
			{
				return base.GetColumnValue<string>(KskDanhsachNhanvien.Columns.NguoiSua);
			}
			set
			{
				base.SetColumnValue(KskDanhsachNhanvien.Columns.NguoiSua, value);
			}
		}

		// Token: 0x06002A90 RID: 10896 RVA: 0x000A2904 File Offset: 0x000A0B04
		public static void Insert(string varMaNhanVien, string varTenNhanVien, short? varNamSinh, DateTime? varNgaySinh, string varGioiTinh, byte? varIdGioiTinh, string varNgheNghiep, string varSoDienThoai, string varCoQuan, string varEmail, string varCmt, string varDiaChi, string varDanToc, string varTonGiao, string varNguoiTiepDon, DateTime? varNgayTao, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua)
		{
			KskDanhsachNhanvien kskDanhsachNhanvien = new KskDanhsachNhanvien();
			kskDanhsachNhanvien.MaNhanVien = varMaNhanVien;
			kskDanhsachNhanvien.TenNhanVien = varTenNhanVien;
			kskDanhsachNhanvien.NamSinh = varNamSinh;
			kskDanhsachNhanvien.NgaySinh = varNgaySinh;
			kskDanhsachNhanvien.GioiTinh = varGioiTinh;
			kskDanhsachNhanvien.IdGioiTinh = varIdGioiTinh;
			kskDanhsachNhanvien.NgheNghiep = varNgheNghiep;
			kskDanhsachNhanvien.SoDienThoai = varSoDienThoai;
			kskDanhsachNhanvien.CoQuan = varCoQuan;
			kskDanhsachNhanvien.Email = varEmail;
			kskDanhsachNhanvien.Cmt = varCmt;
			kskDanhsachNhanvien.DiaChi = varDiaChi;
			kskDanhsachNhanvien.DanToc = varDanToc;
			kskDanhsachNhanvien.TonGiao = varTonGiao;
			kskDanhsachNhanvien.NguoiTiepDon = varNguoiTiepDon;
			kskDanhsachNhanvien.NgayTao = varNgayTao;
			kskDanhsachNhanvien.NguoiTao = varNguoiTao;
			kskDanhsachNhanvien.NgaySua = varNgaySua;
			kskDanhsachNhanvien.NguoiSua = varNguoiSua;
			if (HttpContext.Current != null)
			{
				kskDanhsachNhanvien.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kskDanhsachNhanvien.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x06002A91 RID: 10897 RVA: 0x000A2A00 File Offset: 0x000A0C00
		public static void Update(long varIdNhanVien, string varMaNhanVien, string varTenNhanVien, short? varNamSinh, DateTime? varNgaySinh, string varGioiTinh, byte? varIdGioiTinh, string varNgheNghiep, string varSoDienThoai, string varCoQuan, string varEmail, string varCmt, string varDiaChi, string varDanToc, string varTonGiao, string varNguoiTiepDon, DateTime? varNgayTao, string varNguoiTao, DateTime? varNgaySua, string varNguoiSua)
		{
			KskDanhsachNhanvien kskDanhsachNhanvien = new KskDanhsachNhanvien();
			kskDanhsachNhanvien.IdNhanVien = varIdNhanVien;
			kskDanhsachNhanvien.MaNhanVien = varMaNhanVien;
			kskDanhsachNhanvien.TenNhanVien = varTenNhanVien;
			kskDanhsachNhanvien.NamSinh = varNamSinh;
			kskDanhsachNhanvien.NgaySinh = varNgaySinh;
			kskDanhsachNhanvien.GioiTinh = varGioiTinh;
			kskDanhsachNhanvien.IdGioiTinh = varIdGioiTinh;
			kskDanhsachNhanvien.NgheNghiep = varNgheNghiep;
			kskDanhsachNhanvien.SoDienThoai = varSoDienThoai;
			kskDanhsachNhanvien.CoQuan = varCoQuan;
			kskDanhsachNhanvien.Email = varEmail;
			kskDanhsachNhanvien.Cmt = varCmt;
			kskDanhsachNhanvien.DiaChi = varDiaChi;
			kskDanhsachNhanvien.DanToc = varDanToc;
			kskDanhsachNhanvien.TonGiao = varTonGiao;
			kskDanhsachNhanvien.NguoiTiepDon = varNguoiTiepDon;
			kskDanhsachNhanvien.NgayTao = varNgayTao;
			kskDanhsachNhanvien.NguoiTao = varNguoiTao;
			kskDanhsachNhanvien.NgaySua = varNgaySua;
			kskDanhsachNhanvien.NguoiSua = varNguoiSua;
			kskDanhsachNhanvien.IsNew = false;
			if (HttpContext.Current != null)
			{
				kskDanhsachNhanvien.Save(HttpContext.Current.User.Identity.Name);
			}
			else
			{
				kskDanhsachNhanvien.Save(Thread.CurrentPrincipal.Identity.Name);
			}
		}

		// Token: 0x170010A3 RID: 4259
		// (get) Token: 0x06002A92 RID: 10898 RVA: 0x000A2B0C File Offset: 0x000A0D0C
		public static TableSchema.TableColumn IdNhanVienColumn
		{
			get
			{
				return KskDanhsachNhanvien.Schema.Columns[0];
			}
		}

		// Token: 0x170010A4 RID: 4260
		// (get) Token: 0x06002A93 RID: 10899 RVA: 0x000A2B30 File Offset: 0x000A0D30
		public static TableSchema.TableColumn MaNhanVienColumn
		{
			get
			{
				return KskDanhsachNhanvien.Schema.Columns[1];
			}
		}

		// Token: 0x170010A5 RID: 4261
		// (get) Token: 0x06002A94 RID: 10900 RVA: 0x000A2B54 File Offset: 0x000A0D54
		public static TableSchema.TableColumn TenNhanVienColumn
		{
			get
			{
				return KskDanhsachNhanvien.Schema.Columns[2];
			}
		}

		// Token: 0x170010A6 RID: 4262
		// (get) Token: 0x06002A95 RID: 10901 RVA: 0x000A2B78 File Offset: 0x000A0D78
		public static TableSchema.TableColumn NamSinhColumn
		{
			get
			{
				return KskDanhsachNhanvien.Schema.Columns[3];
			}
		}

		// Token: 0x170010A7 RID: 4263
		// (get) Token: 0x06002A96 RID: 10902 RVA: 0x000A2B9C File Offset: 0x000A0D9C
		public static TableSchema.TableColumn NgaySinhColumn
		{
			get
			{
				return KskDanhsachNhanvien.Schema.Columns[4];
			}
		}

		// Token: 0x170010A8 RID: 4264
		// (get) Token: 0x06002A97 RID: 10903 RVA: 0x000A2BC0 File Offset: 0x000A0DC0
		public static TableSchema.TableColumn GioiTinhColumn
		{
			get
			{
				return KskDanhsachNhanvien.Schema.Columns[5];
			}
		}

		// Token: 0x170010A9 RID: 4265
		// (get) Token: 0x06002A98 RID: 10904 RVA: 0x000A2BE4 File Offset: 0x000A0DE4
		public static TableSchema.TableColumn IdGioiTinhColumn
		{
			get
			{
				return KskDanhsachNhanvien.Schema.Columns[6];
			}
		}

		// Token: 0x170010AA RID: 4266
		// (get) Token: 0x06002A99 RID: 10905 RVA: 0x000A2C08 File Offset: 0x000A0E08
		public static TableSchema.TableColumn NgheNghiepColumn
		{
			get
			{
				return KskDanhsachNhanvien.Schema.Columns[7];
			}
		}

		// Token: 0x170010AB RID: 4267
		// (get) Token: 0x06002A9A RID: 10906 RVA: 0x000A2C2C File Offset: 0x000A0E2C
		public static TableSchema.TableColumn SoDienThoaiColumn
		{
			get
			{
				return KskDanhsachNhanvien.Schema.Columns[8];
			}
		}

		// Token: 0x170010AC RID: 4268
		// (get) Token: 0x06002A9B RID: 10907 RVA: 0x000A2C50 File Offset: 0x000A0E50
		public static TableSchema.TableColumn CoQuanColumn
		{
			get
			{
				return KskDanhsachNhanvien.Schema.Columns[9];
			}
		}

		// Token: 0x170010AD RID: 4269
		// (get) Token: 0x06002A9C RID: 10908 RVA: 0x000A2C74 File Offset: 0x000A0E74
		public static TableSchema.TableColumn EmailColumn
		{
			get
			{
				return KskDanhsachNhanvien.Schema.Columns[10];
			}
		}

		// Token: 0x170010AE RID: 4270
		// (get) Token: 0x06002A9D RID: 10909 RVA: 0x000A2C98 File Offset: 0x000A0E98
		public static TableSchema.TableColumn CmtColumn
		{
			get
			{
				return KskDanhsachNhanvien.Schema.Columns[11];
			}
		}

		// Token: 0x170010AF RID: 4271
		// (get) Token: 0x06002A9E RID: 10910 RVA: 0x000A2CBC File Offset: 0x000A0EBC
		public static TableSchema.TableColumn DiaChiColumn
		{
			get
			{
				return KskDanhsachNhanvien.Schema.Columns[12];
			}
		}

		// Token: 0x170010B0 RID: 4272
		// (get) Token: 0x06002A9F RID: 10911 RVA: 0x000A2CE0 File Offset: 0x000A0EE0
		public static TableSchema.TableColumn DanTocColumn
		{
			get
			{
				return KskDanhsachNhanvien.Schema.Columns[13];
			}
		}

		// Token: 0x170010B1 RID: 4273
		// (get) Token: 0x06002AA0 RID: 10912 RVA: 0x000A2D04 File Offset: 0x000A0F04
		public static TableSchema.TableColumn TonGiaoColumn
		{
			get
			{
				return KskDanhsachNhanvien.Schema.Columns[14];
			}
		}

		// Token: 0x170010B2 RID: 4274
		// (get) Token: 0x06002AA1 RID: 10913 RVA: 0x000A2D28 File Offset: 0x000A0F28
		public static TableSchema.TableColumn NguoiTiepDonColumn
		{
			get
			{
				return KskDanhsachNhanvien.Schema.Columns[15];
			}
		}

		// Token: 0x170010B3 RID: 4275
		// (get) Token: 0x06002AA2 RID: 10914 RVA: 0x000A2D4C File Offset: 0x000A0F4C
		public static TableSchema.TableColumn NgayTaoColumn
		{
			get
			{
				return KskDanhsachNhanvien.Schema.Columns[16];
			}
		}

		// Token: 0x170010B4 RID: 4276
		// (get) Token: 0x06002AA3 RID: 10915 RVA: 0x000A2D70 File Offset: 0x000A0F70
		public static TableSchema.TableColumn NguoiTaoColumn
		{
			get
			{
				return KskDanhsachNhanvien.Schema.Columns[17];
			}
		}

		// Token: 0x170010B5 RID: 4277
		// (get) Token: 0x06002AA4 RID: 10916 RVA: 0x000A2D94 File Offset: 0x000A0F94
		public static TableSchema.TableColumn NgaySuaColumn
		{
			get
			{
				return KskDanhsachNhanvien.Schema.Columns[18];
			}
		}

		// Token: 0x170010B6 RID: 4278
		// (get) Token: 0x06002AA5 RID: 10917 RVA: 0x000A2DB8 File Offset: 0x000A0FB8
		public static TableSchema.TableColumn NguoiSuaColumn
		{
			get
			{
				return KskDanhsachNhanvien.Schema.Columns[19];
			}
		}

		// Token: 0x06002AA6 RID: 10918 RVA: 0x000A2DDC File Offset: 0x000A0FDC
		QueryCommand IActiveRecord.GetInsertCommand(string A_1)
		{
			return base.GetInsertCommand(A_1);
		}

		// Token: 0x06002AA7 RID: 10919 RVA: 0x000A2DF4 File Offset: 0x000A0FF4
		QueryCommand IActiveRecord.GetUpdateCommand(string A_1)
		{
			return base.GetUpdateCommand(A_1);
		}

		// Token: 0x06002AA8 RID: 10920 RVA: 0x000A2E0C File Offset: 0x000A100C
		void IActiveRecord.Save()
		{
			base.Save();
		}

		// Token: 0x06002AA9 RID: 10921 RVA: 0x000A2E14 File Offset: 0x000A1014
		void IActiveRecord.Save(int A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002AAA RID: 10922 RVA: 0x000A2E1D File Offset: 0x000A101D
		void IActiveRecord.Save(Guid A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002AAB RID: 10923 RVA: 0x000A2E26 File Offset: 0x000A1026
		void IActiveRecord.Save(string A_1)
		{
			base.Save(A_1);
		}

		// Token: 0x06002AAC RID: 10924 RVA: 0x000A2E30 File Offset: 0x000A1030
		QueryCommand IActiveRecord.GetSaveCommand()
		{
			return base.GetSaveCommand();
		}

		// Token: 0x06002AAD RID: 10925 RVA: 0x000A2E48 File Offset: 0x000A1048
		QueryCommand IActiveRecord.GetSaveCommand(string A_1)
		{
			return base.GetSaveCommand(A_1);
		}

		// Token: 0x06002AAE RID: 10926 RVA: 0x000A2E60 File Offset: 0x000A1060
		QueryCommand IActiveRecord.GetSelectCommand()
		{
			return base.GetSelectCommand();
		}

		// Token: 0x06002AAF RID: 10927 RVA: 0x000A2E78 File Offset: 0x000A1078
		string IActiveRecord.get_NullExceptionMessage()
		{
			return base.NullExceptionMessage;
		}

		// Token: 0x06002AB0 RID: 10928 RVA: 0x000A2E90 File Offset: 0x000A1090
		string IActiveRecord.get_InvalidTypeExceptionMessage()
		{
			return base.InvalidTypeExceptionMessage;
		}

		// Token: 0x06002AB1 RID: 10929 RVA: 0x000A2EA8 File Offset: 0x000A10A8
		string IActiveRecord.get_LengthExceptionMessage()
		{
			return base.LengthExceptionMessage;
		}

		// Token: 0x06002AB2 RID: 10930 RVA: 0x000A2EBF File Offset: 0x000A10BF
		void IRecordBase.MarkNew()
		{
			base.MarkNew();
		}

		// Token: 0x06002AB3 RID: 10931 RVA: 0x000A2EC7 File Offset: 0x000A10C7
		void IRecordBase.MarkClean()
		{
			base.MarkClean();
		}

		// Token: 0x06002AB4 RID: 10932 RVA: 0x000A2ECF File Offset: 0x000A10CF
		void IRecordBase.MarkOld()
		{
			base.MarkOld();
		}

		// Token: 0x06002AB5 RID: 10933 RVA: 0x000A2ED8 File Offset: 0x000A10D8
		string IRecordBase.Inspect()
		{
			return base.Inspect();
		}

		// Token: 0x06002AB6 RID: 10934 RVA: 0x000A2EF0 File Offset: 0x000A10F0
		string IRecordBase.Inspect(bool A_1)
		{
			return base.Inspect(A_1);
		}

		// Token: 0x06002AB7 RID: 10935 RVA: 0x000A2F08 File Offset: 0x000A1108
		DbType IRecordBase.GetDBType(string A_1)
		{
			return base.GetDBType(A_1);
		}

		// Token: 0x06002AB8 RID: 10936 RVA: 0x000A2F20 File Offset: 0x000A1120
		object IRecordBase.GetPrimaryKeyValue()
		{
			return base.GetPrimaryKeyValue();
		}

		// Token: 0x06002AB9 RID: 10937 RVA: 0x000A2F37 File Offset: 0x000A1137
		void IRecordBase.SetColumnValue(string A_1, object A_2)
		{
			base.SetColumnValue(A_1, A_2);
		}

		// Token: 0x06002ABA RID: 10938 RVA: 0x000A2F44 File Offset: 0x000A1144
		CT IRecordBase.GetColumnValue<CT>(string A_1)
		{
			return base.GetColumnValue<CT>(A_1);
		}

		// Token: 0x06002ABB RID: 10939 RVA: 0x000A2F5C File Offset: 0x000A115C
		object IRecordBase.GetColumnValue(string A_1)
		{
			return base.GetColumnValue(A_1);
		}

		// Token: 0x06002ABC RID: 10940 RVA: 0x000A2F74 File Offset: 0x000A1174
		TableSchema.Table IRecordBase.GetSchema()
		{
			return base.GetSchema();
		}

		// Token: 0x06002ABD RID: 10941 RVA: 0x000A2F8C File Offset: 0x000A118C
		string IRecordBase.ToXML()
		{
			return base.ToXML();
		}

		// Token: 0x06002ABE RID: 10942 RVA: 0x000A2FA4 File Offset: 0x000A11A4
		object IRecordBase.NewFromXML(string A_1)
		{
			return base.NewFromXML(A_1);
		}

		// Token: 0x06002ABF RID: 10943 RVA: 0x000A2FBC File Offset: 0x000A11BC
		void IRecordBase.LoadAndCloseReader(IDataReader A_1)
		{
			base.LoadAndCloseReader(A_1);
		}

		// Token: 0x06002AC0 RID: 10944 RVA: 0x000A2FC8 File Offset: 0x000A11C8
		TableSchema.TableColumnSettingCollection IRecordBase.GetColumnSettings()
		{
			return base.GetColumnSettings();
		}

		// Token: 0x06002AC1 RID: 10945 RVA: 0x000A2FDF File Offset: 0x000A11DF
		void IRecordBase.CopyTo(DataTable A_1)
		{
			base.CopyTo(A_1);
		}

		// Token: 0x06002AC2 RID: 10946 RVA: 0x000A2FE8 File Offset: 0x000A11E8
		void IRecordBase.CopyFrom(DataRow A_1)
		{
			base.CopyFrom(A_1);
		}

		// Token: 0x06002AC3 RID: 10947 RVA: 0x000A2FF4 File Offset: 0x000A11F4
		bool IRecordBase.HasErrors()
		{
			return base.HasErrors();
		}

		// Token: 0x06002AC4 RID: 10948 RVA: 0x000A300B File Offset: 0x000A120B
		void IRecordBase.ValidateColumnSettings()
		{
			base.ValidateColumnSettings();
		}

		// Token: 0x06002AC5 RID: 10949 RVA: 0x000A3013 File Offset: 0x000A1213
		void IRecordBase.LoadFromPost()
		{
			base.LoadFromPost();
		}

		// Token: 0x06002AC6 RID: 10950 RVA: 0x000A301B File Offset: 0x000A121B
		void IRecordBase.LoadFromPost(bool A_1)
		{
			base.LoadFromPost(A_1);
		}

		// Token: 0x06002AC7 RID: 10951 RVA: 0x000A3024 File Offset: 0x000A1224
		bool IRecordBase.get_IsLoaded()
		{
			return base.IsLoaded;
		}

		// Token: 0x06002AC8 RID: 10952 RVA: 0x000A303B File Offset: 0x000A123B
		void IRecordBase.set_IsLoaded(bool value)
		{
			base.IsLoaded = value;
		}

		// Token: 0x06002AC9 RID: 10953 RVA: 0x000A3044 File Offset: 0x000A1244
		bool IRecordBase.get_IsNew()
		{
			return base.IsNew;
		}

		// Token: 0x06002ACA RID: 10954 RVA: 0x000A305B File Offset: 0x000A125B
		void IRecordBase.set_IsNew(bool value)
		{
			base.IsNew = value;
		}

		// Token: 0x06002ACB RID: 10955 RVA: 0x000A3064 File Offset: 0x000A1264
		bool IRecordBase.get_IsDirty()
		{
			return base.IsDirty;
		}

		// Token: 0x06002ACC RID: 10956 RVA: 0x000A307C File Offset: 0x000A127C
		string IRecordBase.get_TableName()
		{
			return base.TableName;
		}

		// Token: 0x06002ACD RID: 10957 RVA: 0x000A3094 File Offset: 0x000A1294
		string IRecordBase.get_ProviderName()
		{
			return base.ProviderName;
		}

		// Token: 0x0200013C RID: 316
		public struct Columns
		{
			// Token: 0x04000910 RID: 2320
			public static string IdNhanVien = "IdNhanVien";

			// Token: 0x04000911 RID: 2321
			public static string MaNhanVien = "MaNhanVien";

			// Token: 0x04000912 RID: 2322
			public static string TenNhanVien = "TenNhanVien";

			// Token: 0x04000913 RID: 2323
			public static string NamSinh = "NamSinh";

			// Token: 0x04000914 RID: 2324
			public static string NgaySinh = "NgaySinh";

			// Token: 0x04000915 RID: 2325
			public static string GioiTinh = "GioiTinh";

			// Token: 0x04000916 RID: 2326
			public static string IdGioiTinh = "IdGioiTinh";

			// Token: 0x04000917 RID: 2327
			public static string NgheNghiep = "NgheNghiep";

			// Token: 0x04000918 RID: 2328
			public static string SoDienThoai = "SoDienThoai";

			// Token: 0x04000919 RID: 2329
			public static string CoQuan = "CoQuan";

			// Token: 0x0400091A RID: 2330
			public static string Email = "Email";

			// Token: 0x0400091B RID: 2331
			public static string Cmt = "CMT";

			// Token: 0x0400091C RID: 2332
			public static string DiaChi = "DiaChi";

			// Token: 0x0400091D RID: 2333
			public static string DanToc = "DanToc";

			// Token: 0x0400091E RID: 2334
			public static string TonGiao = "TonGiao";

			// Token: 0x0400091F RID: 2335
			public static string NguoiTiepDon = "NguoiTiepDon";

			// Token: 0x04000920 RID: 2336
			public static string NgayTao = "NgayTao";

			// Token: 0x04000921 RID: 2337
			public static string NguoiTao = "NguoiTao";

			// Token: 0x04000922 RID: 2338
			public static string NgaySua = "NgaySua";

			// Token: 0x04000923 RID: 2339
			public static string NguoiSua = "NguoiSua";
		}
	}
}
