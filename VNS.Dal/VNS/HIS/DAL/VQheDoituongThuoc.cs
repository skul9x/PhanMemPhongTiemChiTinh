using System;
using System.ComponentModel;
using System.Data;
using System.Xml.Serialization;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000235 RID: 565
	[Serializable]
	public class VQheDoituongThuoc : ReadOnlyRecord<VQheDoituongThuoc>, IReadOnlyRecord
	{
		// Token: 0x06004494 RID: 17556 RVA: 0x0010EF0E File Offset: 0x0010D10E
		protected static void SetSQLProps()
		{
			VQheDoituongThuoc.GetTableSchema();
		}

		// Token: 0x17001755 RID: 5973
		// (get) Token: 0x06004495 RID: 17557 RVA: 0x0010EF18 File Offset: 0x0010D118
		public static TableSchema.Table Schema
		{
			get
			{
				if (RecordBase<VQheDoituongThuoc>.BaseSchema == null)
				{
					VQheDoituongThuoc.SetSQLProps();
				}
				return RecordBase<VQheDoituongThuoc>.BaseSchema;
			}
		}

		// Token: 0x06004496 RID: 17558 RVA: 0x0010EF48 File Offset: 0x0010D148
		private static void GetTableSchema()
		{
			if (!RecordBase<VQheDoituongThuoc>.IsSchemaInitialized)
			{
				TableSchema.Table table = new TableSchema.Table("v_qhe_doituong_thuoc", TableType.View, DataService.GetInstance("ORM"));
				table.Columns = new TableSchema.TableColumnCollection();
				table.SchemaName = "dbo";
				TableSchema.TableColumn tableColumn = new TableSchema.TableColumn(table);
				tableColumn.ColumnName = "id_quanhe";
				tableColumn.DataType = DbType.Int32;
				tableColumn.MaxLength = 0;
				tableColumn.AutoIncrement = false;
				tableColumn.IsNullable = false;
				tableColumn.IsPrimaryKey = false;
				tableColumn.IsForeignKey = false;
				tableColumn.IsReadOnly = false;
				table.Columns.Add(tableColumn);
				TableSchema.TableColumn tableColumn2 = new TableSchema.TableColumn(table);
				tableColumn2.ColumnName = "id_doituong_kcb";
				tableColumn2.DataType = DbType.Int32;
				tableColumn2.MaxLength = 0;
				tableColumn2.AutoIncrement = false;
				tableColumn2.IsNullable = true;
				tableColumn2.IsPrimaryKey = false;
				tableColumn2.IsForeignKey = false;
				tableColumn2.IsReadOnly = false;
				table.Columns.Add(tableColumn2);
				TableSchema.TableColumn tableColumn3 = new TableSchema.TableColumn(table);
				tableColumn3.ColumnName = "id_loaithuoc";
				tableColumn3.DataType = DbType.Int16;
				tableColumn3.MaxLength = 0;
				tableColumn3.AutoIncrement = false;
				tableColumn3.IsNullable = true;
				tableColumn3.IsPrimaryKey = false;
				tableColumn3.IsForeignKey = false;
				tableColumn3.IsReadOnly = false;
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
				table.Columns.Add(tableColumn4);
				TableSchema.TableColumn tableColumn5 = new TableSchema.TableColumn(table);
				tableColumn5.ColumnName = "tyle_giamgia";
				tableColumn5.DataType = DbType.Currency;
				tableColumn5.MaxLength = 0;
				tableColumn5.AutoIncrement = false;
				tableColumn5.IsNullable = false;
				tableColumn5.IsPrimaryKey = false;
				tableColumn5.IsForeignKey = false;
				tableColumn5.IsReadOnly = false;
				table.Columns.Add(tableColumn5);
				TableSchema.TableColumn tableColumn6 = new TableSchema.TableColumn(table);
				tableColumn6.ColumnName = "kieu_giamgia";
				tableColumn6.DataType = DbType.String;
				tableColumn6.MaxLength = 50;
				tableColumn6.AutoIncrement = false;
				tableColumn6.IsNullable = false;
				tableColumn6.IsPrimaryKey = false;
				tableColumn6.IsForeignKey = false;
				tableColumn6.IsReadOnly = false;
				table.Columns.Add(tableColumn6);
				TableSchema.TableColumn tableColumn7 = new TableSchema.TableColumn(table);
				tableColumn7.ColumnName = "don_gia";
				tableColumn7.DataType = DbType.Decimal;
				tableColumn7.MaxLength = 0;
				tableColumn7.AutoIncrement = false;
				tableColumn7.IsNullable = false;
				tableColumn7.IsPrimaryKey = false;
				tableColumn7.IsForeignKey = false;
				tableColumn7.IsReadOnly = false;
				table.Columns.Add(tableColumn7);
				TableSchema.TableColumn tableColumn8 = new TableSchema.TableColumn(table);
				tableColumn8.ColumnName = "phuthu_dungtuyen";
				tableColumn8.DataType = DbType.Decimal;
				tableColumn8.MaxLength = 0;
				tableColumn8.AutoIncrement = false;
				tableColumn8.IsNullable = true;
				tableColumn8.IsPrimaryKey = false;
				tableColumn8.IsForeignKey = false;
				tableColumn8.IsReadOnly = false;
				table.Columns.Add(tableColumn8);
				TableSchema.TableColumn tableColumn9 = new TableSchema.TableColumn(table);
				tableColumn9.ColumnName = "id_loaidoituong_kcb";
				tableColumn9.DataType = DbType.Int32;
				tableColumn9.MaxLength = 0;
				tableColumn9.AutoIncrement = false;
				tableColumn9.IsNullable = false;
				tableColumn9.IsPrimaryKey = false;
				tableColumn9.IsForeignKey = false;
				tableColumn9.IsReadOnly = false;
				table.Columns.Add(tableColumn9);
				TableSchema.TableColumn tableColumn10 = new TableSchema.TableColumn(table);
				tableColumn10.ColumnName = "phuthu_traituyen";
				tableColumn10.DataType = DbType.Decimal;
				tableColumn10.MaxLength = 0;
				tableColumn10.AutoIncrement = false;
				tableColumn10.IsNullable = true;
				tableColumn10.IsPrimaryKey = false;
				tableColumn10.IsForeignKey = false;
				tableColumn10.IsReadOnly = false;
				table.Columns.Add(tableColumn10);
				TableSchema.TableColumn tableColumn11 = new TableSchema.TableColumn(table);
				tableColumn11.ColumnName = "ma_doituong_kcb";
				tableColumn11.DataType = DbType.String;
				tableColumn11.MaxLength = 20;
				tableColumn11.AutoIncrement = false;
				tableColumn11.IsNullable = true;
				tableColumn11.IsPrimaryKey = false;
				tableColumn11.IsForeignKey = false;
				tableColumn11.IsReadOnly = false;
				table.Columns.Add(tableColumn11);
				TableSchema.TableColumn tableColumn12 = new TableSchema.TableColumn(table);
				tableColumn12.ColumnName = "nguoi_tao";
				tableColumn12.DataType = DbType.String;
				tableColumn12.MaxLength = 50;
				tableColumn12.AutoIncrement = false;
				tableColumn12.IsNullable = true;
				tableColumn12.IsPrimaryKey = false;
				tableColumn12.IsForeignKey = false;
				tableColumn12.IsReadOnly = false;
				table.Columns.Add(tableColumn12);
				TableSchema.TableColumn tableColumn13 = new TableSchema.TableColumn(table);
				tableColumn13.ColumnName = "ngay_tao";
				tableColumn13.DataType = DbType.DateTime;
				tableColumn13.MaxLength = 0;
				tableColumn13.AutoIncrement = false;
				tableColumn13.IsNullable = true;
				tableColumn13.IsPrimaryKey = false;
				tableColumn13.IsForeignKey = false;
				tableColumn13.IsReadOnly = false;
				table.Columns.Add(tableColumn13);
				TableSchema.TableColumn tableColumn14 = new TableSchema.TableColumn(table);
				tableColumn14.ColumnName = "nguoi_sua";
				tableColumn14.DataType = DbType.String;
				tableColumn14.MaxLength = 50;
				tableColumn14.AutoIncrement = false;
				tableColumn14.IsNullable = true;
				tableColumn14.IsPrimaryKey = false;
				tableColumn14.IsForeignKey = false;
				tableColumn14.IsReadOnly = false;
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
				table.Columns.Add(tableColumn15);
				TableSchema.TableColumn tableColumn16 = new TableSchema.TableColumn(table);
				tableColumn16.ColumnName = "ma_khoa_thuchien";
				tableColumn16.DataType = DbType.String;
				tableColumn16.MaxLength = 10;
				tableColumn16.AutoIncrement = false;
				tableColumn16.IsNullable = false;
				tableColumn16.IsPrimaryKey = false;
				tableColumn16.IsForeignKey = false;
				tableColumn16.IsReadOnly = false;
				table.Columns.Add(tableColumn16);
				TableSchema.TableColumn tableColumn17 = new TableSchema.TableColumn(table);
				tableColumn17.ColumnName = "ten_doituong_kcb";
				tableColumn17.DataType = DbType.String;
				tableColumn17.MaxLength = 100;
				tableColumn17.AutoIncrement = false;
				tableColumn17.IsNullable = false;
				tableColumn17.IsPrimaryKey = false;
				tableColumn17.IsForeignKey = false;
				tableColumn17.IsReadOnly = false;
				table.Columns.Add(tableColumn17);
				TableSchema.TableColumn tableColumn18 = new TableSchema.TableColumn(table);
				tableColumn18.ColumnName = "stt_hthi";
				tableColumn18.DataType = DbType.Int16;
				tableColumn18.MaxLength = 0;
				tableColumn18.AutoIncrement = false;
				tableColumn18.IsNullable = false;
				tableColumn18.IsPrimaryKey = false;
				tableColumn18.IsForeignKey = false;
				tableColumn18.IsReadOnly = false;
				table.Columns.Add(tableColumn18);
				RecordBase<VQheDoituongThuoc>.BaseSchema = table;
				DataService.Providers["ORM"].AddSchema("v_qhe_doituong_thuoc", table);
			}
		}

		// Token: 0x06004497 RID: 17559 RVA: 0x0010F690 File Offset: 0x0010D890
		public static Query CreateQuery()
		{
			return new Query(VQheDoituongThuoc.Schema);
		}

		// Token: 0x06004498 RID: 17560 RVA: 0x0010F6AC File Offset: 0x0010D8AC
		public VQheDoituongThuoc()
		{
			VQheDoituongThuoc.SetSQLProps();
			this.SetDefaults();
			base.MarkNew();
		}

		// Token: 0x06004499 RID: 17561 RVA: 0x0010F6CC File Offset: 0x0010D8CC
		public VQheDoituongThuoc(bool useDatabaseDefaults)
		{
			VQheDoituongThuoc.SetSQLProps();
			if (useDatabaseDefaults)
			{
				base.ForceDefaults();
			}
			base.MarkNew();
		}

		// Token: 0x0600449A RID: 17562 RVA: 0x0010F700 File Offset: 0x0010D900
		public VQheDoituongThuoc(object keyID)
		{
			VQheDoituongThuoc.SetSQLProps();
			base.LoadByKey(keyID);
		}

		// Token: 0x0600449B RID: 17563 RVA: 0x0010F719 File Offset: 0x0010D919
		public VQheDoituongThuoc(string columnName, object columnValue)
		{
			VQheDoituongThuoc.SetSQLProps();
			base.LoadByParam(columnName, columnValue);
		}

		// Token: 0x17001756 RID: 5974
		// (get) Token: 0x0600449C RID: 17564 RVA: 0x0010F734 File Offset: 0x0010D934
		// (set) Token: 0x0600449D RID: 17565 RVA: 0x0010F751 File Offset: 0x0010D951
		[Bindable(true)]
		[XmlAttribute("IdQuanhe")]
		public int IdQuanhe
		{
			get
			{
				return this.GetColumnValue<int>("id_quanhe");
			}
			set
			{
				base.SetColumnValue("id_quanhe", value);
			}
		}

		// Token: 0x17001757 RID: 5975
		// (get) Token: 0x0600449E RID: 17566 RVA: 0x0010F768 File Offset: 0x0010D968
		// (set) Token: 0x0600449F RID: 17567 RVA: 0x0010F785 File Offset: 0x0010D985
		[Bindable(true)]
		[XmlAttribute("IdDoituongKcb")]
		public int? IdDoituongKcb
		{
			get
			{
				return this.GetColumnValue<int?>("id_doituong_kcb");
			}
			set
			{
				base.SetColumnValue("id_doituong_kcb", value);
			}
		}

		// Token: 0x17001758 RID: 5976
		// (get) Token: 0x060044A0 RID: 17568 RVA: 0x0010F79C File Offset: 0x0010D99C
		// (set) Token: 0x060044A1 RID: 17569 RVA: 0x0010F7B9 File Offset: 0x0010D9B9
		[Bindable(true)]
		[XmlAttribute("IdLoaithuoc")]
		public short? IdLoaithuoc
		{
			get
			{
				return this.GetColumnValue<short?>("id_loaithuoc");
			}
			set
			{
				base.SetColumnValue("id_loaithuoc", value);
			}
		}

		// Token: 0x17001759 RID: 5977
		// (get) Token: 0x060044A2 RID: 17570 RVA: 0x0010F7D0 File Offset: 0x0010D9D0
		// (set) Token: 0x060044A3 RID: 17571 RVA: 0x0010F7ED File Offset: 0x0010D9ED
		[XmlAttribute("IdThuoc")]
		[Bindable(true)]
		public int IdThuoc
		{
			get
			{
				return this.GetColumnValue<int>("id_thuoc");
			}
			set
			{
				base.SetColumnValue("id_thuoc", value);
			}
		}

		// Token: 0x1700175A RID: 5978
		// (get) Token: 0x060044A4 RID: 17572 RVA: 0x0010F804 File Offset: 0x0010DA04
		// (set) Token: 0x060044A5 RID: 17573 RVA: 0x0010F821 File Offset: 0x0010DA21
		[Bindable(true)]
		[XmlAttribute("TyleGiamgia")]
		public decimal TyleGiamgia
		{
			get
			{
				return this.GetColumnValue<decimal>("tyle_giamgia");
			}
			set
			{
				base.SetColumnValue("tyle_giamgia", value);
			}
		}

		// Token: 0x1700175B RID: 5979
		// (get) Token: 0x060044A6 RID: 17574 RVA: 0x0010F838 File Offset: 0x0010DA38
		// (set) Token: 0x060044A7 RID: 17575 RVA: 0x0010F855 File Offset: 0x0010DA55
		[Bindable(true)]
		[XmlAttribute("KieuGiamgia")]
		public string KieuGiamgia
		{
			get
			{
				return this.GetColumnValue<string>("kieu_giamgia");
			}
			set
			{
				base.SetColumnValue("kieu_giamgia", value);
			}
		}

		// Token: 0x1700175C RID: 5980
		// (get) Token: 0x060044A8 RID: 17576 RVA: 0x0010F868 File Offset: 0x0010DA68
		// (set) Token: 0x060044A9 RID: 17577 RVA: 0x0010F885 File Offset: 0x0010DA85
		[Bindable(true)]
		[XmlAttribute("DonGia")]
		public decimal DonGia
		{
			get
			{
				return this.GetColumnValue<decimal>("don_gia");
			}
			set
			{
				base.SetColumnValue("don_gia", value);
			}
		}

		// Token: 0x1700175D RID: 5981
		// (get) Token: 0x060044AA RID: 17578 RVA: 0x0010F89C File Offset: 0x0010DA9C
		// (set) Token: 0x060044AB RID: 17579 RVA: 0x0010F8B9 File Offset: 0x0010DAB9
		[XmlAttribute("PhuthuDungtuyen")]
		[Bindable(true)]
		public decimal? PhuthuDungtuyen
		{
			get
			{
				return this.GetColumnValue<decimal?>("phuthu_dungtuyen");
			}
			set
			{
				base.SetColumnValue("phuthu_dungtuyen", value);
			}
		}

		// Token: 0x1700175E RID: 5982
		// (get) Token: 0x060044AC RID: 17580 RVA: 0x0010F8D0 File Offset: 0x0010DAD0
		// (set) Token: 0x060044AD RID: 17581 RVA: 0x0010F8ED File Offset: 0x0010DAED
		[Bindable(true)]
		[XmlAttribute("IdLoaidoituongKcb")]
		public int IdLoaidoituongKcb
		{
			get
			{
				return this.GetColumnValue<int>("id_loaidoituong_kcb");
			}
			set
			{
				base.SetColumnValue("id_loaidoituong_kcb", value);
			}
		}

		// Token: 0x1700175F RID: 5983
		// (get) Token: 0x060044AE RID: 17582 RVA: 0x0010F904 File Offset: 0x0010DB04
		// (set) Token: 0x060044AF RID: 17583 RVA: 0x0010F921 File Offset: 0x0010DB21
		[XmlAttribute("PhuthuTraituyen")]
		[Bindable(true)]
		public decimal? PhuthuTraituyen
		{
			get
			{
				return this.GetColumnValue<decimal?>("phuthu_traituyen");
			}
			set
			{
				base.SetColumnValue("phuthu_traituyen", value);
			}
		}

		// Token: 0x17001760 RID: 5984
		// (get) Token: 0x060044B0 RID: 17584 RVA: 0x0010F938 File Offset: 0x0010DB38
		// (set) Token: 0x060044B1 RID: 17585 RVA: 0x0010F955 File Offset: 0x0010DB55
		[XmlAttribute("MaDoituongKcb")]
		[Bindable(true)]
		public string MaDoituongKcb
		{
			get
			{
				return this.GetColumnValue<string>("ma_doituong_kcb");
			}
			set
			{
				base.SetColumnValue("ma_doituong_kcb", value);
			}
		}

		// Token: 0x17001761 RID: 5985
		// (get) Token: 0x060044B2 RID: 17586 RVA: 0x0010F968 File Offset: 0x0010DB68
		// (set) Token: 0x060044B3 RID: 17587 RVA: 0x0010F985 File Offset: 0x0010DB85
		[XmlAttribute("NguoiTao")]
		[Bindable(true)]
		public string NguoiTao
		{
			get
			{
				return this.GetColumnValue<string>("nguoi_tao");
			}
			set
			{
				base.SetColumnValue("nguoi_tao", value);
			}
		}

		// Token: 0x17001762 RID: 5986
		// (get) Token: 0x060044B4 RID: 17588 RVA: 0x0010F998 File Offset: 0x0010DB98
		// (set) Token: 0x060044B5 RID: 17589 RVA: 0x0010F9B5 File Offset: 0x0010DBB5
		[Bindable(true)]
		[XmlAttribute("NgayTao")]
		public DateTime? NgayTao
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngay_tao");
			}
			set
			{
				base.SetColumnValue("ngay_tao", value);
			}
		}

		// Token: 0x17001763 RID: 5987
		// (get) Token: 0x060044B6 RID: 17590 RVA: 0x0010F9CC File Offset: 0x0010DBCC
		// (set) Token: 0x060044B7 RID: 17591 RVA: 0x0010F9E9 File Offset: 0x0010DBE9
		[Bindable(true)]
		[XmlAttribute("NguoiSua")]
		public string NguoiSua
		{
			get
			{
				return this.GetColumnValue<string>("nguoi_sua");
			}
			set
			{
				base.SetColumnValue("nguoi_sua", value);
			}
		}

		// Token: 0x17001764 RID: 5988
		// (get) Token: 0x060044B8 RID: 17592 RVA: 0x0010F9FC File Offset: 0x0010DBFC
		// (set) Token: 0x060044B9 RID: 17593 RVA: 0x0010FA19 File Offset: 0x0010DC19
		[Bindable(true)]
		[XmlAttribute("NgaySua")]
		public DateTime? NgaySua
		{
			get
			{
				return this.GetColumnValue<DateTime?>("ngay_sua");
			}
			set
			{
				base.SetColumnValue("ngay_sua", value);
			}
		}

		// Token: 0x17001765 RID: 5989
		// (get) Token: 0x060044BA RID: 17594 RVA: 0x0010FA30 File Offset: 0x0010DC30
		// (set) Token: 0x060044BB RID: 17595 RVA: 0x0010FA4D File Offset: 0x0010DC4D
		[XmlAttribute("MaKhoaThuchien")]
		[Bindable(true)]
		public string MaKhoaThuchien
		{
			get
			{
				return this.GetColumnValue<string>("ma_khoa_thuchien");
			}
			set
			{
				base.SetColumnValue("ma_khoa_thuchien", value);
			}
		}

		// Token: 0x17001766 RID: 5990
		// (get) Token: 0x060044BC RID: 17596 RVA: 0x0010FA60 File Offset: 0x0010DC60
		// (set) Token: 0x060044BD RID: 17597 RVA: 0x0010FA7D File Offset: 0x0010DC7D
		[Bindable(true)]
		[XmlAttribute("TenDoituongKcb")]
		public string TenDoituongKcb
		{
			get
			{
				return this.GetColumnValue<string>("ten_doituong_kcb");
			}
			set
			{
				base.SetColumnValue("ten_doituong_kcb", value);
			}
		}

		// Token: 0x17001767 RID: 5991
		// (get) Token: 0x060044BE RID: 17598 RVA: 0x0010FA90 File Offset: 0x0010DC90
		// (set) Token: 0x060044BF RID: 17599 RVA: 0x0010FAAD File Offset: 0x0010DCAD
		[XmlAttribute("SttHthi")]
		[Bindable(true)]
		public short SttHthi
		{
			get
			{
				return this.GetColumnValue<short>("stt_hthi");
			}
			set
			{
				base.SetColumnValue("stt_hthi", value);
			}
		}

		// Token: 0x060044C0 RID: 17600 RVA: 0x0010FAC4 File Offset: 0x0010DCC4
		public new CT GetColumnValue<CT>(string columnName)
		{
			return base.GetColumnValue<CT>(columnName);
		}

		// Token: 0x060044C1 RID: 17601 RVA: 0x0010FAE0 File Offset: 0x0010DCE0
		public object GetColumnValue(string columnName)
		{
			return base.GetColumnValue<object>(columnName);
		}

		// Token: 0x02000236 RID: 566
		public struct Columns
		{
			// Token: 0x04000E1F RID: 3615
			public static string IdQuanhe = "id_quanhe";

			// Token: 0x04000E20 RID: 3616
			public static string IdDoituongKcb = "id_doituong_kcb";

			// Token: 0x04000E21 RID: 3617
			public static string IdLoaithuoc = "id_loaithuoc";

			// Token: 0x04000E22 RID: 3618
			public static string IdThuoc = "id_thuoc";

			// Token: 0x04000E23 RID: 3619
			public static string TyleGiamgia = "tyle_giamgia";

			// Token: 0x04000E24 RID: 3620
			public static string KieuGiamgia = "kieu_giamgia";

			// Token: 0x04000E25 RID: 3621
			public static string DonGia = "don_gia";

			// Token: 0x04000E26 RID: 3622
			public static string PhuthuDungtuyen = "phuthu_dungtuyen";

			// Token: 0x04000E27 RID: 3623
			public static string IdLoaidoituongKcb = "id_loaidoituong_kcb";

			// Token: 0x04000E28 RID: 3624
			public static string PhuthuTraituyen = "phuthu_traituyen";

			// Token: 0x04000E29 RID: 3625
			public static string MaDoituongKcb = "ma_doituong_kcb";

			// Token: 0x04000E2A RID: 3626
			public static string NguoiTao = "nguoi_tao";

			// Token: 0x04000E2B RID: 3627
			public static string NgayTao = "ngay_tao";

			// Token: 0x04000E2C RID: 3628
			public static string NguoiSua = "nguoi_sua";

			// Token: 0x04000E2D RID: 3629
			public static string NgaySua = "ngay_sua";

			// Token: 0x04000E2E RID: 3630
			public static string MaKhoaThuchien = "ma_khoa_thuchien";

			// Token: 0x04000E2F RID: 3631
			public static string TenDoituongKcb = "ten_doituong_kcb";

			// Token: 0x04000E30 RID: 3632
			public static string SttHthi = "stt_hthi";
		}
	}
}
