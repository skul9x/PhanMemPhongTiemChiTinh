using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.Schedule;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.UI.NOITRU
{
	// Token: 0x020000DD RID: 221
	public partial class frm_Saochep_phieudieutri : Form
	{
		// Token: 0x1400000D RID: 13
		// (add) Token: 0x06001480 RID: 5248 RVA: 0x0028F53C File Offset: 0x0028D73C
		// (remove) Token: 0x06001481 RID: 5249 RVA: 0x0028F578 File Offset: 0x0028D778
		public event frm_Saochep_phieudieutri.OnCopyComplete _OnCopyComplete;

		// Token: 0x06001482 RID: 5250 RVA: 0x0028F5B4 File Offset: 0x0028D7B4
		public frm_Saochep_phieudieutri()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.dtNgaylapphieu.Value = globalVariables.SysDate;
			this.dtSaoChepNgay.CurrentDate = globalVariables.SysDate;
			this.InitEvents();
			this.InitTableStructure();
			this.CauHinh();
		}

		// Token: 0x06001483 RID: 5251 RVA: 0x0028F63C File Offset: 0x0028D83C
		private void InitEvents()
		{
			this.cmdPhieuDieuTri.Click += this.cmdPhieuDieuTri_Click;
			this.dtSaoChepNgay.DatesChanged += this.dtSaoChepNgay_DatesChanged;
			this.dtSaoChepNgay.Click += this.dtSaoChepNgay_Click;
			this.chkViewAll.CheckedChanged += this.chkViewAll_CheckedChanged;
			this.dtNgaylapphieu.ValueChanged += this.dtNgayLapYLenh_ValueChanged;
			this.chkThuoc.CheckedChanged += this.chkThuoc_CheckedChanged;
			this.chkVatTu.CheckedChanged += this.chkVatTu_CheckedChanged;
			this.chkCLS.CheckedChanged += this.chkCLS_CheckedChanged;
			this.chkchedotheodoi.CheckedChanged += this.chkchedotheodoi_CheckedChanged;
			base.FormClosing += this.frm_Saochep_phieudieutri_FormClosing;
			base.Load += this.frm_Saochep_phieudieutri_Load;
			this.cmdSaoChepPhieu.Click += this.cmdSaoChepPhieu_Click;
			this.cmdExit.Click += this.cmdExit_Click;
			this.cmdAddNgay.Click += this.cmdAddNgay_Click;
			this.grdPhieudieutrigoc.SelectionChanged += this.grdPhieudieutrigoc_SelectionChanged;
			this.chkYlenh.CheckedChanged += this.chkYlenh_CheckedChanged;
			this.cboKhoanoitru.SelectedIndexChanged += this.cboKhoanoitru_SelectedIndexChanged;
		}

		// Token: 0x06001484 RID: 5252 RVA: 0x0028F7D8 File Offset: 0x0028D9D8
		private void cboKhoanoitru_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.mv_blnHasLoaded)
			{
				this.LaydanhsachPhieudieutri();
			}
		}

		// Token: 0x06001485 RID: 5253 RVA: 0x0028F7FC File Offset: 0x0028D9FC
		private void chkchedotheodoi_CheckedChanged(object sender, EventArgs e)
		{
			if (this.mv_blnHasLoaded)
			{
				PropertyLib._NoitruProperties.SaochepDinhDuong = this.chkchedotheodoi.Checked;
				PropertyLib.SaveProperty(PropertyLib._NoitruProperties);
			}
		}

		// Token: 0x06001486 RID: 5254 RVA: 0x0028F838 File Offset: 0x0028DA38
		private void chkYlenh_CheckedChanged(object sender, EventArgs e)
		{
			if (this.mv_blnHasLoaded)
			{
				PropertyLib._NoitruProperties.SaochepYLenh = this.chkYlenh.Checked;
				PropertyLib.SaveProperty(PropertyLib._NoitruProperties);
			}
		}

		// Token: 0x06001487 RID: 5255 RVA: 0x0028F874 File Offset: 0x0028DA74
		private void CauHinh()
		{
			if (PropertyLib._NoitruProperties == null)
			{
				PropertyLib._NoitruProperties = PropertyLib.GetNoitruProperties();
			}
			this.chkViewAll.Checked = PropertyLib._NoitruProperties.Hienthitatcaphieudieutrikhisaochep;
			this.dtNgaylapphieu.Enabled = !this.chkViewAll.Checked;
			this.chkCLS.Checked = PropertyLib._NoitruProperties.SaochepCLS;
			this.chkThuoc.Checked = PropertyLib._NoitruProperties.SaochepThuoc;
			this.chkVatTu.Checked = PropertyLib._NoitruProperties.SaochepVTTH;
			this.chkYlenh.Checked = PropertyLib._NoitruProperties.SaochepYLenh;
			this.chkchedotheodoi.Checked = PropertyLib._NoitruProperties.SaochepDinhDuong;
		}

		// Token: 0x06001488 RID: 5256 RVA: 0x0028F93C File Offset: 0x0028DB3C
		private void frm_Saochep_phieudieutri_Load(object sender, EventArgs e)
		{
			DataBinding.BindDataCombox(this.cboKhoanoitru, THU_VIEN_CHUNG.LaydanhsachKhoanoitruTheoBacsi(globalVariables.UserName, Utility.Bool2byte(globalVariables.IsAdmin), 1), DmucKhoaphong.Columns.IdKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "---Chọn khoa nội trú---", false);
			this.cboKhoanoitru.SelectedIndex = Utility.GetSelectedIndex(this.cboKhoanoitru, globalVariables.idKhoatheoMay.ToString());
			DataBinding.BindDataCombox(this.cboKhoaHientai, THU_VIEN_CHUNG.LaydanhsachKhoanoitruTheoBacsi(globalVariables.UserName, Utility.Bool2byte(globalVariables.IsAdmin), 1), DmucKhoaphong.Columns.IdKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "---Chọn khoa nội trú---", false);
			this.cboKhoaHientai.SelectedIndex = Utility.GetSelectedIndex(this.cboKhoaHientai, Utility.sDbnull(this.objLuotkham.IdKhoanoitru, "0"));
			this.cboKhoaHientai.Enabled = (globalVariables.IsAdmin || Utility.Int32Dbnull(this.cboKhoaHientai.SelectedValue, -1) <= 0);
			this.mv_blnHasLoaded = true;
			this.LaydanhsachPhieudieutri();
			this.Modifycommands();
		}

		// Token: 0x06001489 RID: 5257 RVA: 0x0028FA46 File Offset: 0x0028DC46
		private void cmdTimKiem_Click(object sender, EventArgs e)
		{
			this.LaydanhsachPhieudieutri();
		}

		// Token: 0x0600148A RID: 5258 RVA: 0x0028FA50 File Offset: 0x0028DC50
		private void LaythongtinDichvutheoPhieudieutri(NoitruPhieudieutri objPhieudieutri)
		{
			if (this.grdPhieudieutrigoc.CurrentRow != null)
			{
				this.m_dtDataPhieuDT = new noitru_phieudieutri().NoitruLaydulieuClsThuocVtthSaochep(Utility.Int32Dbnull(objPhieudieutri.IdPhieudieutri, -1), Utility.Int32Dbnull(objPhieudieutri.IdBenhnhan, -1), Utility.sDbnull(objPhieudieutri.MaLuotkham, ""));
				Utility.SetDataSourceForDataGridEx(this.grdDichvuSaochep, this.m_dtDataPhieuDT, true, false, "", "");
				this.grdDichvuSaochep.CheckAllRecords();
			}
			else
			{
				this.m_dtDataPhieuDT.Clear();
				this.m_dtDataPhieuDT.AcceptChanges();
			}
		}

		// Token: 0x0600148B RID: 5259 RVA: 0x0028FB04 File Offset: 0x0028DD04
		private void LaydanhsachPhieudieutri()
		{
			try
			{
				string idkhoanoitru = Utility.sDbnull(this.cboKhoanoitru.SelectedValue, globalVariables.idKhoatheoMay.ToString());
				bool obj = Utility.Coquyen("quyen_xemphieudieutricuabacsinoitrukhac");
				this.m_dtPhieudieutri = new KCB_THAMKHAM().NoitruTimkiemphieudieutriTheoluotkham(Utility.Bool2byte(obj), PropertyLib._NoitruProperties.Hienthitatcaphieudieutrikhisaochep ? "01/01/1900" : this.dtNgaylapphieu.Value.ToString("dd/MM/yyyy"), this.objLuotkham.MaLuotkham, (int)this.objLuotkham.IdBenhnhan, idkhoanoitru, 0);
				string rowFilterExpression = "1=1";
				Utility.SetDataSourceForDataGridEx_Basic(this.grdPhieudieutrigoc, this.m_dtPhieudieutri, false, true, rowFilterExpression, NoitruPhieudieutri.Columns.NgayDieutri + " desc");
				this.mv_blnHasLoaded = true;
				this.grdPhieudieutrigoc.MoveFirst();
				this.grdPhieudieutrigoc_SelectionChanged(this.grdPhieudieutrigoc, new EventArgs());
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
			finally
			{
				this.mv_blnHasLoaded = true;
			}
		}

		// Token: 0x0600148C RID: 5260 RVA: 0x0028FC24 File Offset: 0x0028DE24
		private void grdPhieudieutrigoc_SelectionChanged(object sender, EventArgs e)
		{
			if (this.mv_blnHasLoaded)
			{
				if (Utility.isValidGrid(this.grdPhieudieutrigoc))
				{
					int num = Utility.Int32Dbnull(this.grdPhieudieutrigoc.GetValue(NoitruPhieudieutri.Columns.IdPhieudieutri), -1);
					num = Utility.Int32Dbnull(num, -1);
					NoitruPhieudieutri objPhieudieutri = ReadOnlyRecord<NoitruPhieudieutri>.FetchByID(num);
					this.LaythongtinDichvutheoPhieudieutri(objPhieudieutri);
				}
			}
		}

		// Token: 0x0600148D RID: 5261 RVA: 0x0028FC8F File Offset: 0x0028DE8F
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x0600148E RID: 5262 RVA: 0x0028FC9C File Offset: 0x0028DE9C
		private void chkViewAll_CheckedChanged(object sender, EventArgs e)
		{
			if (this.mv_blnHasLoaded)
			{
				this.dtNgaylapphieu.Enabled = !this.chkViewAll.Checked;
				PropertyLib._NoitruProperties.Hienthitatcaphieudieutrikhisaochep = this.chkViewAll.Checked;
				PropertyLib.SaveProperty(PropertyLib._NoitruProperties);
				this.LaydanhsachPhieudieutri();
			}
		}

		// Token: 0x0600148F RID: 5263 RVA: 0x0028FCF8 File Offset: 0x0028DEF8
		private void dtNgayLapYLenh_ValueChanged(object sender, EventArgs e)
		{
			if (this.mv_blnHasLoaded)
			{
				this.LaydanhsachPhieudieutri();
			}
		}

		// Token: 0x06001490 RID: 5264 RVA: 0x0028FD19 File Offset: 0x0028DF19
		private void frm_Saochep_phieudieutri_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		// Token: 0x06001491 RID: 5265 RVA: 0x0028FD4C File Offset: 0x0028DF4C
		private KcbDonthuocChitiet[] CreatePresDetail()
		{
			IEnumerable<GridEXRow> enumerable = from thuoc in this.grdDichvuSaochep.GetCheckedRows()
			where Utility.Int32Dbnull(thuoc.Cells["id_loaithanhtoan"].Value) == 3
			select thuoc;
			GridEXRow[] source = (enumerable as GridEXRow[]) ?? enumerable.ToArray<GridEXRow>();
			KcbDonthuocChitiet[] array = new KcbDonthuocChitiet[source.Count<GridEXRow>()];
			int num = 0;
			foreach (GridEXRow gridEXRow in source.AsEnumerable<GridEXRow>())
			{
				array[num] = new KcbDonthuocChitiet();
				array[num].IdChitietdonthuoc = (long)Utility.Int32Dbnull(gridEXRow.Cells["id_phieu_chitiet"].Value);
				array[num].IdDonthuoc = (long)Utility.Int32Dbnull(gridEXRow.Cells["id_phieu"].Value);
				array[num].SoLuong = Utility.Int32Dbnull(gridEXRow.Cells["so_luong"].Value);
				array[num].IdKho = new int?((int)Utility.Int16Dbnull(gridEXRow.Cells["id_kho"].Value));
				num++;
			}
			return array;
		}

		// Token: 0x06001492 RID: 5266 RVA: 0x0028FEE0 File Offset: 0x0028E0E0
		private KcbDonthuocChitiet[] CreatePresDetailVTTH()
		{
			IEnumerable<GridEXRow> enumerable = from thuoc in this.grdDichvuSaochep.GetCheckedRows()
			where Utility.Int32Dbnull(thuoc.Cells["id_loaithanhtoan"].Value) == 5
			select thuoc;
			GridEXRow[] source = (enumerable as GridEXRow[]) ?? enumerable.ToArray<GridEXRow>();
			KcbDonthuocChitiet[] array = new KcbDonthuocChitiet[source.Count<GridEXRow>()];
			int num = 0;
			foreach (GridEXRow gridEXRow in source.AsEnumerable<GridEXRow>())
			{
				array[num] = new KcbDonthuocChitiet();
				array[num].IdDonthuoc = (long)Utility.Int32Dbnull(gridEXRow.Cells["id_phieu"].Value);
				array[num].IdChitietdonthuoc = (long)Utility.Int32Dbnull(gridEXRow.Cells["id_phieu_chitiet"].Value);
				array[num].SoLuong = Utility.Int32Dbnull(gridEXRow.Cells["so_luong"].Value);
				array[num].IdKho = new int?((int)Utility.Int16Dbnull(gridEXRow.Cells["id_kho"].Value));
				num++;
			}
			return array;
		}

		// Token: 0x06001493 RID: 5267 RVA: 0x00290074 File Offset: 0x0028E274
		private KcbChidinhclsChitiet[] CreateChiDinhCLS()
		{
			IEnumerable<GridEXRow> enumerable = from thuoc in this.grdDichvuSaochep.GetCheckedRows()
			where Utility.Int32Dbnull(thuoc.Cells["id_loaithanhtoan"].Value) == 2
			select thuoc;
			GridEXRow[] source = (enumerable as GridEXRow[]) ?? enumerable.ToArray<GridEXRow>();
			KcbChidinhclsChitiet[] array = new KcbChidinhclsChitiet[source.Count<GridEXRow>()];
			int num = 0;
			foreach (GridEXRow gridEXRow in source.AsEnumerable<GridEXRow>())
			{
				array[num] = new KcbChidinhclsChitiet();
				array[num].IdChitietchidinh = (long)Utility.Int32Dbnull(gridEXRow.Cells["id_phieu_chitiet"].Value);
				array[num].SoLuong = new decimal?(Utility.Int32Dbnull(gridEXRow.Cells["so_luong"].Value));
				num++;
			}
			return array;
		}

		// Token: 0x06001494 RID: 5268 RVA: 0x00290188 File Offset: 0x0028E388
		private NoitruPhieudieutri[] TaoPhieudieutriNoitru()
		{
			int num = 0;
			NoitruPhieudieutri[] array = new NoitruPhieudieutri[this.grdNgaysaochep.GetDataRows().Length];
			foreach (GridEXRow gridEXRow in this.grdNgaysaochep.GetDataRows())
			{
				array[num] = new NoitruPhieudieutri();
				array[num].MaLuotkham = Utility.sDbnull(this.objLuotkham.MaLuotkham);
				array[num].IdBenhnhan = new long?((long)Utility.Int32Dbnull(this.objLuotkham.IdBenhnhan));
				array[num].NgayDieutri = new DateTime?(Convert.ToDateTime(gridEXRow.Cells[NoitruPhieudieutri.Columns.NgayDieutri].Value));
				array[num].TenMaytao = globalVariables.gv_strComputerName;
				array[num].IpMaytao = globalVariables.gv_strIPAddress;
				array[num].IdKhoanoitru = new short?(Utility.Int16Dbnull(this.cboKhoaHientai.SelectedValue, globalVariables.idKhoatheoMay));
				array[num].GioDieutri = Utility.GetValueFromGridColumn(gridEXRow, NoitruPhieudieutri.Columns.GioDieutri);
				array[num].TthaiIn = new byte?(0);
				array[num].IdBacsi = new short?(globalVariables.gv_intIDNhanvien);
				array[num].Thu = Utility.ConvertDayVietnamese(Convert.ToDateTime(gridEXRow.Cells[NoitruPhieudieutri.Columns.NgayDieutri].Value).DayOfWeek.ToString());
				if (this.chkYlenh.Checked)
				{
					array[num].ThongtinTheodoi = Utility.GetValueFromGridColumn(this.grdPhieudieutrigoc, NoitruPhieudieutri.Columns.ThongtinTheodoi);
					array[num].ThongtinDieutri = Utility.GetValueFromGridColumn(this.grdPhieudieutrigoc, NoitruPhieudieutri.Columns.ThongtinDieutri);
				}
				num++;
			}
			return array;
		}

		// Token: 0x06001495 RID: 5269 RVA: 0x00290354 File Offset: 0x0028E554
		private void cmdSaoChepPhieu_Click(object sender, EventArgs e)
		{
			if (!Utility.isValidGrid(this.grdPhieudieutrigoc))
			{
				Utility.ShowMsg("Bạn cần chọn phiếu điều trị gốc để thực hiện sao chép", "Thông báo", MessageBoxIcon.Hand);
				this.grdPhieudieutrigoc.Focus();
			}
			else if (this.grdDichvuSaochep.GetCheckedRows().Length <= 0)
			{
				Utility.ShowMsg("Bạn cần chọn ít nhất 1 dịch vụ cần sao chép", "Thông báo", MessageBoxIcon.Hand);
				this.grdDichvuSaochep.Focus();
			}
			else if (Utility.Int16Dbnull(this.cboKhoaHientai.SelectedValue, -1) < 0)
			{
				Utility.ShowMsg("Bạn cần chọn khoa nội trú hiện tại đang lập phiếu điều trị cho bệnh nhân", "Thông báo", MessageBoxIcon.Hand);
				this.cboKhoaHientai.Focus();
			}
			else if (this.grdNgaysaochep.GetDataRows().Count<GridEXRow>() <= 0)
			{
				Utility.ShowMsg("Bạn cần chọn ít nhất một ngày cần sao chép", "Thông báo", MessageBoxIcon.Hand);
				this.cmdAddNgay.Focus();
			}
			else
			{
				bool flag = true;
				if (Utility.Int16Dbnull(this.cboKhoaHientai.SelectedValue, -1) != Utility.Int16Dbnull(this.objLuotkham.IdKhoanoitru, -1))
				{
					if (!Utility.AcceptQuestion("Bệnh nhân đang nằm ở khoa nội trú khác với khoa Hiện tại bạn đang chọn. Bạn có chắc chắn đang tạo các phiếu điều trị cho khoa " + this.cboKhoaHientai.Text + " hay không?", "Thông báo", true))
					{
						this.cboKhoaHientai.Focus();
						return;
					}
				}
				if (!flag || Utility.AcceptQuestion("Bạn đã chắc chắn muốn sao chép phiếu điều trị cho các ngày bạn đang chọn không?", "Thông báo", true))
				{
					NoitruPhieudieutri[] lstPhieudieutri = this.TaoPhieudieutriNoitru();
					ActionResult actionResult = new noitru_phieudieutri().SaoChepPhieuDieuTri(lstPhieudieutri, this.objLuotkham, this.CreateChiDinhCLS(), this.CreatePresDetail());
					ActionResult actionResult2 = actionResult;
					if (actionResult2 != ActionResult.Error)
					{
						if (actionResult2 == ActionResult.Success)
						{
							this.b_Cancel = true;
							if (this._OnCopyComplete != null)
							{
								this._OnCopyComplete();
							}
							Utility.ShowMsg("Bạn sao chép thành công. Nhấn OK để kết thúc", "Thông báo");
						}
					}
					else
					{
						Utility.ShowMsg("Lỗi trong quá trình sao chép", "Thông báo");
					}
				}
			}
		}

		// Token: 0x06001496 RID: 5270 RVA: 0x00290560 File Offset: 0x0028E760
		private void RowFilter()
		{
			string text = "";
			string text2 = "";
			string text3 = "";
			if (this.chkCLS.Checked)
			{
				text = string.Format("{0}={1}", "id_loaithanhtoan", 2);
			}
			if (this.chkThuoc.Checked)
			{
				text2 = string.Format("{0}={1}", "id_loaithanhtoan", 3);
			}
			if (this.chkVatTu.Checked)
			{
				text3 = string.Format("{0}={1}", "id_loaithanhtoan", 5);
			}
			string rowFilter = string.Format("{0} or {1} or {2}", string.IsNullOrEmpty(text) ? "1=2" : text, string.IsNullOrEmpty(text2) ? "1=2" : text2, string.IsNullOrEmpty(text3) ? "1=2" : text3);
			this.m_dtDataPhieuDT.DefaultView.RowFilter = rowFilter;
			this.m_dtDataPhieuDT.AcceptChanges();
		}

		// Token: 0x06001497 RID: 5271 RVA: 0x00290668 File Offset: 0x0028E868
		private void chkCLS_CheckedChanged(object sender, EventArgs e)
		{
			if (this.mv_blnHasLoaded)
			{
				PropertyLib._NoitruProperties.SaochepCLS = this.chkCLS.Checked;
				PropertyLib.SaveProperty(PropertyLib._NoitruProperties);
				this.RowFilter();
			}
		}

		// Token: 0x06001498 RID: 5272 RVA: 0x002906AC File Offset: 0x0028E8AC
		private void chkThuoc_CheckedChanged(object sender, EventArgs e)
		{
			if (this.mv_blnHasLoaded)
			{
				PropertyLib._NoitruProperties.SaochepThuoc = this.chkThuoc.Checked;
				PropertyLib.SaveProperty(PropertyLib._NoitruProperties);
				this.RowFilter();
			}
		}

		// Token: 0x06001499 RID: 5273 RVA: 0x002906F0 File Offset: 0x0028E8F0
		private void chkVatTu_CheckedChanged(object sender, EventArgs e)
		{
			if (this.mv_blnHasLoaded)
			{
				PropertyLib._NoitruProperties.SaochepVTTH = this.chkVatTu.Checked;
				PropertyLib.SaveProperty(PropertyLib._NoitruProperties);
				this.RowFilter();
			}
		}

		// Token: 0x0600149A RID: 5274 RVA: 0x00290732 File Offset: 0x0028E932
		private void dtSaoChepNgay_DatesChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x0600149B RID: 5275 RVA: 0x002908C0 File Offset: 0x0028EAC0
		private int getmaxPhieuDieuTri()
		{
			EnumerableRowCollection<int> source = from phieu in this.m_dtDanhsachNgaysaochep.AsEnumerable()
			let y = Utility.Int32Dbnull(phieu["STT"])
			select y;
			int num;
			if (source.Any<int>())
			{
				num = Utility.Int32Dbnull(source.Max());
			}
			else
			{
				num = 0;
			}
			return num + 1;
		}

		// Token: 0x0600149C RID: 5276 RVA: 0x00290994 File Offset: 0x0028EB94
		private void BindNgayDieutri()
		{
			DateTime[] selectedDates = this.dtSaoChepNgay.SelectedDates;
			DateTime[] array = selectedDates;
			for (int i = 0; i < array.Length; i++)
			{
				DateTime ngaythang = array[i];
				EnumerableRowCollection<DataRow> source = this.m_dtDanhsachNgaysaochep.AsEnumerable().Where(delegate(DataRow ngay)
				{
					DateTime date = Convert.ToDateTime(ngay[NoitruPhieudieutri.Columns.NgayDieutri]).Date;
					DateTime ngaythang2 = ngaythang;
					return date == ngaythang2.Date;
				});
				SubSonic.Constraint constraint = new Select().From(NoitruPhieudieutri.Schema).Where(NoitruPhieudieutri.Columns.NgayDieutri);
				DateTime ngaythang3 = ngaythang;
				NoitruPhieudieutri noitruPhieudieutri = constraint.IsEqualTo(ngaythang3.Date).And(NoitruPhieudieutri.Columns.MaLuotkham).IsEqualTo(this.objLuotkham.MaLuotkham).And(NoitruPhieudieutri.Columns.IdBenhnhan).IsEqualTo(this.objLuotkham.IdBenhnhan).ExecuteSingle<NoitruPhieudieutri>();
				if (!source.Any<DataRow>() && noitruPhieudieutri == null)
				{
					DataRow dataRow = this.m_dtDanhsachNgaysaochep.NewRow();
					dataRow["STT"] = Utility.Int32Dbnull(this.getmaxPhieuDieuTri());
					dataRow[NoitruPhieudieutri.Columns.NgayDieutri] = ngaythang;
					DataRow dataRow2 = dataRow;
					string columnName = "sNgay_Dieutri";
					ngaythang3 = ngaythang;
					dataRow2[columnName] = ngaythang3.Date;
					dataRow[NoitruPhieudieutri.Columns.GioDieutri] = DateTime.Now.ToString("hh:mm:ss");
					DataRow dataRow3 = dataRow;
					string thu = NoitruPhieudieutri.Columns.Thu;
					ngaythang3 = ngaythang;
					dataRow3[thu] = Utility.ConvertDayVietnamese(ngaythang3.DayOfWeek.ToString());
					this.m_dtDanhsachNgaysaochep.Rows.Add(dataRow);
				}
			}
			Utility.SetDataSourceForDataGridEx(this.grdNgaysaochep, this.m_dtDanhsachNgaysaochep, false, true, "1=1", NoitruPhieudieutri.Columns.NgayDieutri);
			Utility.SetGridEXSortKey(this.grdNgaysaochep, NoitruPhieudieutri.Columns.NgayDieutri, Janus.Windows.GridEX.SortOrder.Ascending);
			this.Modifycommands();
		}

		// Token: 0x0600149D RID: 5277 RVA: 0x00290BA4 File Offset: 0x0028EDA4
		private void InitTableStructure()
		{
			try
			{
				this.m_dtDanhsachNgaysaochep = new DataTable();
				this.m_dtDanhsachNgaysaochep.Columns.AddRange(new DataColumn[]
				{
					new DataColumn("STT", typeof(int)),
					new DataColumn(NoitruPhieudieutri.Columns.NgayDieutri, typeof(DateTime)),
					new DataColumn("THU", typeof(string)),
					new DataColumn("sNgay_Dieutri", typeof(string)),
					new DataColumn(NoitruPhieudieutri.Columns.GioDieutri, typeof(string))
				});
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600149E RID: 5278 RVA: 0x00290C78 File Offset: 0x0028EE78
		private void Modifycommands()
		{
			EnumerableRowCollection<DataRow> source = from phieu in this.m_dtDanhsachNgaysaochep.AsEnumerable()
			select phieu;
			this.cmdPhieuDieuTri.Enabled = source.Any<DataRow>();
			this.cmdSaoChepPhieu.Enabled = source.Any<DataRow>();
		}

		// Token: 0x0600149F RID: 5279 RVA: 0x00290CDA File Offset: 0x0028EEDA
		private void dtSaoChepNgay_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060014A0 RID: 5280 RVA: 0x00290D18 File Offset: 0x0028EF18
		private void cmdPhieuDieuTri_Click(object sender, EventArgs e)
		{
			EnumerableRowCollection<DataRow> source = from phieu in this.m_dtDanhsachNgaysaochep.AsEnumerable()
			where Utility.Int32Dbnull(phieu["STT"]) == Utility.Int32Dbnull(this.grdNgaysaochep.GetValue("STT"))
			select phieu;
			if (source.Any<DataRow>())
			{
				DataRow dataRow = source.FirstOrDefault<DataRow>();
				if (dataRow != null)
				{
					dataRow.Delete();
				}
				this.m_dtDanhsachNgaysaochep.AcceptChanges();
			}
			this.Modifycommands();
		}

		// Token: 0x060014A1 RID: 5281 RVA: 0x00290D7B File Offset: 0x0028EF7B
		private void PhieuDieuTri_Opening(object sender, CancelEventArgs e)
		{
			this.Modifycommands();
		}

		// Token: 0x060014A2 RID: 5282 RVA: 0x00290D85 File Offset: 0x0028EF85
		private void cmdAddNgay_Click(object sender, EventArgs e)
		{
			this.BindNgayDieutri();
		}

		// Token: 0x060014A3 RID: 5283 RVA: 0x00290D8F File Offset: 0x0028EF8F
		private void label22_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0400231B RID: 8987
		public DataTable m_dtPhieudieutri;

		// Token: 0x0400231D RID: 8989
		public KcbLuotkham objLuotkham;

		// Token: 0x0400231E RID: 8990
		public bool b_Cancel = false;

		// Token: 0x0400231F RID: 8991
		private bool mv_blnHasLoaded = false;

		// Token: 0x04002320 RID: 8992
		private DataTable m_dNoitruPhieudieutri = new DataTable();

		// Token: 0x04002321 RID: 8993
		private DataTable m_dtDataPhieuDT = new DataTable();

		// Token: 0x04002322 RID: 8994
		private DataTable m_dtDanhsachNgaysaochep;

		// Token: 0x020000DE RID: 222
		// (Invoke) Token: 0x060014AE RID: 5294
		public delegate void OnCopyComplete();
	}
}
