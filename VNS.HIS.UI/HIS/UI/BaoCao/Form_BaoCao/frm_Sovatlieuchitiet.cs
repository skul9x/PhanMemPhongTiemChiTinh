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

namespace VNS.HIS.UI.BaoCao.Form_BaoCao
{
	// Token: 0x02000036 RID: 54
	public partial class frm_Sovatlieuchitiet : Form
	{
		// Token: 0x0600036D RID: 877 RVA: 0x0006E69C File Offset: 0x0006C89C
		public frm_Sovatlieuchitiet(string args)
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
			this.dtNgayIn.Value = (this.dtFromDate.Value = (this.dtToDate.Value = (this.dtpNam.Value = globalVariables.SysDate)));
			this.cmdExit.Click += this.cmdExit_Click;
			base.Load += this.frm_Sovatlieuchitiet_Load;
			this.cmdBaoCao.Click += this.cmdBaoCao_Click;
			base.KeyDown += this.frm_Sovatlieuchitiet_KeyDown;
			this.cboKho.SelectedIndexChanged += this.cboKho_SelectedIndexChanged;
		}

		// Token: 0x0600036E RID: 878 RVA: 0x0006E7CA File Offset: 0x0006C9CA
		private void chkSimple_CheckedChanged(object sender, EventArgs e)
		{
			this.modifyTieude();
		}

		// Token: 0x0600036F RID: 879 RVA: 0x0006E7D4 File Offset: 0x0006C9D4
		private void chkChanle_CheckedChanged(object sender, EventArgs e)
		{
			this.modifyTieude();
		}

		// Token: 0x06000370 RID: 880 RVA: 0x0006E7E0 File Offset: 0x0006C9E0
		private void chkThekhochitiet_CheckedChanged(object sender, EventArgs e)
		{
			if (this.allowChanged)
			{
				if (this._item == null)
				{
					this._item = new Select().From(TDmucKho.Schema).Where(TDmucKho.IdKhoColumn).IsEqualTo(Utility.Int32Dbnull(this.cboKho.SelectedValue)).ExecuteSingle<TDmucKho>();
				}
				this.GetKieuThuocVT();
			}
		}

		// Token: 0x06000371 RID: 881 RVA: 0x0006E84F File Offset: 0x0006CA4F
		private void txtLoaithuoc__OnEnterMe()
		{
		}

		// Token: 0x06000372 RID: 882 RVA: 0x0006E852 File Offset: 0x0006CA52
		private void txtLoaithuoc__OnSelectionChanged()
		{
		}

		// Token: 0x06000373 RID: 883 RVA: 0x0006E858 File Offset: 0x0006CA58
		private void cboKho_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.allowChanged)
			{
				this.SelectStock();
				this.modifyTieude();
			}
		}

		// Token: 0x06000374 RID: 884 RVA: 0x0006E880 File Offset: 0x0006CA80
		private void SelectStock()
		{
			if (Utility.Int32Dbnull(this.cboKho.SelectedValue, -1) < 0)
			{
				this._item = null;
			}
			else
			{
				this._item = new Select().From(TDmucKho.Schema).Where(TDmucKho.IdKhoColumn).IsEqualTo(Utility.Int32Dbnull(this.cboKho.SelectedValue)).ExecuteSingle<TDmucKho>();
				this.GetKieuThuocVT();
				this.BindThuocVT();
			}
		}

		// Token: 0x06000375 RID: 885 RVA: 0x0006E905 File Offset: 0x0006CB05
		private void BindThuocVT()
		{
			this.AutocompleteThuoc();
			this.AutocompleteLoaithuoc();
		}

		// Token: 0x06000376 RID: 886 RVA: 0x0006E918 File Offset: 0x0006CB18
		private void AutocompleteLoaithuoc()
		{
			DataTable dataTable = SPs.ThuocLayDanhmucLoaiThuocTheokho(new int?(Utility.Int32Dbnull(this.cboKho.SelectedValue, -1))).GetDataSet().Tables[0];
			this.txtLoaithuoc.Init(dataTable, new List<string>
			{
				DmucLoaithuoc.Columns.IdLoaithuoc,
				DmucLoaithuoc.Columns.MaLoaithuoc,
				DmucLoaithuoc.Columns.TenLoaithuoc
			});
		}

		// Token: 0x06000377 RID: 887 RVA: 0x0006E990 File Offset: 0x0006CB90
		private void AutocompleteThuoc()
		{
			try
			{
				DataTable dataTable = SPs.ThuocLayDanhmucThuocTheokho(new int?(Utility.Int32Dbnull(this.cboKho.SelectedValue, -1))).GetDataSet().Tables[0];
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

		// Token: 0x06000378 RID: 888 RVA: 0x0006EA1C File Offset: 0x0006CC1C
		private void modifyTieude()
		{
			this.baocaO_TIEUDE1.Init("thuoc_sovatlieu_chitiet");
		}

		// Token: 0x06000379 RID: 889 RVA: 0x0006EA30 File Offset: 0x0006CC30
		private void GetKieuThuocVT()
		{
			try
			{
				if (this._item != null)
				{
					this.KIEU_THUOC_VT = this._item.KhoThuocVt;
					this.lblLoaikho.Text = ((this._item.KieuKho == "CHAN") ? "Kho chẵn" : ((this._item.KieuKho == "LE") ? "Kho lẻ" : "Kho chẵn lẻ"));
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

		// Token: 0x0600037A RID: 890 RVA: 0x0006EAFC File Offset: 0x0006CCFC
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x0600037B RID: 891 RVA: 0x0006EB08 File Offset: 0x0006CD08
		private void frm_Sovatlieuchitiet_Load(object sender, EventArgs e)
		{
			if (this.KIEU_THUOC_VT == "THUOC")
			{
				this.baocaO_TIEUDE1.Init("thuoc_sovatlieu_chitiet");
			}
			else
			{
				this.baocaO_TIEUDE1.Init("thuoc_sovatlieu_chitiet");
			}
			DataBinding.BindData(this.cboKho, (this.KieuKho == "ALL") ? CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_TATCA() : ((this.KieuKho == "CHAN") ? CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_CHAN() : CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_LE()), TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho);
			DataTable dataTable = new Select().From(DmucLoaithuoc.Schema).OrderAsc(new string[]
			{
				DmucLoaithuoc.Columns.SttHthi
			}).ExecuteDataSet().Tables[0];
			this.allowChanged = true;
			this.cboKho_SelectedIndexChanged(this.cboKho, e);
			this.cboThang.SelectedIndex = globalVariables.SysDate.Month - 1;
		}

		// Token: 0x0600037C RID: 892 RVA: 0x0006EC04 File Offset: 0x0006CE04
		private void cmdBaoCao_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.cboKho.SelectedIndex < 0)
				{
					Utility.ShowMsg("Bạn phải chọn Kho thuốc");
					this.cboKho.Focus();
				}
				else
				{
					string nhomThuoc = this.txtLoaithuoc.MyID.ToString();
					string fromDate;
					string toDate;
					if (this.optThang.Checked)
					{
						if (this.cboThang.SelectedIndex < 0)
						{
							Utility.ShowMsg("Bạn phải chọn Tháng báo cáo");
							this.cboThang.Focus();
							return;
						}
						string text = this.cboThang.SelectedValue.ToString();
						string text2 = text;
						if (text2 != null)
						{
							if (text2 == "2")
							{
								fromDate = new DateTime(this.dtpNam.Value.Year, Utility.Int32Dbnull(text, 2), 1).ToString("dd/MM/yyyy");
								toDate = new DateTime(this.dtpNam.Value.Year, Utility.Int32Dbnull(text, 2), 29).ToString("dd/MM/yyyy");
								goto IL_26F;
							}
							if (text2 == "4" || text2 == "6" || text2 == "9" || text2 == "11")
							{
								fromDate = new DateTime(this.dtpNam.Value.Year, Utility.Int32Dbnull(text, 2), 1).ToString("dd/MM/yyyy");
								toDate = new DateTime(this.dtpNam.Value.Year, Utility.Int32Dbnull(text, 2), 30).ToString("dd/MM/yyyy");
								goto IL_26F;
							}
						}
						fromDate = new DateTime(this.dtpNam.Value.Year, Utility.Int32Dbnull(text, 2), 1).ToString("dd/MM/yyyy");
						toDate = new DateTime(this.dtpNam.Value.Year, Utility.Int32Dbnull(text, 2), 31).ToString("dd/MM/yyyy");
						IL_26F:;
					}
					else if (this.optQuy.Checked)
					{
						if (this.cboQuy.SelectedIndex < 0)
						{
							Utility.ShowMsg("Bạn phải chọn Quý báo cáo");
							this.cboQuy.Focus();
							return;
						}
						string text = this.cboQuy.SelectedValue.ToString();
						string text2 = text;
						if (text2 != null)
						{
							if (text2 == "1")
							{
								fromDate = new DateTime(this.dtpNam.Value.Year, 1, 1).ToString("dd/MM/yyyy");
								toDate = new DateTime(this.dtpNam.Value.Year, 3, 31).ToString("dd/MM/yyyy");
								goto IL_4E4;
							}
							if (text2 == "2")
							{
								fromDate = new DateTime(this.dtpNam.Value.Year, 4, 1).ToString("dd/MM/yyyy");
								toDate = new DateTime(this.dtpNam.Value.Year, 6, 30).ToString("dd/MM/yyyy");
								goto IL_4E4;
							}
							if (text2 == "3")
							{
								fromDate = new DateTime(this.dtpNam.Value.Year, 7, 1).ToString("dd/MM/yyyy");
								toDate = new DateTime(this.dtpNam.Value.Year, 9, 30).ToString("dd/MM/yyyy");
								goto IL_4E4;
							}
							if (text2 == "4")
							{
								fromDate = new DateTime(this.dtpNam.Value.Year, 10, 1).ToString("dd/MM/yyyy");
								toDate = new DateTime(this.dtpNam.Value.Year, 12, 31).ToString("dd/MM/yyyy");
								goto IL_4E4;
							}
						}
						fromDate = new DateTime(this.dtpNam.Value.Year, 1, 1).ToString("dd/MM/yyyy");
						toDate = new DateTime(this.dtpNam.Value.Year, 12, 31).ToString("dd/MM/yyyy");
						IL_4E4:;
					}
					else if (this.optNam.Checked)
					{
						fromDate = new DateTime(this.dtpNam.Value.Year, 1, 1).ToString("dd/MM/yyyy");
						toDate = new DateTime(this.dtpNam.Value.Year, 12, 31).ToString("dd/MM/yyyy");
					}
					else
					{
						fromDate = this.dtFromDate.Value.ToString("dd/MM/yyyy");
						toDate = this.dtToDate.Value.ToString("dd/MM/yyyy");
					}
					DataTable dataTable = BAOCAO_THUOC.ThuocSovatlieuchitiet(fromDate, toDate, new int?(Utility.Int32Dbnull(this.cboKho.SelectedValue)), new int?(Utility.Int32Dbnull(this.txtthuoc.MyID, -1)), nhomThuoc, new int?(this.chkBiendong.Checked ? 1 : 0));
					THU_VIEN_CHUNG.CreateXML(dataTable, "thuoc_sovatlieu_chitiet.xml");
					Utility.SetDataSourceForDataGridEx(this.grdListChitiet, dataTable, true, true, "1=1", "");
					if (dataTable == null || dataTable.Rows.Count <= 0)
					{
						Utility.ShowMsg("Không tìm thấy dữ liệu báo cáo", "Thông báo", MessageBoxIcon.Exclamation);
					}
					else
					{
						string fromDateToDate = Utility.FromToDateTime(this.dtFromDate.Text, this.dtToDate.Text);
						thuoc_baocao.ThuocSovatlieuchitiet(dataTable, this.KIEU_THUOC_VT, this.baocaO_TIEUDE1.TIEUDE, this.dtNgayIn.Value, fromDateToDate, Utility.sDbnull(this.cboKho.Text));
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x0600037D RID: 893 RVA: 0x0006F2CC File Offset: 0x0006D4CC
		private void frm_Sovatlieuchitiet_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x0600037E RID: 894 RVA: 0x0006F331 File Offset: 0x0006D531
		private void cmdBaoCao_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x0600037F RID: 895 RVA: 0x0006F334 File Offset: 0x0006D534
		private void cmdExportToExcel_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.grdListChitiet.RowCount <= 0)
				{
					Utility.ShowMsg("Không có dữ liệu chi tiết để xuất file excel", "Thông báo");
				}
				else
				{
					this.gridEXExporter1.GridEX = this.grdListChitiet;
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
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000380 RID: 896 RVA: 0x0006F444 File Offset: 0x0006D644
		private void frm_Sovatlieuchitiet_KeyDown_1(object sender, KeyEventArgs e)
		{
		}

		// Token: 0x06000381 RID: 897 RVA: 0x0006F447 File Offset: 0x0006D647
		private void cmdGetDataDrug_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x04000632 RID: 1586
		private readonly string KieuKho = "ALL";

		// Token: 0x04000633 RID: 1587
		private string KIEU_THUOC_VT = "THUOC";

		// Token: 0x04000634 RID: 1588
		private TDmucKho _item;

		// Token: 0x04000635 RID: 1589
		private bool allowChanged;

		// Token: 0x04000636 RID: 1590
		private DataTable m_dtDrugData = new DataTable();
	}
}
