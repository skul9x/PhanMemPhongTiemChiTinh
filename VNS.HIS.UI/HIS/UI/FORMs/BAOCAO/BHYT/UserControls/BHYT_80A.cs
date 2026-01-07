using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using C1.C1Excel;
using CrystalDecisions.CrystalReports.Engine;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.Export;
using Janus.Windows.UI;
using Janus.Windows.UI.Dock;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.Libs;
using VNS.Libs.AppUI;
using VNS.Properties;

namespace VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls
{
	// Token: 0x02000049 RID: 73
	public class BHYT_80A : UserControl
	{
		// Token: 0x0600049C RID: 1180 RVA: 0x00094804 File Offset: 0x00092A04
		public BHYT_80A()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.InitEvents();
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x0009482C File Offset: 0x00092A2C
		private void InitEvents()
		{
			this.cmdSearch.Click += this.cmdSearch_Click;
			this.cmdPrint.Click += this.cmdPrint_Click;
			this.cmdPreview.Click += this.cmdPreview_Click;
			this.cmdExcel.Click += this.cmdExcel_Click;
			this.dtpFromDate.ValueChanged += this.dtpFromDate_ValueChanged;
			this.dtpToDate.ValueChanged += this.dtpToDate_ValueChanged;
			base.KeyDown += this.BHYT_80A_KeyDown;
			base.Load += this.BHYT_80A_Load;
			this.optChitiet.CheckedChanged += this.optChitiet_CheckedChanged;
			this.optTonghop.CheckedChanged += this.optTonghop_CheckedChanged;
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x00094920 File Offset: 0x00092B20
		private void BHYT_80A_Load(object sender, EventArgs e)
		{
			this.radChonNgay.Checked = true;
			this.radChonNgay.Focus();
			this.dtpFromDate.Value = (this.dtpToDate.Value = (this.dtpNam.Value = globalVariables.SysDate));
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x00094976 File Offset: 0x00092B76
		private void optTonghop_CheckedChanged(object sender, EventArgs e)
		{
			this.baocaO_TIEUDE1.Init("BHYT_80A_TH");
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x0009498A File Offset: 0x00092B8A
		private void optChitiet_CheckedChanged(object sender, EventArgs e)
		{
			this.baocaO_TIEUDE1.Init("BHYT_80A_CT");
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x000949A0 File Offset: 0x00092BA0
		public void Init()
		{
			this.dtCreateDate.Value = globalVariables.SysDate;
			this.dtpFromDate.Value = globalVariables.SysDate;
			this.dtpToDate.Value = globalVariables.SysDate;
			this.baocaO_TIEUDE1.Init("BHYT_80A_TH");
			DataBinding.BindData(this.cboObject, THU_VIEN_CHUNG.LaydanhsachDoituongKcb(new List<string>
			{
				"BHYT"
			}), DmucDoituongkcb.Columns.MaDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb);
			if (this.cboObject.Items.Count > 0)
			{
				this.cboObject.SelectedIndex = 0;
			}
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x00094A48 File Offset: 0x00092C48
		private void BHYT_80A_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				SendKeys.Send("{TAB}");
			}
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x00094AAC File Offset: 0x00092CAC
		private void cmdExcel_Click(object sender, EventArgs e)
		{
			if (this.optChitiet.Checked)
			{
				if (this.rad3360.Checked)
				{
					this.gridEXExporter1.GridEX = this.grdExcel;
					if (this.gridEXExporter1.GridEX.RowCount <= 0)
					{
						Utility.ShowMsg("Không có dữ liệu", "Thông báo");
					}
					else
					{
						this.saveFileDialog1.Filter = "Excel Files|*.xls;*.xlsx;*.xlsm";
						this.saveFileDialog1.FileName = "BaoCaoBHYT-80a";
						if (this.saveFileDialog1.ShowDialog() == DialogResult.OK)
						{
							string fileName = this.saveFileDialog1.FileName;
							FileStream fileStream = new FileStream(fileName, FileMode.Create);
							fileStream.CanWrite.CompareTo(true);
							fileStream.CanRead.CompareTo(true);
							this.gridEXExporter1.Export(fileStream);
							fileStream.Dispose();
						}
						this.saveFileDialog1.Dispose();
						this.saveFileDialog1.Reset();
					}
				}
				else
				{
					DataRow[] source = (from u in this._mdtReport.Select()
					orderby u["DoiTuong"]
					select u).ToArray<DataRow>();
					string text = "BHYT_80A_CT";
					string pathExcel = Utility.GetPathExcel(text);
					C1XLBook c1XLBook = new C1XLBook();
					c1XLBook.Load(pathExcel);
					c1XLBook.DefaultFont = new Font("Time New Roman", 11f, FontStyle.Regular);
					XLSheet xlsheet = c1XLBook.Sheets[0];
					DataTable dataTable = source.CopyToDataTable<DataRow>();
					int num = 12;
					int num2 = 0;
					string value = string.Format("Từ ngày {0} đến ngày {1}", this.dtpFromDate.Value.ToString("dd/MM/yyyy"), this.dtpToDate.Value.ToString("dd/MM/yyyy"));
					xlsheet[5, num2].SetValue(value, HamDungChung.styleStringCenter(c1XLBook));
					int num3 = 1;
					for (int i = 0; i < dataTable.Rows.Count; i++)
					{
						if (i == 0)
						{
							xlsheet[num, num2].SetValue(Convert.ToString(dataTable.Rows[i]["DoiTuong"]), HamDungChung.styleStringLeft_Bold(c1XLBook));
							xlsheet[num, num2 + 9].SetValue(Convert.ToDecimal(dataTable.Compute("sum(songay_dieutri)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
							xlsheet[num, num2 + 10].SetValue(Convert.ToDecimal(dataTable.Compute("sum(tongcong)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
							xlsheet[num, num2 + 11].SetValue(Convert.ToDecimal(dataTable.Compute("sum(xn)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
							xlsheet[num, num2 + 12].SetValue(Convert.ToDecimal(dataTable.Compute("sum(cdha)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
							xlsheet[num, num2 + 13].SetValue(Convert.ToDecimal(dataTable.Compute("sum(thuoc)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
							xlsheet[num, num2 + 14].SetValue(Convert.ToDecimal(dataTable.Compute("sum(mau)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
							xlsheet[num, num2 + 15].SetValue(Convert.ToDecimal(dataTable.Compute("sum(pttt)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
							xlsheet[num, num2 + 16].SetValue(Convert.ToDecimal(dataTable.Compute("sum(vtyt)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
							xlsheet[num, num2 + 17].SetValue(Convert.ToDecimal(dataTable.Compute("sum(t_dvkt_tyle)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
							xlsheet[num, num2 + 18].SetValue(Convert.ToDecimal(dataTable.Compute("sum(t_thuoc_tyle)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
							xlsheet[num, num2 + 19].SetValue(Convert.ToDecimal(dataTable.Compute("sum(t_vtyt_tyle)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
							xlsheet[num, num2 + 20].SetValue(Convert.ToDecimal(dataTable.Compute("sum(tiencong)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
							xlsheet[num, num2 + 21].SetValue(Convert.ToDecimal(dataTable.Compute("sum(t_giuong)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
							xlsheet[num, num2 + 22].SetValue(Convert.ToDecimal(dataTable.Compute("sum(VanChuyen)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
							xlsheet[num, num2 + 23].SetValue(Convert.ToDecimal(dataTable.Compute("sum(bnct)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
							xlsheet[num, num2 + 24].SetValue(Convert.ToDecimal(dataTable.Compute("sum(bhct)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
							xlsheet[num, num2 + 25].SetValue(Convert.ToDecimal(dataTable.Compute("sum(qds)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
							num++;
							xlsheet[num, num2].SetValue(string.Format("{0}", Convert.ToString(dataTable.Rows[i]["ten_dung_tuyen"])), HamDungChung.styleStringLeft_Bold(c1XLBook));
							num3++;
							num++;
						}
						else
						{
							if (dataTable.Rows[i]["DoiTuong"].ToString() != dataTable.Rows[i - 1]["DoiTuong"].ToString())
							{
								num3 = 1;
								xlsheet[num, num2].SetValue(Convert.ToString(dataTable.Rows[i]["DoiTuong"]), HamDungChung.styleStringLeft_Bold(c1XLBook));
								xlsheet[num, num2 + 9].SetValue(Convert.ToDecimal(dataTable.Compute("sum(songay_dieutri)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
								xlsheet[num, num2 + 10].SetValue(Convert.ToDecimal(dataTable.Compute("sum(tongcong)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
								xlsheet[num, num2 + 11].SetValue(Convert.ToDecimal(dataTable.Compute("sum(xn)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
								xlsheet[num, num2 + 12].SetValue(Convert.ToDecimal(dataTable.Compute("sum(cdha)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
								xlsheet[num, num2 + 13].SetValue(Convert.ToDecimal(dataTable.Compute("sum(thuoc)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
								xlsheet[num, num2 + 14].SetValue(Convert.ToDecimal(dataTable.Compute("sum(mau)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
								xlsheet[num, num2 + 15].SetValue(Convert.ToDecimal(dataTable.Compute("sum(pttt)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
								xlsheet[num, num2 + 16].SetValue(Convert.ToDecimal(dataTable.Compute("sum(vtyt)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
								xlsheet[num, num2 + 17].SetValue(Convert.ToDecimal(dataTable.Compute("sum(t_dvkt_tyle)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
								xlsheet[num, num2 + 18].SetValue(Convert.ToDecimal(dataTable.Compute("sum(t_thuoc_tyle)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
								xlsheet[num, num2 + 19].SetValue(Convert.ToDecimal(dataTable.Compute("sum(t_vtyt_tyle)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
								xlsheet[num, num2 + 20].SetValue(Convert.ToDecimal(dataTable.Compute("sum(tiencong)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
								xlsheet[num, num2 + 21].SetValue(Convert.ToDecimal(dataTable.Compute("sum(t_giuong)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
								xlsheet[num, num2 + 22].SetValue(Convert.ToDecimal(dataTable.Compute("sum(VanChuyen)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
								xlsheet[num, num2 + 23].SetValue(Convert.ToDecimal(dataTable.Compute("sum(bnct)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
								xlsheet[num, num2 + 24].SetValue(Convert.ToDecimal(dataTable.Compute("sum(bhct)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
								xlsheet[num, num2 + 25].SetValue(Convert.ToDecimal(dataTable.Compute("sum(qds)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
								num++;
							}
							if (dataTable.Rows[i]["ten_dung_tuyen"].ToString() != dataTable.Rows[i - 1]["ten_dung_tuyen"].ToString())
							{
								xlsheet[num, num2].SetValue(string.Format("{0}", Convert.ToString(dataTable.Rows[i]["ten_dung_tuyen"])), HamDungChung.styleStringLeft_Bold(c1XLBook));
								num3++;
								num++;
							}
						}
						xlsheet[num, num2].SetValue(Convert.ToString((i + 1).ToString()), HamDungChung.styleStringCenter(c1XLBook));
						xlsheet[num, num2 + 1].SetValue(Convert.ToString(dataTable.Rows[i]["ten_benhnhan"]), HamDungChung.styleStringCenter(c1XLBook));
						xlsheet[num, num2 + 2].SetValue(Convert.ToString(dataTable.Rows[i]["nam_sinh_nam"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 3].SetValue(Convert.ToString(dataTable.Rows[i]["nam_sinh_nu"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 4].SetValue(Convert.ToString(dataTable.Rows[i]["mathe_bhyt"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 5].SetValue(Convert.ToString(dataTable.Rows[i]["kcb"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 6].SetValue(Convert.ToString(dataTable.Rows[i]["mabenh_chinh"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 7].SetValue(Convert.ToString(dataTable.Rows[i]["ngay_tiepdon"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 8].SetValue(Convert.ToString(dataTable.Rows[i]["ngay_ketthuc"]), HamDungChung.styleStringLeft(c1XLBook));
						xlsheet[num, num2 + 9].SetValue(Convert.ToDecimal(dataTable.Rows[i]["songay_dieutri"]), HamDungChung.styleNumber(c1XLBook));
						xlsheet[num, num2 + 10].SetValue(Convert.ToDecimal(dataTable.Rows[i]["tongcong"]), HamDungChung.styleNumber_Right(c1XLBook));
						xlsheet[num, num2 + 11].SetValue(Convert.ToDecimal(dataTable.Rows[i]["xn"]), HamDungChung.styleNumber_Right(c1XLBook));
						xlsheet[num, num2 + 12].SetValue(Convert.ToDecimal(dataTable.Rows[i]["cdha"]), HamDungChung.styleNumber_Right(c1XLBook));
						xlsheet[num, num2 + 13].SetValue(Convert.ToDecimal(dataTable.Rows[i]["thuoc"]), HamDungChung.styleNumber_Right(c1XLBook));
						xlsheet[num, num2 + 14].SetValue(Convert.ToDecimal(dataTable.Rows[i]["mau"]), HamDungChung.styleNumber_Right(c1XLBook));
						xlsheet[num, num2 + 15].SetValue(Convert.ToDecimal(dataTable.Rows[i]["pttt"]), HamDungChung.styleNumber_Right(c1XLBook));
						xlsheet[num, num2 + 16].SetValue(Convert.ToDecimal(dataTable.Rows[i]["vtyt"]), HamDungChung.styleNumber_Right(c1XLBook));
						xlsheet[num, num2 + 17].SetValue(Convert.ToDecimal(dataTable.Rows[i]["t_dvkt_tyle"]), HamDungChung.styleNumber_Right(c1XLBook));
						xlsheet[num, num2 + 18].SetValue(Convert.ToDecimal(dataTable.Rows[i]["t_thuoc_tyle"]), HamDungChung.styleNumber_Right(c1XLBook));
						xlsheet[num, num2 + 19].SetValue(Convert.ToDecimal(dataTable.Rows[i]["t_vtyt_tyle"]), HamDungChung.styleNumber_Right(c1XLBook));
						xlsheet[num, num2 + 20].SetValue(Convert.ToDecimal(dataTable.Rows[i]["tiencong"]), HamDungChung.styleNumber_Right(c1XLBook));
						xlsheet[num, num2 + 21].SetValue(Convert.ToDecimal(dataTable.Rows[i]["t_giuong"]), HamDungChung.styleNumber_Right(c1XLBook));
						xlsheet[num, num2 + 22].SetValue(Convert.ToDecimal(dataTable.Rows[i]["VanChuyen"]), HamDungChung.styleNumber_Right(c1XLBook));
						xlsheet[num, num2 + 23].SetValue(Convert.ToDecimal(dataTable.Rows[i]["bnct"]), HamDungChung.styleNumber_Right(c1XLBook));
						xlsheet[num, num2 + 24].SetValue(Convert.ToDecimal(dataTable.Rows[i]["bhct"]), HamDungChung.styleNumber_Right(c1XLBook));
						xlsheet[num, num2 + 25].SetValue(Convert.ToDecimal(dataTable.Rows[i]["qds"]), HamDungChung.styleNumber_Right(c1XLBook));
						num++;
					}
					xlsheet[num, num2].SetValue(Convert.ToString("TỔNG CỘNG: "), HamDungChung.styleStringLeft_Bold(c1XLBook));
					xlsheet[num, num2 + 9].SetValue(Convert.ToDecimal(dataTable.Compute("sum(songay_dieutri)", "1=1")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
					xlsheet[num, num2 + 10].SetValue(Convert.ToDecimal(dataTable.Compute("sum(tongcong)", "1=1")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
					xlsheet[num, num2 + 11].SetValue(Convert.ToDecimal(dataTable.Compute("sum(xn)", "1=1")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
					xlsheet[num, num2 + 12].SetValue(Convert.ToDecimal(dataTable.Compute("sum(cdha)", "1=1")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
					xlsheet[num, num2 + 13].SetValue(Convert.ToDecimal(dataTable.Compute("sum(thuoc)", "1=1")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
					xlsheet[num, num2 + 14].SetValue(Convert.ToDecimal(dataTable.Compute("sum(mau)", "1=1")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
					xlsheet[num, num2 + 15].SetValue(Convert.ToDecimal(dataTable.Compute("sum(pttt)", "1=1")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
					xlsheet[num, num2 + 16].SetValue(Convert.ToDecimal(dataTable.Compute("sum(vtyt)", "1=1")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
					xlsheet[num, num2 + 17].SetValue(Convert.ToDecimal(dataTable.Compute("sum(t_dvkt_tyle)", "1=1")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
					xlsheet[num, num2 + 18].SetValue(Convert.ToDecimal(dataTable.Compute("sum(t_thuoc_tyle)", "1=1")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
					xlsheet[num, num2 + 19].SetValue(Convert.ToDecimal(dataTable.Compute("sum(t_vtyt_tyle)", "1=1")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
					xlsheet[num, num2 + 20].SetValue(Convert.ToDecimal(dataTable.Compute("sum(tiencong)", "1=1")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
					xlsheet[num, num2 + 21].SetValue(Convert.ToDecimal(dataTable.Compute("sum(t_giuong)", "1=1")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
					xlsheet[num, num2 + 22].SetValue(Convert.ToDecimal(dataTable.Compute("sum(VanChuyen)", "1=1")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
					xlsheet[num, num2 + 23].SetValue(Convert.ToDecimal(dataTable.Compute("sum(bnct)", "1=1")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
					xlsheet[num, num2 + 24].SetValue(Convert.ToDecimal(dataTable.Compute("sum(bhct)", "1=1")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
					xlsheet[num, num2 + 25].SetValue(Convert.ToDecimal(dataTable.Compute("sum(qds)", "1=1")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
					num++;
					string value2 = string.Format("Ngày {0} tháng {1} năm {2}", this.dtCreateDate.Value.Day, this.dtCreateDate.Value.Month, this.dtCreateDate.Value.Year);
					xlsheet[num + 2, 23].SetValue(value2, HamDungChung.styleStringCenter_UnBorder(c1XLBook));
					xlsheet[num + 3, 2].SetValue("NGƯỜI LẬP BẢNG", HamDungChung.styleStringCenter_UnBorder(c1XLBook));
					xlsheet[num + 3, 9].SetValue("PHÒNG KẾ HOẠCH TỔNG HỢP", HamDungChung.styleStringCenter_UnBorder(c1XLBook));
					xlsheet[num + 3, 15].SetValue("PHÒNG TÀI CHÍNH KẾ TOÁN", HamDungChung.styleStringCenter_UnBorder(c1XLBook));
					xlsheet[num + 3, 23].SetValue("GIÁM ĐỐC BỆNH VIỆN", HamDungChung.styleStringCenter_UnBorder(c1XLBook));
					string text2 = Convert.ToString(DateTime.Now.ToString("yyyyMMddhhmmss"));
					string path = AppDomain.CurrentDomain.BaseDirectory + "TemplateExcel\\ExportExcel\\";
					if (!Directory.Exists(path))
					{
						Directory.CreateDirectory(path);
					}
					c1XLBook.Save(string.Concat(new string[]
					{
						AppDomain.CurrentDomain.BaseDirectory,
						"\\TemplateExcel\\ExportExcel\\",
						text,
						text2,
						".xls"
					}));
					Process.Start(new ProcessStartInfo(string.Concat(new string[]
					{
						AppDomain.CurrentDomain.BaseDirectory,
						"\\TemplateExcel\\ExportExcel\\",
						text,
						text2,
						".xls"
					})));
				}
			}
			else
			{
				DataRow[] source = (from u in this._mdtReport.Select()
				orderby u["DoiTuong"]
				select u).ToArray<DataRow>();
				string text = "BHYT_80A_TH";
				string pathExcel = Utility.GetPathExcel(text);
				C1XLBook c1XLBook = new C1XLBook();
				c1XLBook.Load(pathExcel);
				c1XLBook.DefaultFont = new Font("Time New Roman", 11f, FontStyle.Regular);
				XLSheet xlsheet = c1XLBook.Sheets[0];
				DataTable dataTable = source.CopyToDataTable<DataRow>();
				int num = 12;
				int num2 = 0;
				string value = string.Format("Từ ngày {0} đến ngày {1}", this.dtpFromDate.Value.ToString("dd/MM/yyyy"), this.dtpToDate.Value.ToString("dd/MM/yyyy"));
				xlsheet[5, num2].SetValue(value, HamDungChung.styleStringCenter(c1XLBook));
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					if (i == 0)
					{
						string[] array = Convert.ToString(dataTable.Rows[i]["DoiTuong"]).Split(new char[]
						{
							'.'
						});
						xlsheet[num, num2].SetValue(array[0], HamDungChung.styleStringLeft_Bold(c1XLBook));
						xlsheet[num, num2 + 1].SetValue(array[1].Trim(), HamDungChung.styleStringLeft_Bold(c1XLBook));
						xlsheet[num, num2 + 2].SetValue(Convert.ToDecimal(dataTable.Compute("count(ma_luotkham)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						xlsheet[num, num2 + 3].SetValue(Convert.ToDecimal(dataTable.Compute("sum(songay_dieutri)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						xlsheet[num, num2 + 4].SetValue(Convert.ToDecimal(dataTable.Compute("sum(tongcong)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						xlsheet[num, num2 + 5].SetValue(Convert.ToDecimal(dataTable.Compute("sum(xn)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						xlsheet[num, num2 + 6].SetValue(Convert.ToDecimal(dataTable.Compute("sum(cdha)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						xlsheet[num, num2 + 7].SetValue(Convert.ToDecimal(dataTable.Compute("sum(thuoc)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						xlsheet[num, num2 + 8].SetValue(Convert.ToDecimal(dataTable.Compute("sum(mau)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						xlsheet[num, num2 + 9].SetValue(Convert.ToDecimal(dataTable.Compute("sum(pttt)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						xlsheet[num, num2 + 10].SetValue(Convert.ToDecimal(dataTable.Compute("sum(vtyt)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						xlsheet[num, num2 + 11].SetValue(Convert.ToDecimal(dataTable.Compute("sum(t_dvkt_tyle)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						xlsheet[num, num2 + 12].SetValue(Convert.ToDecimal(dataTable.Compute("sum(t_thuoc_tyle)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						xlsheet[num, num2 + 13].SetValue(Convert.ToDecimal(dataTable.Compute("sum(t_vtyt_tyle)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						xlsheet[num, num2 + 14].SetValue(Convert.ToDecimal(dataTable.Compute("sum(tiencong)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						xlsheet[num, num2 + 15].SetValue(Convert.ToDecimal(dataTable.Compute("sum(t_giuong)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						xlsheet[num, num2 + 16].SetValue(Convert.ToDecimal(dataTable.Compute("sum(VanChuyen)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						xlsheet[num, num2 + 17].SetValue(Convert.ToDecimal(dataTable.Compute("sum(bnct)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						xlsheet[num, num2 + 18].SetValue(Convert.ToDecimal(dataTable.Compute("sum(bhct)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						xlsheet[num, num2 + 19].SetValue(Convert.ToDecimal(dataTable.Compute("sum(qds)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						num++;
					}
					else if (dataTable.Rows[i]["DoiTuong"].ToString() != dataTable.Rows[i - 1]["DoiTuong"].ToString())
					{
						string[] array = Convert.ToString(dataTable.Rows[i]["DoiTuong"]).Split(new char[]
						{
							'.'
						});
						xlsheet[num, num2].SetValue(array[0], HamDungChung.styleStringLeft_Bold(c1XLBook));
						xlsheet[num, num2 + 1].SetValue(array[1].Trim(), HamDungChung.styleStringLeft_Bold(c1XLBook));
						xlsheet[num, num2 + 2].SetValue(Convert.ToDecimal(dataTable.Compute("count(ma_luotkham)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						xlsheet[num, num2 + 3].SetValue(Convert.ToDecimal(dataTable.Compute("sum(songay_dieutri)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						xlsheet[num, num2 + 4].SetValue(Convert.ToDecimal(dataTable.Compute("sum(tongcong)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						xlsheet[num, num2 + 5].SetValue(Convert.ToDecimal(dataTable.Compute("sum(xn)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						xlsheet[num, num2 + 6].SetValue(Convert.ToDecimal(dataTable.Compute("sum(cdha)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						xlsheet[num, num2 + 7].SetValue(Convert.ToDecimal(dataTable.Compute("sum(thuoc)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						xlsheet[num, num2 + 8].SetValue(Convert.ToDecimal(dataTable.Compute("sum(mau)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						xlsheet[num, num2 + 9].SetValue(Convert.ToDecimal(dataTable.Compute("sum(pttt)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						xlsheet[num, num2 + 10].SetValue(Convert.ToDecimal(dataTable.Compute("sum(vtyt)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						xlsheet[num, num2 + 11].SetValue(Convert.ToDecimal(dataTable.Compute("sum(t_dvkt_tyle)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						xlsheet[num, num2 + 12].SetValue(Convert.ToDecimal(dataTable.Compute("sum(t_thuoc_tyle)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						xlsheet[num, num2 + 13].SetValue(Convert.ToDecimal(dataTable.Compute("sum(t_vtyt_tyle)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						xlsheet[num, num2 + 14].SetValue(Convert.ToDecimal(dataTable.Compute("sum(tiencong)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						xlsheet[num, num2 + 15].SetValue(Convert.ToDecimal(dataTable.Compute("sum(t_giuong)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						xlsheet[num, num2 + 16].SetValue(Convert.ToDecimal(dataTable.Compute("sum(VanChuyen)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						xlsheet[num, num2 + 17].SetValue(Convert.ToDecimal(dataTable.Compute("sum(bnct)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						xlsheet[num, num2 + 18].SetValue(Convert.ToDecimal(dataTable.Compute("sum(bhct)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						xlsheet[num, num2 + 19].SetValue(Convert.ToDecimal(dataTable.Compute("sum(qds)", "Doituong = '" + Convert.ToString(dataTable.Rows[i]["DoiTuong"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
						num++;
					}
				}
				xlsheet[num, num2].SetValue(Convert.ToString("TỔNG CỘNG: "), HamDungChung.styleStringLeft_Bold(c1XLBook));
				xlsheet[num, num2 + 2].SetValue(Convert.ToDecimal(dataTable.Compute("count(ma_luotkham)", "1=1")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
				xlsheet[num, num2 + 3].SetValue(Convert.ToDecimal(dataTable.Compute("sum(songay_dieutri)", "1=1")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
				xlsheet[num, num2 + 4].SetValue(Convert.ToDecimal(dataTable.Compute("sum(tongcong)", "1=1")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
				xlsheet[num, num2 + 5].SetValue(Convert.ToDecimal(dataTable.Compute("sum(xn)", "1=1")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
				xlsheet[num, num2 + 6].SetValue(Convert.ToDecimal(dataTable.Compute("sum(cdha)", "1=1")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
				xlsheet[num, num2 + 7].SetValue(Convert.ToDecimal(dataTable.Compute("sum(thuoc)", "1=1")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
				xlsheet[num, num2 + 8].SetValue(Convert.ToDecimal(dataTable.Compute("sum(mau)", "1=1")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
				xlsheet[num, num2 + 9].SetValue(Convert.ToDecimal(dataTable.Compute("sum(pttt)", "1=1")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
				xlsheet[num, num2 + 10].SetValue(Convert.ToDecimal(dataTable.Compute("sum(vtyt)", "1=1")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
				xlsheet[num, num2 + 11].SetValue(Convert.ToDecimal(dataTable.Compute("sum(t_dvkt_tyle)", "1=1")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
				xlsheet[num, num2 + 12].SetValue(Convert.ToDecimal(dataTable.Compute("sum(t_thuoc_tyle)", "1=1")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
				xlsheet[num, num2 + 13].SetValue(Convert.ToDecimal(dataTable.Compute("sum(t_vtyt_tyle)", "1=1")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
				xlsheet[num, num2 + 14].SetValue(Convert.ToDecimal(dataTable.Compute("sum(tiencong)", "1=1")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
				xlsheet[num, num2 + 15].SetValue(Convert.ToDecimal(dataTable.Compute("sum(t_giuong)", "1=1")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
				xlsheet[num, num2 + 16].SetValue(Convert.ToDecimal(dataTable.Compute("sum(VanChuyen)", "1=1")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
				xlsheet[num, num2 + 17].SetValue(Convert.ToDecimal(dataTable.Compute("sum(bnct)", "1=1")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
				xlsheet[num, num2 + 18].SetValue(Convert.ToDecimal(dataTable.Compute("sum(bhct)", "1=1")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
				xlsheet[num, num2 + 19].SetValue(Convert.ToDecimal(dataTable.Compute("sum(qds)", "1=1")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
				num++;
				string value2 = string.Format("Ngày {0} tháng {1} năm {2}", this.dtCreateDate.Value.Day, this.dtCreateDate.Value.Month, this.dtCreateDate.Value.Year);
				xlsheet[num + 2, 11].SetValue(value2, HamDungChung.styleStringCenter_UnBorder(c1XLBook));
				xlsheet[num + 3, 2].SetValue("NGƯỜI LẬP BẢNG", HamDungChung.styleStringCenter_UnBorder(c1XLBook));
				xlsheet[num + 3, 7].SetValue("PHÒNG KẾ HOẠCH TỔNG HỢP", HamDungChung.styleStringCenter_UnBorder(c1XLBook));
				xlsheet[num + 3, 11].SetValue("PHÒNG TÀI CHÍNH KẾ TOÁN", HamDungChung.styleStringCenter_UnBorder(c1XLBook));
				xlsheet[num + 3, 15].SetValue("GIÁM ĐỐC BỆNH VIỆN", HamDungChung.styleStringCenter_UnBorder(c1XLBook));
				string text2 = Convert.ToString(DateTime.Now.ToString("yyyyMMddhhmmss"));
				string path = AppDomain.CurrentDomain.BaseDirectory + "TemplateExcel\\ExportExcel\\";
				if (!Directory.Exists(path))
				{
					Directory.CreateDirectory(path);
				}
				c1XLBook.Save(string.Concat(new string[]
				{
					AppDomain.CurrentDomain.BaseDirectory,
					"\\TemplateExcel\\ExportExcel\\",
					text,
					text2,
					".xls"
				}));
				Process.Start(new ProcessStartInfo(string.Concat(new string[]
				{
					AppDomain.CurrentDomain.BaseDirectory,
					"\\TemplateExcel\\ExportExcel\\",
					text,
					text2,
					".xls"
				})));
			}
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x00097B8B File Offset: 0x00095D8B
		private void cmdPreview_Click(object sender, EventArgs e)
		{
			this.PrintReport(true);
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x00097B96 File Offset: 0x00095D96
		private void cmdPrint_Click(object sender, EventArgs e)
		{
			this.PrintReport(false);
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x00097BA4 File Offset: 0x00095DA4
		private void PrintReport(bool view)
		{
			try
			{
				if (this._mdtReport != null)
				{
					if (this._mdtReport.Rows.Count > 0 && this._mdtReport.Columns.Count > 0)
					{
						string pVal = "";
						string path = "";
						THU_VIEN_CHUNG.CreateXML(this._mdtReport, "BHYT_80A_CT.XML");
						if (this.optChitiet.Checked)
						{
							string text = "BHYT_80A_CT";
							ReportDocument report = Utility.GetReport(text, ref pVal, ref path);
							if (report != null)
							{
								frmPrintPreview frmPrintPreview = new frmPrintPreview(this.baocaO_TIEUDE1.txtTieuDe.Text, report, true, this._mdtReport.Rows.Count > 0);
								report.Database.Tables[0].SetDataSource(this._mdtReport);
								frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
								frmPrintPreview.mv_sReportCode = text;
								Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
								Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
								Utility.SetParameterValue(report, "Telephone", globalVariables.Branch_Phone);
								Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
								Utility.SetParameterValue(report, "FromDateToDate", this.dtpFromDate.Value.ToString("dd/MM/yyyy") + " ĐẾN NGÀY " + this.dtpToDate.Value.ToString("dd/MM/yyyy"));
								Utility.SetParameterValue(report, "sTitleReport", pVal);
								Utility.SetParameterValue(report, "NTN", Utility.FormatDateTimeWithThanhPho(this.dtCreateDate.Value));
								Utility.SetParameterValue(report, "TongTien", this.ChuyenDoiSoThanhChu());
								Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
								frmPrintPreview.crptViewer.ReportSource = report;
								if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInBienlai, view))
								{
									frmPrintPreview.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInBienlai, 1);
									frmPrintPreview.ShowDialog();
								}
								else
								{
									report.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
									report.PrintToPrinter(1, false, 0, 0);
								}
								if (THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_80A_CT_THEMCOT_MALANKHAM", false) == "1")
								{
									ReportDocument report2 = Utility.GetReport("BHYT_80A_CT_THEMCOT_MALANKHAM", ref pVal, ref path);
									if (report2 == null)
									{
										return;
									}
									frmPrintPreview frmPrintPreview2 = new frmPrintPreview(this.baocaO_TIEUDE1.txtTieuDe.Text, report2, true, this._mdtReport.Rows.Count > 0);
									report2.Database.Tables[0].SetDataSource(this._mdtReport);
									frmPrintPreview2.mv_sReportFileName = Path.GetFileName(path);
									frmPrintPreview2.mv_sReportCode = "BHYT_80A_CT";
									Utility.SetParameterValue(report2, "ParentBranchName", globalVariables.ParentBranch_Name);
									Utility.SetParameterValue(report2, "Address", globalVariables.Branch_Address);
									Utility.SetParameterValue(report2, "Telephone", globalVariables.Branch_Phone);
									Utility.SetParameterValue(report2, "BranchName", globalVariables.Branch_Name);
									Utility.SetParameterValue(report2, "FromDateToDate", this.dtpFromDate.Value.ToString("dd/MM/yyyy") + " ĐẾN NGÀY " + this.dtpToDate.Value.ToString("dd/MM/yyyy"));
									Utility.SetParameterValue(report2, "sTitleReport", pVal);
									Utility.SetParameterValue(report2, "NTN", Utility.FormatDateTimeWithThanhPho(this.dtCreateDate.Value));
									Utility.SetParameterValue(report2, "TongTien", this.ChuyenDoiSoThanhChu());
									Utility.SetParameterValue(report2, "txtTrinhky", Utility.getTrinhky(frmPrintPreview2.mv_sReportFileName, globalVariables.SysDate));
									frmPrintPreview2.crptViewer.ReportSource = report2;
									if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInBienlai, view))
									{
										frmPrintPreview2.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInBienlai, 1);
										frmPrintPreview2.ShowDialog();
									}
									else
									{
										report2.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
										report2.PrintToPrinter(1, false, 0, 0);
									}
									Utility.FreeMemory(report2);
								}
								Utility.FreeMemory(report);
							}
						}
						else if (this.optTonghop.Checked)
						{
							string text = "BHYT_80A_TH";
							ReportDocument report = Utility.GetReport(text, ref pVal, ref path);
							if (report != null)
							{
								frmPrintPreview frmPrintPreview = new frmPrintPreview(this.baocaO_TIEUDE1.txtTieuDe.Text, report, true, this._mdtReport.Rows.Count > 0);
								report.Database.Tables[0].SetDataSource(this._mdtReport);
								frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
								frmPrintPreview.mv_sReportCode = text;
								Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
								Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
								Utility.SetParameterValue(report, "Telephone", globalVariables.Branch_Phone);
								Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
								Utility.SetParameterValue(report, "FromDateToDate", this.dtpFromDate.Value.ToString("dd/MM/yyyy") + " ĐẾN NGÀY " + this.dtpToDate.Value.ToString("dd/MM/yyyy"));
								Utility.SetParameterValue(report, "sTitleReport", pVal);
								Utility.SetParameterValue(report, "NTN", Utility.FormatDateTimeWithThanhPho(this.dtCreateDate.Value));
								Utility.SetParameterValue(report, "TongTien", this.ChuyenDoiSoThanhChu());
								Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
								frmPrintPreview.crptViewer.ReportSource = report;
								if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInBienlai, view))
								{
									frmPrintPreview.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInBienlai, 1);
									frmPrintPreview.ShowDialog();
								}
								else
								{
									report.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
									report.PrintToPrinter(1, false, 0, 0);
								}
								Utility.FreeMemory(report);
							}
						}
						else
						{
							MessageBox.Show("Chọn lựa không chính xác", "THÔNG BÁO", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x00098414 File Offset: 0x00096614
		private string ChuyenDoiSoThanhChu()
		{
			EnumerableRowCollection<decimal> source = from tongtien in this._mdtReport.AsEnumerable()
			let x = Utility.DecimaltoDbnull(tongtien["BHCT"], 0) + Utility.DecimaltoDbnull(tongtien["QDS"], 0)
			select x;
			decimal num = source.Sum();
			return new MoneyByLetter().sMoneyToLetter(num.ToString());
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x00098499 File Offset: 0x00096699
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			this.SearchData();
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x000984A4 File Offset: 0x000966A4
		private void SearchData()
		{
			try
			{
				this._mdtReport = new BAOCAO_BHYT().BHYT_80A(this.dtpFromDate.Value, this.dtpToDate.Value, "BHYT");
				this.ModifyCommands();
				this.ProcessData();
				this.grdList.DataSource = this._mdtReport;
				this.grdExcel.DataSource = this._mdtReport;
				this.grExcel9324.DataSource = this._mdtReport;
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x00098554 File Offset: 0x00096754
		private void ModifyCommands()
		{
			this.cmdPrint.Enabled = (this._mdtReport != null && this._mdtReport.Rows.Count > 0);
			this.cmdPreview.Enabled = this.cmdPrint.Enabled;
			this.cmdExcel.Enabled = this.cmdPrint.Enabled;
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x000985BC File Offset: 0x000967BC
		private void ProcessData()
		{
			try
			{
				Utility.ResetProgressBar(this.prgBar, this._mdtReport.Rows.Count, true);
				if (!this._mdtReport.Columns.Contains("NamQT"))
				{
					this._mdtReport.Columns.Add("NamQT", typeof(string), this.dtpToDate.Value.Year.ToString());
				}
				if (!this._mdtReport.Columns.Contains("ThangQT"))
				{
					this._mdtReport.Columns.Add("ThangQT", typeof(string), this.dtpToDate.Value.Month.ToString());
				}
				if (!this._mdtReport.Columns.Contains("LoaiKCB"))
				{
					this._mdtReport.Columns.Add("LoaiKCB", typeof(string));
				}
				if (!this._mdtReport.Columns.Contains("NoiTT"))
				{
					this._mdtReport.Columns.Add("NoiTT", typeof(string));
				}
				if (!this._mdtReport.Columns.Contains("DoiTuong"))
				{
					this._mdtReport.Columns.Add("DoiTuong", typeof(string));
				}
				if (!this._mdtReport.Columns.Contains("Tuyen"))
				{
					this._mdtReport.Columns.Add("Tuyen", typeof(int));
				}
				foreach (object obj in this._mdtReport.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataRow["dung_tuyen"].ToString() == "1")
					{
						dataRow["ten_dung_tuyen"] = "I. Đúng Tuyến";
					}
					else if (dataRow["dung_tuyen"].ToString() == "0")
					{
						dataRow["ten_dung_tuyen"] = "II. Trái Tuyến";
					}
					else
					{
						dataRow["ten_dung_tuyen"] = "III. Dịch Vụ";
					}
					if (dataRow[KcbLuotkham.Columns.MaNoicapBhyt].ToString() == globalVariables.gv_strNoicapBHYT)
					{
						if (dataRow[KcbLuotkham.Columns.MaKcbbd].ToString() == globalVariables.gv_strNoiDKKCBBD)
						{
							dataRow["DoiTuong"] = globalVariables.GvStrTendoituongNoiTinhKcbbd;
							dataRow["Tuyen"] = 1;
						}
						else
						{
							dataRow["DoiTuong"] = globalVariables.GvStrTendoituongNoitinhKhongKcbbd;
							dataRow["Tuyen"] = 2;
						}
					}
					else
					{
						dataRow["DoiTuong"] = globalVariables.GvStrTendoituongNgoaitinh;
						dataRow["Tuyen"] = 3;
					}
					if (string.IsNullOrEmpty(dataRow["ten_nhombhyt"].ToString()))
					{
						dataRow["ten_nhombhyt"] = "Dịch vụ";
						dataRow["Tuyen"] = 0;
					}
					dataRow["NoiTT"] = "CSKCB";
					dataRow["LoaiKCB"] = "Ngoại";
					UIAction.SetValue4Prg(this.prgBar, 1);
				}
				this._mdtReport.AcceptChanges();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x000989D0 File Offset: 0x00096BD0
		private void dtpFromDate_ValueChanged(object sender, EventArgs e)
		{
			if (this.dtpFromDate.Value > this.dtpToDate.Value)
			{
				this.dtpToDate.Value = this.dtpFromDate.Value;
			}
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x00098A1C File Offset: 0x00096C1C
		private void dtpToDate_ValueChanged(object sender, EventArgs e)
		{
			if (this.dtpFromDate.Value > this.dtpToDate.Value)
			{
				this.dtpFromDate.Value = this.dtpToDate.Value;
			}
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x00098A68 File Offset: 0x00096C68
		private void radChonQuy_CheckedChanged(object sender, EventArgs e)
		{
			if (this.radChonQuy.Checked)
			{
				DateTime value = default(DateTime);
				DateTime value2 = default(DateTime);
				string text = Utility.sDbnull(this.cboQuy.SelectedValue);
				if (text != null)
				{
					if (text == "1")
					{
						value = new DateTime(this.dtpNam.Value.Year, 1, 1);
						value2 = new DateTime(this.dtpNam.Value.Year, 3, 31);
						goto IL_1C5;
					}
					if (text == "2")
					{
						value = new DateTime(this.dtpNam.Value.Year, 4, 1);
						value2 = new DateTime(this.dtpNam.Value.Year, 6, 30);
						goto IL_1C5;
					}
					if (text == "3")
					{
						value = new DateTime(this.dtpNam.Value.Year, 7, 1);
						value2 = new DateTime(this.dtpNam.Value.Year, 9, 30);
						goto IL_1C5;
					}
					if (text == "4")
					{
						value = new DateTime(this.dtpNam.Value.Year, 10, 1);
						value2 = new DateTime(this.dtpNam.Value.Year, 12, 31);
						goto IL_1C5;
					}
				}
				value = new DateTime(this.dtpNam.Value.Year, 1, 1);
				value2 = new DateTime(this.dtpNam.Value.Year, 12, 31);
				IL_1C5:
				this.dtpFromDate.Value = value;
				this.dtpToDate.Value = value2;
			}
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x00098C58 File Offset: 0x00096E58
		private void radChonThang_CheckedChanged(object sender, EventArgs e)
		{
			if (this.radChonThang.Checked)
			{
				this.cboThang.SelectedIndex = 0;
				object selectedValue = this.cboThang.SelectedValue;
				DateTime value = new DateTime(this.dtpNam.Value.Year, Utility.Int32Dbnull(selectedValue), 1);
				this.dtpFromDate.Value = value;
				DateTime value2 = value.AddMonths(1).AddDays(-1.0);
				this.dtpToDate.Value = value2;
			}
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x00098CEC File Offset: 0x00096EEC
		private void radChonNam_CheckedChanged(object sender, EventArgs e)
		{
			if (this.radChonNam.Checked)
			{
				DateTime value = this.dtpNam.Value;
				DateTime value2 = new DateTime(this.dtpNam.Value.Year, 1, 1);
				this.dtpFromDate.Value = value2;
				DateTime value3 = new DateTime(this.dtpNam.Value.Year, 12, 31);
				this.dtpToDate.Value = value3;
			}
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x00098D74 File Offset: 0x00096F74
		private void cboThang_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.radChonThang.Checked)
			{
				object selectedValue = this.cboThang.SelectedValue;
				DateTime value = new DateTime(this.dtpNam.Value.Year, Utility.Int32Dbnull(selectedValue), 1);
				this.dtpFromDate.Value = value;
				DateTime value2 = value.AddMonths(1).AddDays(-1.0);
				this.dtpToDate.Value = value2;
			}
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x00098DFC File Offset: 0x00096FFC
		private void cboQuy_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.radChonQuy.Checked)
			{
				DateTime value = default(DateTime);
				DateTime value2 = default(DateTime);
				string text = Utility.sDbnull(this.cboQuy.SelectedValue);
				if (text != null)
				{
					if (text == "1")
					{
						value = new DateTime(this.dtpNam.Value.Year, 1, 1);
						value2 = new DateTime(this.dtpNam.Value.Year, 3, 31);
						goto IL_1C5;
					}
					if (text == "2")
					{
						value = new DateTime(this.dtpNam.Value.Year, 4, 1);
						value2 = new DateTime(this.dtpNam.Value.Year, 6, 30);
						goto IL_1C5;
					}
					if (text == "3")
					{
						value = new DateTime(this.dtpNam.Value.Year, 7, 1);
						value2 = new DateTime(this.dtpNam.Value.Year, 9, 30);
						goto IL_1C5;
					}
					if (text == "4")
					{
						value = new DateTime(this.dtpNam.Value.Year, 10, 1);
						value2 = new DateTime(this.dtpNam.Value.Year, 12, 31);
						goto IL_1C5;
					}
				}
				value = new DateTime(this.dtpNam.Value.Year, 1, 1);
				value2 = new DateTime(this.dtpNam.Value.Year, 12, 31);
				IL_1C5:
				this.dtpFromDate.Value = value;
				this.dtpToDate.Value = value2;
			}
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x00098FEC File Offset: 0x000971EC
		private void dtpNam_ValueChanged(object sender, EventArgs e)
		{
			if (this.radChonNam.Checked)
			{
				DateTime value = this.dtpNam.Value;
				DateTime value2 = new DateTime(this.dtpNam.Value.Year, 1, 1);
				this.dtpFromDate.Value = value2;
				DateTime value3 = new DateTime(this.dtpNam.Value.Year, 12, 31);
				this.dtpToDate.Value = value3;
			}
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x00099074 File Offset: 0x00097274
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x000990AC File Offset: 0x000972AC
		private void InitializeComponent()
		{
			this.components = new Container();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(BHYT_80A));
			UIComboBoxItem uicomboBoxItem = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem2 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem3 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem4 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem5 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem6 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem7 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem8 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem9 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem10 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem11 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem12 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem13 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem14 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem15 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem16 = new UIComboBoxItem();
			GridEXLayout gridEXLayout = new GridEXLayout();
			GridEXLayout gridEXLayout2 = new GridEXLayout();
			GridEXLayout gridEXLayout3 = new GridEXLayout();
			this.pnlHeader = new Panel();
			this.baocaO_TIEUDE1 = new BAOCAO_TIEUDE();
			this.pnlSearch = new Panel();
			this.radChonNam = new UIRadioButton();
			this.radChonQuy = new UIRadioButton();
			this.radChonNgay = new UIRadioButton();
			this.radChonThang = new UIRadioButton();
			this.dtpNam = new CalendarCombo();
			this.cboQuy = new UIComboBox();
			this.cboThang = new UIComboBox();
			this.label4 = new Label();
			this.cboObject = new ComboBox();
			this.cmdSearch = new UIButton();
			this.label3 = new Label();
			this.dtpToDate = new CalendarCombo();
			this.dtpFromDate = new CalendarCombo();
			this.label1 = new Label();
			this.label2 = new Label();
			this.label5 = new Label();
			this.dtCreateDate = new CalendarCombo();
			this.groupBox1 = new GroupBox();
			this.optChitiet = new RadioButton();
			this.optTonghop = new RadioButton();
			this.pnlfunctions = new Panel();
			this.uiGroupBox1 = new UIGroupBox();
			this.rad80AHD = new UIRadioButton();
			this.rad3360 = new UIRadioButton();
			this.prgBar = new ProgressBar();
			this.cmdExcel = new UIButton();
			this.cmdPrint = new UIButton();
			this.cmdPreview = new UIButton();
			this.pnlMain = new Panel();
			this.groupBox2 = new GroupBox();
			this.grExcel9324 = new GridEX();
			this.grdExcel = new GridEX();
			this.grdList = new GridEX();
			this.toolTip1 = new ToolTip(this.components);
			this.saveFileDialog1 = new SaveFileDialog();
			this.gridEXExporter1 = new GridEXExporter(this.components);
			this.pnlHeader.SuspendLayout();
			this.pnlSearch.SuspendLayout();
			this.groupBox1.SuspendLayout();
			this.pnlfunctions.SuspendLayout();
			((ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			this.pnlMain.SuspendLayout();
			((ISupportInitialize)this.grExcel9324).BeginInit();
			((ISupportInitialize)this.grdExcel).BeginInit();
			((ISupportInitialize)this.grdList).BeginInit();
			base.SuspendLayout();
			this.pnlHeader.Controls.Add(this.baocaO_TIEUDE1);
			this.pnlHeader.Dock = DockStyle.Top;
			this.pnlHeader.Location = new Point(0, 0);
			this.pnlHeader.Name = "pnlHeader";
			this.pnlHeader.Size = new Size(1024, 35);
			this.pnlHeader.TabIndex = 0;
			this.baocaO_TIEUDE1.Dock = DockStyle.Top;
			this.baocaO_TIEUDE1.Location = new Point(0, 0);
			this.baocaO_TIEUDE1.MA_BAOCAO = "BHYT80ATH";
			this.baocaO_TIEUDE1.Name = "baocaO_TIEUDE1";
			this.baocaO_TIEUDE1.Phimtat = "";
			this.baocaO_TIEUDE1.PicImg = (Image)componentResourceManager.GetObject("baocaO_TIEUDE1.PicImg");
			this.baocaO_TIEUDE1.ShortcutAlignment = ContentAlignment.MiddleCenter;
			this.baocaO_TIEUDE1.ShortcutFont = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.baocaO_TIEUDE1.showHelp = false;
			this.baocaO_TIEUDE1.Size = new Size(1024, 31);
			this.baocaO_TIEUDE1.TabIndex = 0;
			this.baocaO_TIEUDE1.TIEUDE = "BẢNG TỔNG HỢP ĐỀ NGHỊ THANH TOÁN CHI PHÍ KHÁM CHỮA BỆNH NỘI TRÚ";
			this.baocaO_TIEUDE1.TitleFont = new Font("Arial", 12f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.pnlSearch.Controls.Add(this.radChonNam);
			this.pnlSearch.Controls.Add(this.radChonQuy);
			this.pnlSearch.Controls.Add(this.radChonNgay);
			this.pnlSearch.Controls.Add(this.radChonThang);
			this.pnlSearch.Controls.Add(this.dtpNam);
			this.pnlSearch.Controls.Add(this.cboQuy);
			this.pnlSearch.Controls.Add(this.cboThang);
			this.pnlSearch.Controls.Add(this.label4);
			this.pnlSearch.Controls.Add(this.cboObject);
			this.pnlSearch.Controls.Add(this.cmdSearch);
			this.pnlSearch.Controls.Add(this.label3);
			this.pnlSearch.Controls.Add(this.dtpToDate);
			this.pnlSearch.Controls.Add(this.dtpFromDate);
			this.pnlSearch.Controls.Add(this.label1);
			this.pnlSearch.Dock = DockStyle.Top;
			this.pnlSearch.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.pnlSearch.Location = new Point(0, 35);
			this.pnlSearch.Name = "pnlSearch";
			this.pnlSearch.Size = new Size(1024, 120);
			this.pnlSearch.TabIndex = 1;
			this.radChonNam.Location = new Point(496, 15);
			this.radChonNam.Name = "radChonNam";
			this.radChonNam.Size = new Size(82, 23);
			this.radChonNam.TabIndex = 57;
			this.radChonNam.Text = "Chọn Năm";
			this.radChonNam.VisualStyle = Janus.Windows.UI.VisualStyle.VS2005;
			this.radChonNam.CheckedChanged += this.radChonNam_CheckedChanged;
			this.radChonQuy.Location = new Point(272, 15);
			this.radChonQuy.Name = "radChonQuy";
			this.radChonQuy.Size = new Size(82, 23);
			this.radChonQuy.TabIndex = 56;
			this.radChonQuy.Text = "Chọn Quý";
			this.radChonQuy.VisualStyle = Janus.Windows.UI.VisualStyle.VS2005;
			this.radChonQuy.CheckedChanged += this.radChonQuy_CheckedChanged;
			this.radChonNgay.Checked = true;
			this.radChonNgay.Location = new Point(43, 47);
			this.radChonNgay.Name = "radChonNgay";
			this.radChonNgay.Size = new Size(82, 23);
			this.radChonNgay.TabIndex = 55;
			this.radChonNgay.TabStop = true;
			this.radChonNgay.Text = "Chọn ngày ";
			this.radChonNgay.VisualStyle = Janus.Windows.UI.VisualStyle.VS2005;
			this.radChonThang.Location = new Point(43, 15);
			this.radChonThang.Name = "radChonThang";
			this.radChonThang.Size = new Size(82, 23);
			this.radChonThang.TabIndex = 54;
			this.radChonThang.Text = "Chọn tháng";
			this.radChonThang.VisualStyle = Janus.Windows.UI.VisualStyle.VS2005;
			this.radChonThang.CheckedChanged += this.radChonThang_CheckedChanged;
			this.dtpNam.CustomFormat = "yyyy ";
			this.dtpNam.DateFormat = DateFormat.Custom;
			this.dtpNam.DropDownCalendar.Name = "";
			this.dtpNam.DropDownCalendar.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtpNam.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.dtpNam.Location = new Point(581, 15);
			this.dtpNam.Name = "dtpNam";
			this.dtpNam.ShowUpDown = true;
			this.dtpNam.Size = new Size(113, 21);
			this.dtpNam.TabIndex = 53;
			this.dtpNam.UseCompatibleTextRendering = true;
			this.dtpNam.Value = new DateTime(2014, 9, 11, 0, 0, 0, 0);
			this.dtpNam.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtpNam.ValueChanged += this.dtpNam_ValueChanged;
			this.cboQuy.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			uicomboBoxItem.FormatStyle.Alpha = 0;
			uicomboBoxItem.IsSeparator = false;
			uicomboBoxItem.Text = "Quý 1";
			uicomboBoxItem.Value = 1;
			uicomboBoxItem2.FormatStyle.Alpha = 0;
			uicomboBoxItem2.IsSeparator = false;
			uicomboBoxItem2.Text = "Quý 2";
			uicomboBoxItem2.Value = 2;
			uicomboBoxItem3.FormatStyle.Alpha = 0;
			uicomboBoxItem3.IsSeparator = false;
			uicomboBoxItem3.Text = "Quý 3";
			uicomboBoxItem3.Value = 3;
			uicomboBoxItem4.FormatStyle.Alpha = 0;
			uicomboBoxItem4.IsSeparator = false;
			uicomboBoxItem4.Text = "Quý 4";
			uicomboBoxItem4.Value = 4;
			this.cboQuy.Items.AddRange(new UIComboBoxItem[]
			{
				uicomboBoxItem,
				uicomboBoxItem2,
				uicomboBoxItem3,
				uicomboBoxItem4
			});
			this.cboQuy.Location = new Point(358, 15);
			this.cboQuy.Name = "cboQuy";
			this.cboQuy.Size = new Size(132, 21);
			this.cboQuy.TabIndex = 51;
			this.cboQuy.Text = "Chọn Quý";
			this.cboQuy.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
			this.cboQuy.SelectedIndexChanged += this.cboQuy_SelectedIndexChanged;
			this.cboThang.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			uicomboBoxItem5.FormatStyle.Alpha = 0;
			uicomboBoxItem5.IsSeparator = false;
			uicomboBoxItem5.Text = "Tháng 1";
			uicomboBoxItem5.Value = "1";
			uicomboBoxItem6.FormatStyle.Alpha = 0;
			uicomboBoxItem6.IsSeparator = false;
			uicomboBoxItem6.Text = "Tháng 2";
			uicomboBoxItem6.Value = "2";
			uicomboBoxItem7.FormatStyle.Alpha = 0;
			uicomboBoxItem7.IsSeparator = false;
			uicomboBoxItem7.Text = "Tháng 3";
			uicomboBoxItem7.Value = "3";
			uicomboBoxItem8.FormatStyle.Alpha = 0;
			uicomboBoxItem8.IsSeparator = false;
			uicomboBoxItem8.Text = "Tháng 4";
			uicomboBoxItem8.Value = "4";
			uicomboBoxItem9.FormatStyle.Alpha = 0;
			uicomboBoxItem9.IsSeparator = false;
			uicomboBoxItem9.Text = "Tháng 5";
			uicomboBoxItem9.Value = "5";
			uicomboBoxItem10.FormatStyle.Alpha = 0;
			uicomboBoxItem10.IsSeparator = false;
			uicomboBoxItem10.Text = "Tháng 6";
			uicomboBoxItem10.Value = "6";
			uicomboBoxItem11.FormatStyle.Alpha = 0;
			uicomboBoxItem11.IsSeparator = false;
			uicomboBoxItem11.Text = "Tháng 7";
			uicomboBoxItem11.Value = "7";
			uicomboBoxItem12.FormatStyle.Alpha = 0;
			uicomboBoxItem12.IsSeparator = false;
			uicomboBoxItem12.Text = "Tháng 8";
			uicomboBoxItem12.Value = "8";
			uicomboBoxItem13.FormatStyle.Alpha = 0;
			uicomboBoxItem13.IsSeparator = false;
			uicomboBoxItem13.Text = "Tháng 9";
			uicomboBoxItem13.Value = "9";
			uicomboBoxItem14.FormatStyle.Alpha = 0;
			uicomboBoxItem14.IsSeparator = false;
			uicomboBoxItem14.Text = "Tháng 10";
			uicomboBoxItem14.Value = "10";
			uicomboBoxItem15.FormatStyle.Alpha = 0;
			uicomboBoxItem15.IsSeparator = false;
			uicomboBoxItem15.Text = "Tháng 11";
			uicomboBoxItem15.Value = "11";
			uicomboBoxItem16.FormatStyle.Alpha = 0;
			uicomboBoxItem16.IsSeparator = false;
			uicomboBoxItem16.Text = "Tháng 12";
			uicomboBoxItem16.Value = "12";
			this.cboThang.Items.AddRange(new UIComboBoxItem[]
			{
				uicomboBoxItem5,
				uicomboBoxItem6,
				uicomboBoxItem7,
				uicomboBoxItem8,
				uicomboBoxItem9,
				uicomboBoxItem10,
				uicomboBoxItem11,
				uicomboBoxItem12,
				uicomboBoxItem13,
				uicomboBoxItem14,
				uicomboBoxItem15,
				uicomboBoxItem16
			});
			this.cboThang.Location = new Point(131, 15);
			this.cboThang.Name = "cboThang";
			this.cboThang.Size = new Size(132, 21);
			this.cboThang.TabIndex = 49;
			this.cboThang.Text = "Chọn tháng";
			this.cboThang.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
			this.cboThang.SelectedIndexChanged += this.cboThang_SelectedIndexChanged;
			this.label4.Font = new Font("Arial", 9f, FontStyle.Underline, GraphicsUnit.Point, 0);
			this.label4.ForeColor = Color.Navy;
			this.label4.Location = new Point(78, 71);
			this.label4.Name = "label4";
			this.label4.Size = new Size(622, 46);
			this.label4.TabIndex = 46;
			this.label4.Text = componentResourceManager.GetString("label4.Text");
			this.label4.TextAlign = ContentAlignment.MiddleLeft;
			this.cboObject.DropDownStyle = ComboBoxStyle.DropDownList;
			this.cboObject.FormattingEnabled = true;
			this.cboObject.Location = new Point(864, 17);
			this.cboObject.Name = "cboObject";
			this.cboObject.Size = new Size(10, 23);
			this.cboObject.TabIndex = 2;
			this.cboObject.Visible = false;
			this.cmdSearch.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.cmdSearch.Image = (Image)componentResourceManager.GetObject("cmdSearch.Image");
			this.cmdSearch.ImageSize = new Size(0, 0);
			this.cmdSearch.Location = new Point(901, 7);
			this.cmdSearch.Name = "cmdSearch";
			this.cmdSearch.Size = new Size(120, 56);
			this.cmdSearch.TabIndex = 3;
			this.cmdSearch.Text = "Tìm kiếm(F3)";
			this.toolTip1.SetToolTip(this.cmdSearch, "Nhấn vào đây để thực hiện lấy dữ liệu báo cáo BHYT.79A");
			this.cmdSearch.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
			this.label3.Location = new Point(269, 48);
			this.label3.Name = "label3";
			this.label3.Size = new Size(83, 20);
			this.label3.TabIndex = 45;
			this.label3.Text = "đến ngày";
			this.label3.TextAlign = ContentAlignment.MiddleCenter;
			this.dtpToDate.CustomFormat = "dd/MM/yyyy";
			this.dtpToDate.DateFormat = DateFormat.Custom;
			this.dtpToDate.DropDownCalendar.Name = "";
			this.dtpToDate.DropDownCalendar.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtpToDate.Location = new Point(358, 47);
			this.dtpToDate.Name = "dtpToDate";
			this.dtpToDate.ShowUpDown = true;
			this.dtpToDate.Size = new Size(132, 21);
			this.dtpToDate.TabIndex = 1;
			this.dtpToDate.Value = new DateTime(2014, 5, 6, 0, 0, 0, 0);
			this.dtpToDate.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtpFromDate.CustomFormat = "dd/MM/yyyy";
			this.dtpFromDate.DateFormat = DateFormat.Custom;
			this.dtpFromDate.DropDownCalendar.FirstDayOfWeek = CalendarDayOfWeek.Sunday;
			this.dtpFromDate.DropDownCalendar.Name = "";
			this.dtpFromDate.DropDownCalendar.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtpFromDate.Location = new Point(131, 47);
			this.dtpFromDate.Name = "dtpFromDate";
			this.dtpFromDate.ShowUpDown = true;
			this.dtpFromDate.Size = new Size(132, 21);
			this.dtpFromDate.TabIndex = 0;
			this.dtpFromDate.Value = new DateTime(2014, 5, 6, 0, 0, 0, 0);
			this.dtpFromDate.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.label1.ForeColor = Color.Black;
			this.label1.Location = new Point(861, 17);
			this.label1.Name = "label1";
			this.label1.Size = new Size(10, 23);
			this.label1.TabIndex = 43;
			this.label1.Text = "Đối tượng KCB:";
			this.label1.TextAlign = ContentAlignment.MiddleRight;
			this.label1.Visible = false;
			this.label2.Location = new Point(12, 8);
			this.label2.Name = "label2";
			this.label2.Size = new Size(87, 20);
			this.label2.TabIndex = 51;
			this.label2.Text = "Kiểu in:";
			this.label2.TextAlign = ContentAlignment.MiddleRight;
			this.label5.ForeColor = Color.Black;
			this.label5.Location = new Point(301, 11);
			this.label5.Name = "label5";
			this.label5.Size = new Size(87, 20);
			this.label5.TabIndex = 50;
			this.label5.Text = "Ngày in báo cáo";
			this.label5.TextAlign = ContentAlignment.MiddleRight;
			this.dtCreateDate.CustomFormat = "dd/MM/yyyy";
			this.dtCreateDate.DateFormat = DateFormat.Custom;
			this.dtCreateDate.DropDownCalendar.Name = "";
			this.dtCreateDate.DropDownCalendar.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2007;
			this.dtCreateDate.ForeColor = Color.Black;
			this.dtCreateDate.Location = new Point(394, 9);
			this.dtCreateDate.Name = "dtCreateDate";
			this.dtCreateDate.ShowUpDown = true;
			this.dtCreateDate.Size = new Size(131, 21);
			this.dtCreateDate.TabIndex = 49;
			this.dtCreateDate.Value = new DateTime(2014, 5, 6, 0, 0, 0, 0);
			this.dtCreateDate.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2007;
			this.groupBox1.Controls.Add(this.optChitiet);
			this.groupBox1.Controls.Add(this.optTonghop);
			this.groupBox1.Location = new Point(104, -1);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new Size(193, 33);
			this.groupBox1.TabIndex = 4;
			this.groupBox1.TabStop = false;
			this.optChitiet.AutoSize = true;
			this.optChitiet.Location = new Point(105, 11);
			this.optChitiet.Name = "optChitiet";
			this.optChitiet.Size = new Size(67, 19);
			this.optChitiet.TabIndex = 1;
			this.optChitiet.Text = "Chi Tiết";
			this.optChitiet.UseVisualStyleBackColor = true;
			this.optTonghop.AutoSize = true;
			this.optTonghop.Checked = true;
			this.optTonghop.Location = new Point(21, 10);
			this.optTonghop.Name = "optTonghop";
			this.optTonghop.Size = new Size(78, 19);
			this.optTonghop.TabIndex = 0;
			this.optTonghop.TabStop = true;
			this.optTonghop.Text = "Tổng hợp";
			this.optTonghop.UseVisualStyleBackColor = true;
			this.pnlfunctions.Controls.Add(this.uiGroupBox1);
			this.pnlfunctions.Controls.Add(this.prgBar);
			this.pnlfunctions.Controls.Add(this.label2);
			this.pnlfunctions.Controls.Add(this.label5);
			this.pnlfunctions.Controls.Add(this.cmdExcel);
			this.pnlfunctions.Controls.Add(this.dtCreateDate);
			this.pnlfunctions.Controls.Add(this.cmdPrint);
			this.pnlfunctions.Controls.Add(this.groupBox1);
			this.pnlfunctions.Controls.Add(this.cmdPreview);
			this.pnlfunctions.Dock = DockStyle.Bottom;
			this.pnlfunctions.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.pnlfunctions.Location = new Point(0, 612);
			this.pnlfunctions.Name = "pnlfunctions";
			this.pnlfunctions.Size = new Size(1024, 56);
			this.pnlfunctions.TabIndex = 2;
			this.uiGroupBox1.Controls.Add(this.rad80AHD);
			this.uiGroupBox1.Controls.Add(this.rad3360);
			this.uiGroupBox1.Location = new Point(531, 2);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new Size(112, 50);
			this.uiGroupBox1.TabIndex = 52;
			this.uiGroupBox1.VisualStyle = PanelVisualStyle.Office2003;
			this.rad80AHD.Location = new Point(8, 25);
			this.rad80AHD.Name = "rad80AHD";
			this.rad80AHD.Size = new Size(92, 23);
			this.rad80AHD.TabIndex = 1;
			this.rad80AHD.Text = "80A-HD";
			this.rad80AHD.VisualStyle = Janus.Windows.UI.VisualStyle.VS2005;
			this.rad3360.Checked = true;
			this.rad3360.Location = new Point(8, 8);
			this.rad3360.Name = "rad3360";
			this.rad3360.Size = new Size(92, 23);
			this.rad3360.TabIndex = 0;
			this.rad3360.TabStop = true;
			this.rad3360.Text = "3360";
			this.rad3360.VisualStyle = Janus.Windows.UI.VisualStyle.VS2005;
			this.prgBar.Location = new Point(3, 35);
			this.prgBar.Name = "prgBar";
			this.prgBar.Size = new Size(522, 17);
			this.prgBar.TabIndex = 18;
			this.prgBar.Visible = false;
			this.cmdExcel.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.cmdExcel.Enabled = false;
			this.cmdExcel.Image = (Image)componentResourceManager.GetObject("cmdExcel.Image");
			this.cmdExcel.ImageSize = new Size(24, 24);
			this.cmdExcel.Location = new Point(891, 14);
			this.cmdExcel.Name = "cmdExcel";
			this.cmdExcel.Size = new Size(114, 34);
			this.cmdExcel.TabIndex = 17;
			this.cmdExcel.Text = "Excel";
			this.toolTip1.SetToolTip(this.cmdExcel, "Nhấn vào đây để xuất dữ liệu báo cáo ra file excel");
			this.cmdExcel.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdPrint.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.cmdPrint.Enabled = false;
			this.cmdPrint.Image = (Image)componentResourceManager.GetObject("cmdPrint.Image");
			this.cmdPrint.ImageSize = new Size(24, 24);
			this.cmdPrint.Location = new Point(649, 14);
			this.cmdPrint.Name = "cmdPrint";
			this.cmdPrint.Size = new Size(114, 34);
			this.cmdPrint.TabIndex = 13;
			this.cmdPrint.Text = "In";
			this.cmdPrint.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdPreview.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.cmdPreview.Enabled = false;
			this.cmdPreview.Image = (Image)componentResourceManager.GetObject("cmdPreview.Image");
			this.cmdPreview.ImageSize = new Size(24, 24);
			this.cmdPreview.Location = new Point(765, 14);
			this.cmdPreview.Name = "cmdPreview";
			this.cmdPreview.Size = new Size(124, 34);
			this.cmdPreview.TabIndex = 12;
			this.cmdPreview.Text = "Xem trước khi in";
			this.cmdPreview.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
			this.pnlMain.Controls.Add(this.groupBox2);
			this.pnlMain.Controls.Add(this.grExcel9324);
			this.pnlMain.Controls.Add(this.grdExcel);
			this.pnlMain.Controls.Add(this.grdList);
			this.pnlMain.Dock = DockStyle.Fill;
			this.pnlMain.Location = new Point(0, 155);
			this.pnlMain.Name = "pnlMain";
			this.pnlMain.Size = new Size(1024, 457);
			this.pnlMain.TabIndex = 3;
			this.groupBox2.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.groupBox2.Location = new Point(531, 466);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new Size(92, 38);
			this.groupBox2.TabIndex = 52;
			this.groupBox2.TabStop = false;
			this.groupBox2.Text = "groupBox2";
			gridEXLayout.LayoutString = componentResourceManager.GetString("grExcel9324_DesignTimeLayout.LayoutString");
			this.grExcel9324.DesignTimeLayout = gridEXLayout;
			this.grExcel9324.Dock = DockStyle.Bottom;
			this.grExcel9324.DynamicFiltering = true;
			this.grExcel9324.FilterRowFormatStyle.BackColor = Color.FromArgb(255, 255, 192);
			this.grExcel9324.FilterRowUpdateMode = FilterRowUpdateMode.WhenValueChanges;
			this.grExcel9324.FocusCellDisplayMode = FocusCellDisplayMode.UseSelectedFormatStyle;
			this.grExcel9324.Font = new Font("Microsoft Sans Serif", 8.25f);
			this.grExcel9324.GroupByBoxVisible = false;
			this.grExcel9324.GroupMode = GroupMode.Collapsed;
			this.grExcel9324.GroupRowFormatStyle.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Bold);
			this.grExcel9324.GroupRowFormatStyle.FontBold = Janus.Windows.GridEX.TriState.True;
			this.grExcel9324.GroupTotalRowFormatStyle.TextAlignment = Janus.Windows.GridEX.TextAlignment.Far;
			this.grExcel9324.GroupTotals = GroupTotals.Always;
			this.grExcel9324.Location = new Point(0, 245);
			this.grExcel9324.Name = "grExcel9324";
			this.grExcel9324.RecordNavigator = true;
			this.grExcel9324.RowHeaderContent = RowHeaderContent.RowIndex;
			this.grExcel9324.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
			this.grExcel9324.Size = new Size(1024, 106);
			this.grExcel9324.TabIndex = 275;
			this.grExcel9324.TabStop = false;
			this.grExcel9324.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
			this.grExcel9324.TotalRowFormatStyle.BackColor = Color.FromArgb(255, 255, 192);
			this.grExcel9324.TotalRowPosition = TotalRowPosition.BottomFixed;
			this.grExcel9324.Visible = false;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdExcel_DesignTimeLayout.LayoutString");
			this.grdExcel.DesignTimeLayout = gridEXLayout2;
			this.grdExcel.Dock = DockStyle.Bottom;
			this.grdExcel.DynamicFiltering = true;
			this.grdExcel.FilterRowFormatStyle.BackColor = Color.FromArgb(255, 255, 192);
			this.grdExcel.FilterRowUpdateMode = FilterRowUpdateMode.WhenValueChanges;
			this.grdExcel.FocusCellDisplayMode = FocusCellDisplayMode.UseSelectedFormatStyle;
			this.grdExcel.Font = new Font("Microsoft Sans Serif", 8.25f);
			this.grdExcel.GroupByBoxVisible = false;
			this.grdExcel.GroupMode = GroupMode.Collapsed;
			this.grdExcel.GroupRowFormatStyle.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Bold);
			this.grdExcel.GroupRowFormatStyle.FontBold = Janus.Windows.GridEX.TriState.True;
			this.grdExcel.GroupTotalRowFormatStyle.TextAlignment = Janus.Windows.GridEX.TextAlignment.Far;
			this.grdExcel.GroupTotals = GroupTotals.Always;
			this.grdExcel.Location = new Point(0, 351);
			this.grdExcel.Name = "grdExcel";
			this.grdExcel.RecordNavigator = true;
			this.grdExcel.RowHeaderContent = RowHeaderContent.RowIndex;
			this.grdExcel.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdExcel.Size = new Size(1024, 106);
			this.grdExcel.TabIndex = 273;
			this.grdExcel.TabStop = false;
			this.grdExcel.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdExcel.TotalRowFormatStyle.BackColor = Color.FromArgb(255, 255, 192);
			this.grdExcel.TotalRowPosition = TotalRowPosition.BottomFixed;
			this.grdExcel.Visible = false;
			this.grdList.DefaultFilterRowComparison = FilterConditionOperator.Contains;
			gridEXLayout3.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout3;
			this.grdList.Dock = DockStyle.Fill;
			this.grdList.FilterMode = FilterMode.Automatic;
			this.grdList.FilterRowFormatStyle.BackColor = Color.FromArgb(255, 255, 192);
			this.grdList.FilterRowUpdateMode = FilterRowUpdateMode.WhenValueChanges;
			this.grdList.FocusCellDisplayMode = FocusCellDisplayMode.UseSelectedFormatStyle;
			this.grdList.Font = new Font("Arial", 9f);
			this.grdList.GroupByBoxVisible = false;
			this.grdList.GroupMode = GroupMode.Collapsed;
			this.grdList.GroupRowFormatStyle.Font = new Font("Arial", 9f, FontStyle.Bold);
			this.grdList.GroupRowFormatStyle.FontBold = Janus.Windows.GridEX.TriState.True;
			this.grdList.GroupRowFormatStyle.ForeColor = Color.FromArgb(0, 0, 64);
			this.grdList.GroupTotalRowFormatStyle.TextAlignment = Janus.Windows.GridEX.TextAlignment.Far;
			this.grdList.GroupTotals = GroupTotals.Always;
			this.grdList.Location = new Point(0, 0);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.RowHeaderContent = RowHeaderContent.RowIndex;
			this.grdList.Size = new Size(1024, 457);
			this.grdList.TabIndex = 274;
			this.grdList.TabStop = false;
			this.grdList.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.TotalRowFormatStyle.BackColor = Color.FromArgb(255, 255, 192);
			this.grdList.TotalRowPosition = TotalRowPosition.BottomFixed;
			this.grdList.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2007;
			this.gridEXExporter1.GridEX = this.grdExcel;
			base.AutoScaleMode = AutoScaleMode.None;
			base.Controls.Add(this.pnlMain);
			base.Controls.Add(this.pnlfunctions);
			base.Controls.Add(this.pnlSearch);
			base.Controls.Add(this.pnlHeader);
			base.Name = "BHYT_80A";
			base.Size = new Size(1024, 668);
			this.pnlHeader.ResumeLayout(false);
			this.pnlSearch.ResumeLayout(false);
			this.pnlSearch.PerformLayout();
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.pnlfunctions.ResumeLayout(false);
			this.pnlfunctions.PerformLayout();
			((ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.pnlMain.ResumeLayout(false);
			((ISupportInitialize)this.grExcel9324).EndInit();
			((ISupportInitialize)this.grdExcel).EndInit();
			((ISupportInitialize)this.grdList).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x04000804 RID: 2052
		private DataTable _mdtReport;

		// Token: 0x04000805 RID: 2053
		private IContainer components = null;

		// Token: 0x04000806 RID: 2054
		private Panel pnlHeader;

		// Token: 0x04000807 RID: 2055
		private Panel pnlSearch;

		// Token: 0x04000808 RID: 2056
		private Panel pnlfunctions;

		// Token: 0x04000809 RID: 2057
		private Panel pnlMain;

		// Token: 0x0400080A RID: 2058
		private GridEX grdExcel;

		// Token: 0x0400080B RID: 2059
		private GridEX grdList;

		// Token: 0x0400080C RID: 2060
		private GroupBox groupBox1;

		// Token: 0x0400080D RID: 2061
		private RadioButton optChitiet;

		// Token: 0x0400080E RID: 2062
		private RadioButton optTonghop;

		// Token: 0x0400080F RID: 2063
		private Label label3;

		// Token: 0x04000810 RID: 2064
		private CalendarCombo dtpToDate;

		// Token: 0x04000811 RID: 2065
		private CalendarCombo dtpFromDate;

		// Token: 0x04000812 RID: 2066
		private Label label1;

		// Token: 0x04000813 RID: 2067
		private Label label5;

		// Token: 0x04000814 RID: 2068
		private CalendarCombo dtCreateDate;

		// Token: 0x04000815 RID: 2069
		private UIButton cmdExcel;

		// Token: 0x04000816 RID: 2070
		private UIButton cmdPrint;

		// Token: 0x04000817 RID: 2071
		private UIButton cmdPreview;

		// Token: 0x04000818 RID: 2072
		private UIButton cmdSearch;

		// Token: 0x04000819 RID: 2073
		private Label label2;

		// Token: 0x0400081A RID: 2074
		private ToolTip toolTip1;

		// Token: 0x0400081B RID: 2075
		private ProgressBar prgBar;

		// Token: 0x0400081C RID: 2076
		private SaveFileDialog saveFileDialog1;

		// Token: 0x0400081D RID: 2077
		private GridEXExporter gridEXExporter1;

		// Token: 0x0400081E RID: 2078
		private ComboBox cboObject;

		// Token: 0x0400081F RID: 2079
		private BAOCAO_TIEUDE baocaO_TIEUDE1;

		// Token: 0x04000820 RID: 2080
		private Label label4;

		// Token: 0x04000821 RID: 2081
		private GridEX grExcel9324;

		// Token: 0x04000822 RID: 2082
		private GroupBox groupBox2;

		// Token: 0x04000823 RID: 2083
		private UIRadioButton radChonNam;

		// Token: 0x04000824 RID: 2084
		private UIRadioButton radChonQuy;

		// Token: 0x04000825 RID: 2085
		private UIRadioButton radChonNgay;

		// Token: 0x04000826 RID: 2086
		private UIRadioButton radChonThang;

		// Token: 0x04000827 RID: 2087
		private CalendarCombo dtpNam;

		// Token: 0x04000828 RID: 2088
		private UIComboBox cboQuy;

		// Token: 0x04000829 RID: 2089
		private UIComboBox cboThang;

		// Token: 0x0400082A RID: 2090
		private UIGroupBox uiGroupBox1;

		// Token: 0x0400082B RID: 2091
		private UIRadioButton rad80AHD;

		// Token: 0x0400082C RID: 2092
		private UIRadioButton rad3360;
	}
}
