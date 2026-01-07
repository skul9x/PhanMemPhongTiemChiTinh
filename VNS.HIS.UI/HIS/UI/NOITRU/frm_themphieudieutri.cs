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
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using Janus.Windows.UI.Dock;
using Janus.Windows.UI.StatusBar;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.NOITRU
{
	// Token: 0x020000DF RID: 223
	public partial class frm_themphieudieutri : Form
	{
		// Token: 0x060014B1 RID: 5297 RVA: 0x00292678 File Offset: 0x00290878
		public frm_themphieudieutri()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			base.KeyPreview = true;
			this.cboBacSy.Enabled = true;
			this.CauHinh();
		}

		// Token: 0x060014B2 RID: 5298 RVA: 0x00292700 File Offset: 0x00290900
		public void SetDate()
		{
			try
			{
				this.MinDate = this.objBuongGiuong.NgayVaokhoa;
				this.MaxDate = ((this.objBuongGiuong.NgayKetthuc != null) ? this.objBuongGiuong.NgayKetthuc.Value : new DateTime(2099, 12, 31));
				if (Utility.Int32Dbnull(Utility.GetYYYYMMDD(this.dtNgayLapPhieu.MaxDate), 0) <= Utility.Int32Dbnull(Utility.GetYYYYMMDD(globalVariables.SysDate), 0))
				{
					this.dtNgayLapPhieu.Value = (this.dtGioLapPhieu.Value = this.MaxDate);
				}
				else
				{
					this.dtNgayLapPhieu.Value = (this.dtGioLapPhieu.Value = globalVariables.SysDate);
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x060014B3 RID: 5299 RVA: 0x002927FC File Offset: 0x002909FC
		private void CauHinh()
		{
			this.cboKhoaNoiTru.Enabled = globalVariables.IsAdmin;
		}

		// Token: 0x060014B4 RID: 5300 RVA: 0x00292810 File Offset: 0x00290A10
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060014B5 RID: 5301 RVA: 0x0029281C File Offset: 0x00290A1C
		private void InitData()
		{
			try
			{
				DataTable dataTable = new DataTable();
				dataTable = THU_VIEN_CHUNG.LaydanhsachKhoanoitruTheoBacsi(globalVariables.UserName, Utility.Bool2byte(globalVariables.IsAdmin), 1);
				DataBinding.BindDataCombobox(this.cboKhoaNoiTru, dataTable, DmucKhoaphong.Columns.IdKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "", true);
				if (this.objBuongGiuong != null)
				{
					this.cboKhoaNoiTru.SelectedIndex = Utility.GetSelectedIndex(this.cboKhoaNoiTru, this.objBuongGiuong.IdKhoanoitru.ToString());
				}
				else if (this.objLuotkham != null)
				{
					this.cboKhoaNoiTru.SelectedIndex = Utility.GetSelectedIndex(this.cboKhoaNoiTru, this.objLuotkham.IdKhoanoitru.ToString());
				}
				else
				{
					this.cboKhoaNoiTru.SelectedIndex = Utility.GetSelectedIndex(this.cboKhoaNoiTru, globalVariables.idKhoatheoMay.ToString());
				}
				if (this.cboKhoaNoiTru.SelectedIndex != 0 && this.cboKhoaNoiTru.Items.Count == 1)
				{
					this.cboKhoaNoiTru.SelectedIndex = 0;
				}
				DataTable dataTable2 = THU_VIEN_CHUNG.LaydanhsachBacsi(-1, 1);
				DataBinding.BindDataCombobox(this.cboBacSy, dataTable2, DmucNhanvien.Columns.IdNhanvien, DmucNhanvien.Columns.TenNhanvien, "---Bác sỹ điều trị---", true);
				if (globalVariables.gv_intIDNhanvien <= 0)
				{
					if (this.cboBacSy.Items.Count > 0)
					{
						this.cboBacSy.SelectedIndex = 0;
					}
				}
				else if (this.cboBacSy.Items.Count > 0)
				{
					this.cboBacSy.SelectedIndex = Utility.GetSelectedIndex(this.cboBacSy, globalVariables.gv_intIDNhanvien.ToString());
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060014B6 RID: 5302 RVA: 0x002929F8 File Offset: 0x00290BF8
		private void frm_themphieudieutri_Load(object sender, EventArgs e)
		{
			this.InitData();
			this.getData();
			this.SetDate();
			this.ModifyCommands();
			this.cboKhoaNoiTru.Enabled = (globalVariables.IsAdmin || this.cboKhoaNoiTru.Items.Count > 1);
			this.cboBacSy.Enabled = globalVariables.IsAdmin;
		}

		// Token: 0x060014B7 RID: 5303 RVA: 0x00292A60 File Offset: 0x00290C60
		private void ModifyCommands()
		{
			if (this.em_Action == action.Update)
			{
				this.cmdSave.Enabled = (Utility.sDbnull(this.objPhieudieutri.NguoiTao) == globalVariables.UserName || globalVariables.IsAdmin);
			}
			if (this.objPhieudieutri != null)
			{
				Utility.SetMsg(this.lblMsg, string.Format("Phiếu điều trị của người dùng :{0}", this.objPhieudieutri.NguoiTao), true);
			}
			else
			{
				Utility.SetMsg(this.lblMsg, string.Format("Phiếu điều trị của người dùng :{0}", globalVariables.UserName), true);
			}
		}

		// Token: 0x060014B8 RID: 5304 RVA: 0x00292B00 File Offset: 0x00290D00
		private void getData()
		{
			if (this.objPhieudieutri != null && this.objPhieudieutri.IdPhieudieutri > 0L)
			{
				if (this.objPhieudieutri.NgayDieutri == null)
				{
					this.objPhieudieutri.NgayDieutri = new DateTime?(DateTime.Now);
				}
				this.txtTreat_ID.Text = this.objPhieudieutri.IdPhieudieutri.ToString();
				this.dtNgayLapPhieu.Value = this.objPhieudieutri.NgayDieutri.Value;
				this.dtGioLapPhieu.Text = this.objPhieudieutri.GioDieutri;
				this.txtBstheodoi.Text = this.objPhieudieutri.ThongtinDieutri;
				this.txtDieuduongtheodoi.Text = this.objPhieudieutri.ThongtinTheodoi;
				this.cboKhoaNoiTru.SelectedIndex = Utility.GetSelectedIndex(this.cboKhoaNoiTru, this.objPhieudieutri.IdKhoanoitru.ToString());
				this.chkPhieuBoSung.Checked = Utility.Byte2Bool(this.objPhieudieutri.TthaiBosung);
				this.cboBacSy.SelectedIndex = Utility.GetSelectedIndex(this.cboBacSy, this.objPhieudieutri.IdBacsi.ToString());
				if (this.objBuongGiuong == null)
				{
					this.objBuongGiuong = ReadOnlyRecord<NoitruPhanbuonggiuong>.FetchByID(this.objPhieudieutri.IdBuongGiuong);
				}
			}
			else
			{
				this.dtNgayLapPhieu.Value = this.dtNgayLapPhieu.MaxDate;
				this.dtGioLapPhieu.Value = this.dtNgayLapPhieu.MaxDate;
			}
		}

		// Token: 0x060014B9 RID: 5305 RVA: 0x00292CBC File Offset: 0x00290EBC
		private bool IsValidData()
		{
			if (!this.chkPhieuBoSung.Checked)
			{
				if (this.em_Action == action.Insert)
				{
					DateTime t = new DateTime(this.dtNgayLapPhieu.Value.Year, this.dtNgayLapPhieu.Value.Month, this.dtNgayLapPhieu.Value.Day, this.dtGioLapPhieu.Value.Hour, this.dtGioLapPhieu.Value.Minute, 0);
					if (t < this.MinDate || t > this.MaxDate)
					{
						Utility.ShowMsg(string.Format("Ngày lập phiếu phải nằm trong khoảng {0} và {1}", this.MinDate.ToString("dd/MM/yyyy HH:mm:ss"), this.MaxDate.ToString("dd/MM/yyyy HH:mm:ss")));
						return false;
					}
					NoitruPhieudieutri noitruPhieudieutri = new Select().From(NoitruPhieudieutri.Schema).Where(NoitruPhieudieutri.NgayDieutriColumn).IsEqualTo(this.dtNgayLapPhieu.Value.Date).And(NoitruPhieudieutri.Columns.TthaiBosung).IsEqualTo(0).And(NoitruPhieudieutri.Columns.IdKhoanoitru).IsEqualTo(Utility.Int32Dbnull(this.cboKhoaNoiTru.SelectedValue, -1)).And(NoitruPhieudieutri.MaLuotkhamColumn).IsEqualTo(Utility.sDbnull(this.objLuotkham.MaLuotkham, "")).ExecuteSingle<NoitruPhieudieutri>();
					if (noitruPhieudieutri != null)
					{
						Utility.ShowMsg(string.Concat(new string[]
						{
							"Đã tồn tại phiếu điều trị chính cho tại khoa ",
							this.cboKhoaNoiTru.Text,
							" cho ngày: ",
							this.dtNgayLapPhieu.Value.ToString("dd/MM/yyyy"),
							".\n Nếu bạn muốn nhập thêm phiếu bổ sung có thể check vào phiếu bổ sung \n Mời bạn nhập ngày khác"
						}));
						this.dtNgayLapPhieu.Focus();
						return false;
					}
				}
				else
				{
					NoitruPhieudieutri noitruPhieudieutri = new Select().From(NoitruPhieudieutri.Schema).Where(NoitruPhieudieutri.NgayDieutriColumn).IsEqualTo(this.dtNgayLapPhieu.Value.Date).And(NoitruPhieudieutri.IdPhieudieutriColumn).IsNotEqualTo(this.objPhieudieutri.IdPhieudieutri).And(NoitruPhieudieutri.Columns.IdKhoanoitru).IsEqualTo(Utility.Int32Dbnull(this.cboKhoaNoiTru.SelectedValue, -1)).And(NoitruPhieudieutri.Columns.TthaiBosung).IsEqualTo(0).And(NoitruPhieudieutri.MaLuotkhamColumn).IsEqualTo(Utility.sDbnull(this.objLuotkham.MaLuotkham, "")).ExecuteSingle<NoitruPhieudieutri>();
					if (noitruPhieudieutri != null)
					{
						Utility.ShowMsg(string.Concat(new string[]
						{
							"Đã tồn tại phiếu điều trị chính tại khoa ",
							this.cboKhoaNoiTru.Text,
							" cho ngày: ",
							this.dtNgayLapPhieu.Value.ToString("dd/MM/yyyy"),
							".\nChú ý: Bạn không thể biến đổi từ một phiếu bổ sung thành một phiếu điều trị chính nếu phiếu chính đã tồn tại"
						}));
						this.dtNgayLapPhieu.Focus();
						return false;
					}
				}
			}
			bool result;
			if (this.cboKhoaNoiTru.SelectedIndex <= 0)
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải chọn khoa nội trú", true);
				this.cboKhoaNoiTru.Focus();
				result = false;
			}
			else if (this.cboBacSy.SelectedIndex <= 0)
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải chọn bác sỹ điều trị mời bạn xem lại", true);
				this.cboBacSy.Focus();
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x060014BA RID: 5306 RVA: 0x00293080 File Offset: 0x00291280
		private void cmdSave_Click(object sender, EventArgs e)
		{
			if (this.IsValidData())
			{
				switch (this.em_Action)
				{
				case action.Insert:
					this.ThemPhieuDieuTri();
					break;
				case action.Update:
					this.UpdatePhieuDieuTri();
					break;
				}
			}
		}

		// Token: 0x060014BB RID: 5307 RVA: 0x002930C4 File Offset: 0x002912C4
		private void ThemPhieuDieuTri()
		{
			if (this.objPhieudieutri == null)
			{
				this.objPhieudieutri = new NoitruPhieudieutri();
			}
			if (this.em_Action == action.Update)
			{
				this.objPhieudieutri.MarkOld();
				this.objPhieudieutri.IsLoaded = true;
				this.objPhieudieutri.IsNew = false;
				this.objPhieudieutri.IdPhieudieutri = (long)Utility.Int32Dbnull(this.txtTreat_ID.Text, -1);
				this.objPhieudieutri.NguoiSua = globalVariables.UserName;
				this.objPhieudieutri.NgaySua = new DateTime?(globalVariables.SysDate);
				this.objPhieudieutri.TenMaysua = globalVariables.gv_strComputerName;
				this.objPhieudieutri.IpMaysua = globalVariables.gv_strIPAddress;
			}
			else
			{
				this.objPhieudieutri.TrangThai = new byte?(0);
				this.objPhieudieutri.IsNew = true;
				this.objPhieudieutri.TenMaytao = globalVariables.gv_strComputerName;
				this.objPhieudieutri.IpMaytao = globalVariables.gv_strIPAddress;
				this.objPhieudieutri.NguoiTao = globalVariables.UserName;
				this.objPhieudieutri.NgayTao = new DateTime?(globalVariables.SysDate);
				this.objPhieudieutri.TthaiIn = new byte?(0);
			}
			this.objPhieudieutri.TthaiBosung = new byte?(Utility.Bool2byte(this.chkPhieuBoSung.Checked));
			this.objPhieudieutri.IdPhieudieutri = (long)Utility.Int32Dbnull(this.txtTreat_ID.Text, -1);
			this.objPhieudieutri.ThongtinDieutri = Utility.DoTrim(this.txtBstheodoi.Text);
			this.objPhieudieutri.ThongtinTheodoi = Utility.DoTrim(this.txtDieuduongtheodoi.Text);
			this.objPhieudieutri.NgayDieutri = new DateTime?(this.dtNgayLapPhieu.Value.Date);
			this.objPhieudieutri.GioDieutri = this.dtGioLapPhieu.Text;
			this.objPhieudieutri.Thu = Utility.ConvertDayVietnamese(this.dtNgayLapPhieu.Value.DayOfWeek.ToString());
			this.objPhieudieutri.MaLuotkham = Utility.sDbnull(this.objLuotkham.MaLuotkham, "");
			this.objPhieudieutri.IdKhoanoitru = new short?(this.objBuongGiuong.IdKhoanoitru);
			this.objPhieudieutri.IdBuongGiuong = new long?((long)((this.objBuongGiuong != null) ? Utility.Int32Dbnull(this.objBuongGiuong.Id) : -1));
			this.objPhieudieutri.IdBuong = new int?((this.objBuongGiuong != null) ? Utility.Int32Dbnull(this.objBuongGiuong.IdBuong) : -1);
			this.objPhieudieutri.IdGiuong = new int?((this.objBuongGiuong != null) ? Utility.Int32Dbnull(this.objBuongGiuong.IdGiuong) : -1);
			this.objPhieudieutri.IdBenhnhan = new long?((long)Utility.Int32Dbnull(this.objLuotkham.IdBenhnhan, -1));
			NoitruPhieudieutri noitruPhieudieutri = this.objPhieudieutri;
			short? num = this.objLuotkham.IdBuong;
			noitruPhieudieutri.IdBuong = ((num != null) ? new int?((int)num.GetValueOrDefault()) : null);
			NoitruPhieudieutri noitruPhieudieutri2 = this.objPhieudieutri;
			num = this.objLuotkham.IdGiuong;
			noitruPhieudieutri2.IdGiuong = ((num != null) ? new int?((int)num.GetValueOrDefault()) : null);
			if (this.cboBacSy.SelectedIndex > 0)
			{
				this.objPhieudieutri.IdBacsi = new short?(Utility.Int16Dbnull(this.cboBacSy.SelectedValue));
			}
			else
			{
				this.objPhieudieutri.IdBacsi = new short?(globalVariables.gv_intIDNhanvien);
			}
			ActionResult actionResult = new noitru_phieudieutri().ThemPhieudieutri(this.objPhieudieutri);
			ActionResult actionResult2 = actionResult;
			if (actionResult2 != ActionResult.Error)
			{
				if (actionResult2 == ActionResult.Success)
				{
					this.txtTreat_ID.Text = Utility.sDbnull(this.objPhieudieutri.IdPhieudieutri, -1);
					DataRow dataRow = this.p_TreatMent.NewRow();
					Utility.FromObjectToDatarow(this.objPhieudieutri, ref dataRow);
					dataRow["sngay_dieutri"] = this.dtNgayLapPhieu.Value.ToString("dd/MM/yyyy");
					if (this.cboBacSy.SelectedIndex > 0)
					{
						dataRow["ten_bacsidieutri"] = this.cboBacSy.Text;
					}
					this.p_TreatMent.Rows.Add(dataRow);
					Utility.GotoNewRowJanus(this.grdList, NoitruPhieudieutri.Columns.IdPhieudieutri, this.objPhieudieutri.IdPhieudieutri.ToString());
					this.b_Cancel = true;
					base.Close();
				}
			}
			else
			{
				Utility.ShowMsg("Lỗi trong quá trình thêm phiếu điều trị", "Thông báo lỗi", MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060014BC RID: 5308 RVA: 0x002935D4 File Offset: 0x002917D4
		private void UpdateNgayPhieuDieuTri()
		{
			new Update(KcbChidinhcl.Schema).Set(KcbChidinhcl.Columns.NgayChidinh).EqualTo(this.dtNgayLapPhieu.Value).Set(KcbChidinhcl.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(KcbChidinhcl.Columns.NgaySua).EqualTo(globalVariables.SysDate).Where(KcbChidinhcl.Columns.IdDieutri).IsEqualTo(Utility.Int32Dbnull(this.txtTreat_ID.Text)).Execute();
			new Update(KcbDonthuoc.Schema).Set(KcbDonthuoc.Columns.NgayKedon).EqualTo(this.dtNgayLapPhieu.Value).Set(KcbDonthuoc.Columns.NguoiSua).EqualTo(globalVariables.UserName).Set(KcbDonthuoc.Columns.NgaySua).EqualTo(globalVariables.SysDate).Where(KcbDonthuoc.Columns.IdPhieudieutri).IsEqualTo(Utility.Int32Dbnull(this.txtTreat_ID.Text)).Execute();
		}

		// Token: 0x060014BD RID: 5309 RVA: 0x00293720 File Offset: 0x00291920
		private void UpdatePhieuDieuTri()
		{
			this.objPhieudieutri.IdPhieudieutri = (long)Utility.Int32Dbnull(this.txtTreat_ID.Text, -1);
			if (this.objPhieudieutri.IdPhieudieutri > 0L)
			{
				this.objPhieudieutri.MarkOld();
				this.objPhieudieutri.IsLoaded = true;
				this.objPhieudieutri.IsNew = false;
				this.objPhieudieutri.IdPhieudieutri = (long)Utility.Int32Dbnull(this.txtTreat_ID.Text, -1);
				this.objPhieudieutri.NguoiSua = globalVariables.UserName;
				this.objPhieudieutri.NgaySua = new DateTime?(globalVariables.SysDate);
				this.objPhieudieutri.TenMaysua = globalVariables.gv_strComputerName;
				this.objPhieudieutri.IpMaysua = globalVariables.gv_strIPAddress;
			}
			else
			{
				this.objPhieudieutri.TthaiIn = new byte?(0);
				this.objPhieudieutri.TrangThai = new byte?(0);
				this.objPhieudieutri.TenMaytao = globalVariables.gv_strComputerName;
				this.objPhieudieutri.IpMaytao = globalVariables.gv_strIPAddress;
				this.objPhieudieutri.NguoiTao = globalVariables.UserName;
				this.objPhieudieutri.NgayTao = new DateTime?(globalVariables.SysDate);
			}
			this.objPhieudieutri.ThongtinDieutri = Utility.DoTrim(this.txtBstheodoi.Text);
			this.objPhieudieutri.ThongtinTheodoi = Utility.DoTrim(this.txtDieuduongtheodoi.Text);
			this.objPhieudieutri.NgayDieutri = new DateTime?(this.dtNgayLapPhieu.Value.Date);
			this.objPhieudieutri.GioDieutri = this.dtGioLapPhieu.Text;
			this.objPhieudieutri.Thu = Utility.ConvertDayVietnamese(this.dtNgayLapPhieu.Value.DayOfWeek.ToString());
			this.objPhieudieutri.MaLuotkham = Utility.sDbnull(this.objLuotkham.MaLuotkham, "");
			this.objPhieudieutri.IdBuongGiuong = new long?((long)((this.objBuongGiuong != null) ? Utility.Int32Dbnull(this.objBuongGiuong.Id) : -1));
			this.objPhieudieutri.IdBuong = new int?((this.objBuongGiuong != null) ? Utility.Int32Dbnull(this.objBuongGiuong.IdBuong) : -1);
			this.objPhieudieutri.IdGiuong = new int?((this.objBuongGiuong != null) ? Utility.Int32Dbnull(this.objBuongGiuong.IdGiuong) : -1);
			this.objPhieudieutri.IdKhoanoitru = new short?(this.objBuongGiuong.IdKhoanoitru);
			this.objPhieudieutri.IdBenhnhan = new long?((long)Utility.Int32Dbnull(this.objLuotkham.IdBenhnhan, -1));
			this.objPhieudieutri.TthaiBosung = new byte?(Utility.Bool2byte(this.chkPhieuBoSung.Checked));
			if (this.cboBacSy.SelectedIndex > 0)
			{
				this.objPhieudieutri.IdBacsi = new short?(Utility.Int16Dbnull(this.cboBacSy.SelectedValue));
			}
			else
			{
				this.objPhieudieutri.IdBacsi = new short?(globalVariables.gv_intIDNhanvien);
			}
			ActionResult actionResult = new noitru_phieudieutri().ThemPhieudieutri(this.objPhieudieutri);
			ActionResult actionResult2 = actionResult;
			if (actionResult2 != ActionResult.Error)
			{
				if (actionResult2 == ActionResult.Success)
				{
					DataRow dataRow = this.p_TreatMent.NewRow();
					Utility.FromObjectToDatarow(this.objPhieudieutri, ref dataRow);
					EnumerableRowCollection<DataRow> source = from dt in this.p_TreatMent.AsEnumerable()
					where Utility.Int32Dbnull(dt[NoitruPhieudieutri.Columns.IdPhieudieutri]) == Utility.Int32Dbnull(this.txtTreat_ID.Text, -1)
					select dt;
					if (source.Any<DataRow>())
					{
						DataRow dataRow2 = source.FirstOrDefault<DataRow>();
						if (dataRow2 != null)
						{
							dataRow2.Delete();
						}
						this.p_TreatMent.AcceptChanges();
					}
					if (this.cboBacSy.SelectedIndex > 0)
					{
						if (this.p_TreatMent.Columns.Contains("ten_bacsidieutri"))
						{
							dataRow["ten_bacsidieutri"] = this.cboBacSy.Text;
						}
					}
					dataRow["sngay_dieutri"] = this.dtNgayLapPhieu.Value.ToString("dd/MM/yyyy");
					this.p_TreatMent.Rows.Add(dataRow);
					Utility.GotoNewRowJanus(this.grdList, NoitruPhieudieutri.Columns.IdPhieudieutri, this.objPhieudieutri.IdPhieudieutri.ToString());
					this.b_Cancel = true;
					base.Close();
				}
			}
			else
			{
				Utility.ShowMsg("Lỗi trong quá trình sửa phiếu điều trị", "Thông báo lỗi", MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060014BE RID: 5310 RVA: 0x00293BF8 File Offset: 0x00291DF8
		private void frm_themphieudieutri_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
			if (e.Control && e.KeyCode == Keys.S)
			{
				this.cmdSave_Click(this.cmdSave, new EventArgs());
			}
		}

		// Token: 0x060014BF RID: 5311 RVA: 0x00293C52 File Offset: 0x00291E52
		private void cboBacSy_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060014C0 RID: 5312 RVA: 0x00293C55 File Offset: 0x00291E55
		private void label8_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x04002349 RID: 9033
		public NoitruPhanbuonggiuong objBuongGiuong;

		// Token: 0x0400234A RID: 9034
		public KcbLuotkham objLuotkham;

		// Token: 0x0400234B RID: 9035
		public bool b_Cancel;

		// Token: 0x0400234C RID: 9036
		public action em_Action = action.Insert;

		// Token: 0x0400234D RID: 9037
		public GridEX grdList;

		// Token: 0x0400234E RID: 9038
		private DataTable m_dtNhanVienBsChidinh = new DataTable();

		// Token: 0x0400234F RID: 9039
		public NoitruPhieudieutri objPhieudieutri;

		// Token: 0x04002350 RID: 9040
		public DataTable p_TreatMent = new DataTable();

		// Token: 0x04002351 RID: 9041
		private DateTime MinDate = DateTime.Now;

		// Token: 0x04002352 RID: 9042
		private DateTime MaxDate = DateTime.Now;

		// Token: 0x04002353 RID: 9043
		public List<int> lstPresID = new List<int>();
	}
}
