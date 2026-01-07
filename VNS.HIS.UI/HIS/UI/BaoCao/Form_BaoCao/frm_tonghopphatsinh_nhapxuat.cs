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
	// Token: 0x02000038 RID: 56
	public partial class frm_tonghopphatsinh_nhapxuat : Form
	{
		// Token: 0x060003AF RID: 943 RVA: 0x00077B20 File Offset: 0x00075D20
		public frm_tonghopphatsinh_nhapxuat(string args)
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
			base.Load += this.frm_tonghopphatsinh_nhapxuat_Load;
			this.cmdBaoCao.Click += this.cmdBaoCao_Click;
			this.cboKieutonghop.SelectedIndexChanged += this.cboKieutonghop_SelectedIndexChanged;
			base.KeyDown += this.frm_tonghopphatsinh_nhapxuat_KeyDown;
			this.txtKho._OnEnterMe += this.txtKho__OnEnterMe;
			this.cboKieubangke.SelectedIndexChanged += this.cboKieubangke_SelectedIndexChanged;
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x00077C7E File Offset: 0x00075E7E
		private void cboKieubangke_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.modifyTieude();
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x00077C88 File Offset: 0x00075E88
		private void cboKieutonghop_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.modifyTieude();
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x00077C94 File Offset: 0x00075E94
		private void txtKho__OnEnterMe()
		{
			if (this.allowChanged)
			{
				this.SelectStock();
				this.modifyTieude();
			}
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x00077CBC File Offset: 0x00075EBC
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

		// Token: 0x060003B4 RID: 948 RVA: 0x00077D41 File Offset: 0x00075F41
		private void BindThuocVT()
		{
			this.AutocompleteThuoc();
			this.AutocompleteLoaithuoc();
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x00077D54 File Offset: 0x00075F54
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

		// Token: 0x060003B6 RID: 950 RVA: 0x00077DCC File Offset: 0x00075FCC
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

		// Token: 0x060003B7 RID: 951 RVA: 0x00077E58 File Offset: 0x00076058
		private void modifyTieude()
		{
			if (this.cboKieutonghop.SelectedIndex == 0)
			{
				if (this.cboKieubangke.SelectedIndex == 0)
				{
					this.baocaO_TIEUDE1.Init("thuoc_baocaophatsinhnhap_chitiet");
				}
				else
				{
					this.baocaO_TIEUDE1.Init("thuoc_baocaophatsinhnhap_tonghop");
				}
			}
			else if (this.cboKieubangke.SelectedIndex == 0)
			{
				this.baocaO_TIEUDE1.Init("thuoc_baocaophatsinhxuat_chitiet");
			}
			else
			{
				this.baocaO_TIEUDE1.Init("thuoc_baocaophatsinhxuat_tonghop");
			}
			if (this.cboKieubangke.SelectedIndex == 0)
			{
				this.grdChitiet.BringToFront();
			}
			else
			{
				this.grdTonghop.BringToFront();
			}
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x00077F24 File Offset: 0x00076124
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

		// Token: 0x060003B9 RID: 953 RVA: 0x00077FF0 File Offset: 0x000761F0
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060003BA RID: 954 RVA: 0x00077FFC File Offset: 0x000761FC
		private void frm_tonghopphatsinh_nhapxuat_Load(object sender, EventArgs e)
		{
			this.modifyTieude();
			this.txtKho.Init((this.KieuKho == "ALL") ? CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_TATCA() : ((this.KieuKho == "CHAN") ? CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_CHAN() : CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_LE()), new List<string>
			{
				TDmucKho.Columns.IdKho,
				TDmucKho.Columns.MaKho,
				TDmucKho.Columns.TenKho
			});
			this.txtKhoXuat.Init((this.KieuKho == "ALL") ? CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_TATCA() : ((this.KieuKho == "CHAN") ? CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_CHAN() : CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_LE()), new List<string>
			{
				TDmucKho.Columns.IdKho,
				TDmucKho.Columns.MaKho,
				TDmucKho.Columns.TenKho
			});
			DataTable dataTable = new Select().From(DmucLoaithuoc.Schema).OrderAsc(new string[]
			{
				DmucLoaithuoc.Columns.SttHthi
			}).ExecuteDataSet().Tables[0];
			this.allowChanged = true;
			this.cboThang.SelectedIndex = globalVariables.SysDate.Month - 1;
			this.cboKieubangke.SelectedIndex = 0;
			this.cboKieutonghop.SelectedIndex = 0;
		}

		// Token: 0x060003BB RID: 955 RVA: 0x00078160 File Offset: 0x00076360
		private void cmdBaoCao_Click(object sender, EventArgs e)
		{
			try
			{
				if (Utility.Int32Dbnull(this.txtKho.MyID, -1) < 0)
				{
					Utility.ShowMsg("Bạn phải chọn Kho thuốc");
					this.txtKho.Focus();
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
								goto IL_27A;
							}
							if (text2 == "4" || text2 == "6" || text2 == "9" || text2 == "11")
							{
								fromDate = new DateTime(this.dtpNam.Value.Year, Utility.Int32Dbnull(text, 2), 1).ToString("dd/MM/yyyy");
								toDate = new DateTime(this.dtpNam.Value.Year, Utility.Int32Dbnull(text, 2), 30).ToString("dd/MM/yyyy");
								goto IL_27A;
							}
						}
						fromDate = new DateTime(this.dtpNam.Value.Year, Utility.Int32Dbnull(text, 2), 1).ToString("dd/MM/yyyy");
						toDate = new DateTime(this.dtpNam.Value.Year, Utility.Int32Dbnull(text, 2), 31).ToString("dd/MM/yyyy");
						IL_27A:;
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
								goto IL_4EF;
							}
							if (text2 == "2")
							{
								fromDate = new DateTime(this.dtpNam.Value.Year, 4, 1).ToString("dd/MM/yyyy");
								toDate = new DateTime(this.dtpNam.Value.Year, 6, 30).ToString("dd/MM/yyyy");
								goto IL_4EF;
							}
							if (text2 == "3")
							{
								fromDate = new DateTime(this.dtpNam.Value.Year, 7, 1).ToString("dd/MM/yyyy");
								toDate = new DateTime(this.dtpNam.Value.Year, 9, 30).ToString("dd/MM/yyyy");
								goto IL_4EF;
							}
							if (text2 == "4")
							{
								fromDate = new DateTime(this.dtpNam.Value.Year, 10, 1).ToString("dd/MM/yyyy");
								toDate = new DateTime(this.dtpNam.Value.Year, 12, 31).ToString("dd/MM/yyyy");
								goto IL_4EF;
							}
						}
						fromDate = new DateTime(this.dtpNam.Value.Year, 1, 1).ToString("dd/MM/yyyy");
						toDate = new DateTime(this.dtpNam.Value.Year, 12, 31).ToString("dd/MM/yyyy");
						IL_4EF:;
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
					byte kieubiendong = (byte)this.cboKieutonghop.SelectedIndex;
					string xmlfile;
					DataTable dataTable;
					if (this.cboKieubangke.SelectedIndex == 0)
					{
						xmlfile = "ThuocBaocaophatsinhChitiet.xml";
						dataTable = BAOCAO_THUOC.ThuocBaocaophatsinhChitiet(fromDate, toDate, new int?(Utility.Int32Dbnull(this.txtKho.MyID)), new int?(Utility.Int32Dbnull(this.txtthuoc.MyID, -1)), kieubiendong, nhomThuoc, new int?(1), new int?(Utility.Int32Dbnull(this.txtKhoXuat.MyID, -1)));
					}
					else
					{
						xmlfile = "ThuocBaocaophatsinhTonghop.xml";
						dataTable = BAOCAO_THUOC.ThuocBaocaophatsinhTonghop(fromDate, toDate, new int?(Utility.Int32Dbnull(this.txtKho.MyID)), new int?(Utility.Int32Dbnull(this.txtthuoc.MyID, -1)), kieubiendong, nhomThuoc, new int?(1), new int?(Utility.Int32Dbnull(this.txtKhoXuat.MyID, -1)));
					}
					THU_VIEN_CHUNG.CreateXML(dataTable, xmlfile);
					Utility.SetDataSourceForDataGridEx((this.cboKieutonghop.SelectedIndex == 0) ? this.grdTonghop : this.grdChitiet, dataTable, true, true, "1=1", "");
					if (dataTable == null || dataTable.Rows.Count <= 0)
					{
						Utility.ShowMsg("Không tìm thấy dữ liệu báo cáo", "Thông báo");
					}
					else
					{
						string fromDateToDate = Utility.FromToDateTime(this.dtFromDate.Text, this.dtToDate.Text);
						thuoc_baocao.ThuocBaocaophatsinh(dataTable, this.baocaO_TIEUDE1.MA_BAOCAO, this.baocaO_TIEUDE1.TIEUDE, this.dtNgayIn.Value, fromDateToDate, Utility.sDbnull(this.txtKho.Text));
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x060003BC RID: 956 RVA: 0x000788F0 File Offset: 0x00076AF0
		private void frm_tonghopphatsinh_nhapxuat_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x060003BD RID: 957 RVA: 0x00078955 File Offset: 0x00076B55
		private void cmdBaoCao_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x060003BE RID: 958 RVA: 0x00078958 File Offset: 0x00076B58
		private void cmdExportToExcel_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.grdChitiet.RowCount <= 0)
				{
					Utility.ShowMsg("Không có dữ liệu chi tiết để xuất file excel", "Thông báo");
				}
				else
				{
					this.gridEXExporter1.GridEX = this.grdChitiet;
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

		// Token: 0x060003BF RID: 959 RVA: 0x00078A68 File Offset: 0x00076C68
		private void frm_tonghopphatsinh_nhapxuat_KeyDown_1(object sender, KeyEventArgs e)
		{
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x00078A6B File Offset: 0x00076C6B
		private void cmdGetDataDrug_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x00078A70 File Offset: 0x00076C70
		private void txtKho_TextChanged(object sender, EventArgs e)
		{
			if (this.allowChanged)
			{
				this.SelectStock();
				this.modifyTieude();
			}
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x00078A98 File Offset: 0x00076C98
		private void cboKieutonghop_SelectedIndexChanged_1(object sender, EventArgs e)
		{
			if (this.cboKieutonghop.SelectedIndex == 0)
			{
				this.lblKhoXuat.Visible = false;
				this.lblKhonhap.Text = "Chọn kho nhập:";
				this.txtKhoXuat.MyID = -1;
				this.txtKhoXuat._Text = "";
				this.txtKhoXuat.Visible = false;
			}
			else
			{
				this.lblKhoXuat.Visible = true;
				this.lblKhonhap.Text = "Chọn kho xuất:";
				this.lblKhoXuat.Text = "Chọn kho nhập:";
				this.txtKhoXuat.MyID = -1;
				this.txtKhoXuat._Text = "";
				this.txtKhoXuat.Visible = true;
			}
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x00078B70 File Offset: 0x00076D70
		private void cboQuy_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.optQuy.Checked)
			{
				DateTime value = default(DateTime);
				DateTime value2 = default(DateTime);
				string text = Utility.sDbnull(this.cboQuy.SelectedValue);
				if (text != null)
				{
					if (text == "1")
					{
						value = new DateTime(this.dtpNam.Value.Year, 1, 1);
						this.dtFromDate.Value = value;
						value2 = new DateTime(this.dtpNam.Value.Year, 3, 31);
						this.dtToDate.Value = value2;
						goto IL_24A;
					}
					if (text == "2")
					{
						value = new DateTime(this.dtpNam.Value.Year, 4, 1);
						this.dtFromDate.Value = value;
						value2 = new DateTime(this.dtpNam.Value.Year, 6, 30);
						this.dtToDate.Value = value2;
						goto IL_24A;
					}
					if (text == "3")
					{
						value = new DateTime(this.dtpNam.Value.Year, 7, 1);
						this.dtFromDate.Value = value;
						value2 = new DateTime(this.dtpNam.Value.Year, 9, 30);
						this.dtToDate.Value = value2;
						goto IL_24A;
					}
					if (text == "4")
					{
						value = new DateTime(this.dtpNam.Value.Year, 10, 1);
						this.dtFromDate.Value = value;
						value2 = new DateTime(this.dtpNam.Value.Year, 12, 31);
						this.dtToDate.Value = value2;
						goto IL_24A;
					}
				}
				value = new DateTime(this.dtpNam.Value.Year, 1, 1);
				this.dtFromDate.Value = value;
				value2 = new DateTime(this.dtpNam.Value.Year, 12, 31);
				this.dtToDate.Value = value2;
				IL_24A:;
			}
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x00078DC8 File Offset: 0x00076FC8
		private void cboThang_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.optThang.Checked)
			{
				object selectedValue = this.cboThang.SelectedValue;
				DateTime value = new DateTime(this.dtpNam.Value.Year, Utility.Int32Dbnull(selectedValue), 1);
				this.dtFromDate.Value = value;
				DateTime value2 = value.AddMonths(1).AddDays(-1.0);
				this.dtToDate.Value = value2;
			}
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x00078E4E File Offset: 0x0007704E
		private void dtpNam_ValueChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x00078E54 File Offset: 0x00077054
		private void optNam_CheckedChanged(object sender, EventArgs e)
		{
			if (this.optNam.Checked)
			{
				DateTime value = this.dtpNam.Value;
				DateTime value2 = new DateTime(this.dtpNam.Value.Year, 1, 1);
				this.dtFromDate.Value = value2;
				DateTime value3 = new DateTime(this.dtpNam.Value.Year, 12, 31);
				this.dtToDate.Value = value3;
			}
		}

		// Token: 0x04000694 RID: 1684
		private readonly string KieuKho = "ALL";

		// Token: 0x04000695 RID: 1685
		private string KIEU_THUOC_VT = "THUOC";

		// Token: 0x04000696 RID: 1686
		private TDmucKho _item;

		// Token: 0x04000697 RID: 1687
		private bool allowChanged;

		// Token: 0x04000698 RID: 1688
		private DataTable m_dtDrugData = new DataTable();
	}
}
