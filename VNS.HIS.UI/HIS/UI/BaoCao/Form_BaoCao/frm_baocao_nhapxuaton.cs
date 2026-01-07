using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.Export;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.Baocao;
using VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.UI.BaoCao.Form_BaoCao
{
	// Token: 0x02000032 RID: 50
	public partial class frm_baocao_nhapxuaton : Form
	{
		// Token: 0x0600032E RID: 814 RVA: 0x0006635C File Offset: 0x0006455C
		public frm_baocao_nhapxuaton(string args)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.KieuKho = args.Split(new char[]
			{
				'-'
			})[0];
			this.KIEU_THUOC_VT = args.Split(new char[]
			{
				'-'
			})[1];
			this.dtNgayIn.Value = (this.dtFromDate.Value = (this.dtToDate.Value = globalVariables.SysDate));
			this.cmdExit.Click += this.cmdExit_Click;
			base.Load += this.frm_baocao_nhapxuaton_Load;
			this.chkByDate.CheckedChanged += this.chkByDate_CheckedChanged;
			this.cmdBaoCao.Click += this.cmdBaoCao_Click;
			base.KeyDown += this.frm_baocao_nhapxuaton_KeyDown;
			this.txtKho.TextChanged += this.txtKho_TextChanged;
			this.chkChanle.CheckedChanged += this.chkChanle_CheckedChanged;
			this.chkTheoNhomThuoc.CheckedChanged += this.chkTheoNhomThuoc_CheckedChanged;
			this.gridEXExporter1.GridEX = this.grdListKhoChan;
			this.CauHinh();
		}

		// Token: 0x0600032F RID: 815 RVA: 0x000664EC File Offset: 0x000646EC
		private void txtKho_TextChanged(object sender, EventArgs e)
		{
			if (this.allowChanged)
			{
				this.SelectStock();
				this.modifyTieude();
			}
		}

		// Token: 0x06000330 RID: 816 RVA: 0x00066514 File Offset: 0x00064714
		private void modifyTieude()
		{
			if (this.KIEU_THUOC_VT == "THUOC")
			{
				if (this.chkTheoNhomThuoc.Checked)
				{
					if (this._item.KieuKho == "CHAN" || (this.chkChanle.Enabled && this.chkChanle.Checked))
					{
						this.baocaO_TIEUDE1.Init("thuoc_baocao_nhapxuatton_khochan_theonhom");
						this.grdListKhoChan.BringToFront();
					}
					else
					{
						this.baocaO_TIEUDE1.Init("thuoc_baocao_nhapxuatton_khole_theonhom");
						this.grdListKhole.BringToFront();
					}
				}
				else if (this._item.KieuKho == "CHAN" || (this.chkChanle.Enabled && this.chkChanle.Checked))
				{
					this.baocaO_TIEUDE1.Init("thuoc_baocao_nhapxuatton_khochan");
					this.grdListKhoChan.BringToFront();
				}
				else
				{
					this.baocaO_TIEUDE1.Init("thuoc_baocao_nhapxuatton_khole");
					this.grdListKhole.BringToFront();
				}
			}
			else if (this.chkTheoNhomThuoc.Checked)
			{
				if (this._item.KieuKho == "CHAN" || (this.chkChanle.Enabled && this.chkChanle.Checked))
				{
					this.baocaO_TIEUDE1.Init("vt_baocao_nhapxuatton_khochan_theonhom");
					this.grdListKhoChan.BringToFront();
				}
				else
				{
					this.baocaO_TIEUDE1.Init("vt_baocao_nhapxuatton_khole_theonhom");
					this.grdListKhole.BringToFront();
				}
			}
			else if (this._item.KieuKho == "CHAN" || (this.chkChanle.Enabled && this.chkChanle.Checked))
			{
				this.baocaO_TIEUDE1.Init("vt_baocao_nhapxuatton_khochan");
				this.grdListKhoChan.BringToFront();
			}
			else
			{
				this.baocaO_TIEUDE1.Init("vt_baocao_nhapxuatton_khole");
				this.grdListKhole.BringToFront();
			}
		}

		// Token: 0x06000331 RID: 817 RVA: 0x00066779 File Offset: 0x00064979
		private void chkTheoNhomThuoc_CheckedChanged(object sender, EventArgs e)
		{
			this.modifyTieude();
		}

		// Token: 0x06000332 RID: 818 RVA: 0x00066784 File Offset: 0x00064984
		private void chkChanle_CheckedChanged(object sender, EventArgs e)
		{
			if (this._item != null && this._item.KieuKho == "CHANLE")
			{
				this.modifyTieude();
			}
		}

		// Token: 0x06000333 RID: 819 RVA: 0x000667C3 File Offset: 0x000649C3
		private void txtLoaithuoc__OnEnterMe()
		{
		}

		// Token: 0x06000334 RID: 820 RVA: 0x000667C6 File Offset: 0x000649C6
		private void txtLoaithuoc__OnSelectionChanged()
		{
		}

		// Token: 0x06000335 RID: 821 RVA: 0x000667C9 File Offset: 0x000649C9
		private void cboKho_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000336 RID: 822 RVA: 0x000667CC File Offset: 0x000649CC
		private void SelectStock()
		{
			if (Utility.Int32Dbnull(this.txtKho.MyID, -1) < 0)
			{
				this._item = null;
			}
			else
			{
				this._item = new Select().From(TDmucKho.Schema).Where(TDmucKho.IdKhoColumn).IsEqualTo(Utility.Int32Dbnull(this.txtKho.MyID)).ExecuteSingle<TDmucKho>();
				this.GetKieuThuocVT();
				this.BindThuocVT();
			}
		}

		// Token: 0x06000337 RID: 823 RVA: 0x00066851 File Offset: 0x00064A51
		private void BindThuocVT()
		{
			this.AutocompleteThuoc();
			this.AutocompleteLoaithuoc();
		}

		// Token: 0x06000338 RID: 824 RVA: 0x00066864 File Offset: 0x00064A64
		private void AutocompleteLoaithuoc()
		{
			DataTable dataTable = SPs.ThuocLayDanhmucLoaiThuocTheokho(new int?(Utility.Int32Dbnull(this.txtKho.MyID, -1))).GetDataSet().Tables[0];
			this.txtLoaithuoc.Init(dataTable, new List<string>
			{
				DmucLoaithuoc.Columns.IdLoaithuoc,
				DmucLoaithuoc.Columns.MaLoaithuoc,
				DmucLoaithuoc.Columns.TenLoaithuoc
			});
		}

		// Token: 0x06000339 RID: 825 RVA: 0x000668DC File Offset: 0x00064ADC
		private void AutocompleteThuoc()
		{
			try
			{
				DataTable dataTable = SPs.ThuocLayDanhmucThuocTheokho(new int?(Utility.Int32Dbnull(this.txtKho.MyID, -1))).GetDataSet().Tables[0];
				if (dataTable == null)
				{
					this.txtthuoc.dtData = null;
				}
				else
				{
					this.txtthuoc.dtData = dataTable;
					this.txtthuoc.ChangeDataSource();
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600033A RID: 826 RVA: 0x00066968 File Offset: 0x00064B68
		private void GetKieuThuocVT()
		{
			try
			{
				if (this._item != null)
				{
					this.KIEU_THUOC_VT = this._item.KhoThuocVt;
					this.lblLoaikho.Text = ((this._item.KieuKho == "CHAN") ? "Kho chẵn" : ((this._item.KieuKho == "LE") ? "Kho lẻ" : "Kho chẵn lẻ"));
					this.chkChanle.Enabled = (this._item.KieuKho == "CHANLE");
					this.modifyTieude();
				}
				else
				{
					this.lblLoaikho.Text = "Không xác định";
					this.KIEU_THUOC_VT = "ALL";
				}
			}
			catch
			{
				this.KIEU_THUOC_VT = "ALL";
			}
		}

		// Token: 0x0600033B RID: 827 RVA: 0x00066A58 File Offset: 0x00064C58
		private void CauHinh()
		{
			this.HisDuocProperties = PropertyLib._HisDuocProperties;
		}

		// Token: 0x0600033C RID: 828 RVA: 0x00066A66 File Offset: 0x00064C66
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x0600033D RID: 829 RVA: 0x00066A70 File Offset: 0x00064C70
		private void frm_baocao_nhapxuaton_Load(object sender, EventArgs e)
		{
			DataTable dataTable;
			if (this.KIEU_THUOC_VT == "THUOC")
			{
				this.baocaO_TIEUDE1.Init("thuoc_baocao_nhapxuatton_khochan");
				dataTable = ((this.KieuKho == "ALL") ? CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_TATCA() : ((this.KieuKho == "CHAN") ? CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_CHAN() : CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_LE()));
			}
			else
			{
				this.baocaO_TIEUDE1.Init("vt_baocao_nhapxuatton_khochan");
				dataTable = ((this.KieuKho == "ALL") ? CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_TATCA() : ((this.KieuKho == "CHAN") ? CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_CHAN() : CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_LE(new List<string>
				{
					"TATCA",
					"NGOAITRU",
					"NOITRU"
				})));
			}
			this.txtKho.Init(dataTable, new List<string>
			{
				TDmucKho.Columns.IdKho,
				TDmucKho.Columns.MaKho,
				TDmucKho.Columns.TenKho
			});
			DataTable dataTable2 = new Select().From(DmucLoaithuoc.Schema).Where(DmucLoaithuoc.Columns.KieuThuocvattu).IsEqualTo(this.KIEU_THUOC_VT).OrderAsc(new string[]
			{
				DmucLoaithuoc.Columns.SttHthi
			}).ExecuteDataSet().Tables[0];
			this.allowChanged = true;
			this.cboKho_SelectedIndexChanged(this.cboKho, e);
		}

		// Token: 0x0600033E RID: 830 RVA: 0x00066BFC File Offset: 0x00064DFC
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtFromDate.Enabled = (this.dtToDate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x0600033F RID: 831 RVA: 0x00066C30 File Offset: 0x00064E30
		private void cmdBaoCao_Click(object sender, EventArgs e)
		{
			try
			{
				string nhomThuoc = this.txtLoaithuoc.MyID.ToString();
				DataTable dataTable;
				if (this._item.KieuKho == "CHAN" || (this.chkChanle.Enabled && this.chkChanle.Checked))
				{
					dataTable = BAOCAO_THUOC.ThuocBaocaoBiendongthuocTrongkhotong(this.chkByDate.Checked ? this.dtFromDate.Text : Utility.sDbnull("01/01/1900"), this.chkByDate.Checked ? this.dtToDate.Text : globalVariables.SysDate.ToString(), new int?(Utility.Int32Dbnull(this.txtKho.MyID)), nhomThuoc, new int?(Utility.Int32Dbnull(this.txtthuoc.MyID, -1)), new int?(this.chkBiendong.Checked ? 1 : 0));
				}
				else
				{
					dataTable = BAOCAO_THUOC.ThuocBaocaoBiendongthuocTrongkhole(this.chkByDate.Checked ? this.dtFromDate.Text : Utility.sDbnull("01/01/1900"), this.chkByDate.Checked ? this.dtToDate.Text : globalVariables.SysDate.ToString(), new int?(Utility.Int32Dbnull(this.txtKho.MyID)), new int?(Utility.Int32Dbnull(this.txtthuoc.MyID, -1)), nhomThuoc, new int?(this.chkBiendong.Checked ? 1 : 0));
				}
				Utility.SetDataSourceForDataGridEx((this._item.KieuKho == "CHAN" || (this.chkChanle.Enabled && this.chkChanle.Checked)) ? this.grdListKhoChan : this.grdListKhole, dataTable, true, true, "1=1", "");
				if (dataTable.Rows.Count <= 0)
				{
					Utility.ShowMsg("Không tìm thấy dữ liệu", "Thông báo", MessageBoxIcon.Exclamation);
				}
				else
				{
					string fromDateToDate = Utility.FromToDateTime(this.dtFromDate.Text, this.dtToDate.Text);
					if (this._item.KieuKho == "CHAN" || (this.chkChanle.Enabled && this.chkChanle.Checked))
					{
						THU_VIEN_CHUNG.CreateXML(dataTable, "baocao_xuatnhapton_khochan.xml");
						thuoc_baocao.BaocaoNhapxuattonKhochan(dataTable, this.KIEU_THUOC_VT, this.baocaO_TIEUDE1.TIEUDE, this.dtNgayIn.Value, fromDateToDate, Utility.sDbnull(this.txtKho.Text), this.chkTheoNhomThuoc.Checked);
					}
					else
					{
						THU_VIEN_CHUNG.CreateXML(dataTable, "baocao_xuatnhapton_khole.xml");
						thuoc_baocao.BaocaoNhapxuattonKhole(dataTable, this.KIEU_THUOC_VT, this.baocaO_TIEUDE1.TIEUDE, this.dtNgayIn.Value, fromDateToDate, Utility.sDbnull(this.txtKho.Text), this.chkTheoNhomThuoc.Checked);
					}
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06000340 RID: 832 RVA: 0x00066F74 File Offset: 0x00065174
		private void frm_baocao_nhapxuaton_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
			if (e.KeyCode == Keys.F4)
			{
				this.cmdBaoCao.PerformClick();
			}
			if (e.KeyCode == Keys.F5)
			{
				this.cmdExportToExcel.PerformClick();
			}
		}

		// Token: 0x06000341 RID: 833 RVA: 0x00066FD9 File Offset: 0x000651D9
		private void cmdBaoCao_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x06000342 RID: 834 RVA: 0x00066FDC File Offset: 0x000651DC
		private void cmdExportToExcel_Click(object sender, EventArgs e)
		{
			try
			{
				if (this._item.KieuKho == "CHAN" || (this.chkChanle.Enabled && this.chkChanle.Checked))
				{
					if (this.grdListKhoChan.RowCount <= 0)
					{
						Utility.ShowMsg("Không có dữ liệu để xuất file excel", "Thông báo");
						return;
					}
					this.gridEXExporter1.GridEX = this.grdListKhoChan;
				}
				else
				{
					if (this.grdListKhole.RowCount <= 0)
					{
						Utility.ShowMsg("Không có dữ liệu để xuất file excel", "Thông báo");
						return;
					}
					this.gridEXExporter1.GridEX = this.grdListKhole;
				}
				this.saveFileDialog1.Filter = "Excel File(*.xls)|*.xls";
				this.saveFileDialog1.FileName = string.Format("{0}.xls", this.baocaO_TIEUDE1.TIEUDE);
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
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000343 RID: 835 RVA: 0x00067174 File Offset: 0x00065374
		private void frm_baocao_nhapxuaton_KeyDown_1(object sender, KeyEventArgs e)
		{
		}

		// Token: 0x06000344 RID: 836 RVA: 0x00067177 File Offset: 0x00065377
		private void cmdGetDataDrug_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x040005B0 RID: 1456
		private HisDuocProperties HisDuocProperties;

		// Token: 0x040005B1 RID: 1457
		private string KIEU_THUOC_VT = "THUOC";

		// Token: 0x040005B2 RID: 1458
		private TDmucKho _item = null;

		// Token: 0x040005B3 RID: 1459
		private bool allowChanged = false;

		// Token: 0x040005B4 RID: 1460
		private string KieuKho = "";

		// Token: 0x040005B5 RID: 1461
		private DataTable m_dtDrugData = new DataTable();
	}
}
