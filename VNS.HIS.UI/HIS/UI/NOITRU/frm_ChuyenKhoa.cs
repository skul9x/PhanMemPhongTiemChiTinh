using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using Janus.Windows.UI.Dock;
using MaskedTextBox;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.Libs;

namespace VNS.HIS.UI.NOITRU
{
	// Token: 0x020000E3 RID: 227
	public partial class frm_ChuyenKhoa : Form
	{
		// Token: 0x060014F9 RID: 5369 RVA: 0x002997A0 File Offset: 0x002979A0
		public frm_ChuyenKhoa()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.dtNgayChuyen.Value = globalVariables.SysDate;
			this.txtGio.Value = globalVariables.SysDate.Hour;
			this.txtPhut.Value = globalVariables.SysDate.AddMinutes(1.0).Minute;
			this.ClearControl();
			this.dtNgayvao.ValueChanged += this.dtNgayvao_ValueChanged;
			this.CauHinh();
			this.txtDepartment_ID.Visible = globalVariables.IsAdmin;
			this.txtPatientDept_ID.Visible = globalVariables.IsAdmin;
			this.chkAutoCal.CheckedChanged += this.chkAutoCal_CheckedChanged;
			this.txtHour2Cal.Text = THU_VIEN_CHUNG.Laygiatrithamsohethong("NOITRU_SOGIO_LAMTRONNGAY", "1", false);
			this.txtMaLanKham.KeyDown += this.txtMaLanKham_KeyDown;
		}

		// Token: 0x060014FA RID: 5370 RVA: 0x002998F4 File Offset: 0x00297AF4
		private void txtMaLanKham_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return && Utility.DoTrim(this.txtMaLanKham.Text) != "")
			{
				string text = Utility.AutoFullPatientCode(this.txtMaLanKham.Text);
				this.ClearControl();
				this.txtMaLanKham.Text = text;
				this.LoadData();
			}
		}

		// Token: 0x060014FB RID: 5371 RVA: 0x00299960 File Offset: 0x00297B60
		private void chkAutoCal_CheckedChanged(object sender, EventArgs e)
		{
			if (this.chkAutoCal.Checked)
			{
				this.txtSoluong.Text = THU_VIEN_CHUNG.Songay(this.dtNgayvao.Value, this.dtNgayChuyen.Value).ToString();
			}
			else
			{
				this.txtSoluong.Focus();
			}
		}

		// Token: 0x060014FC RID: 5372 RVA: 0x002999C0 File Offset: 0x00297BC0
		private void dtNgayvao_ValueChanged(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(this.txtGio.Text))
			{
				this.txtGiovao.Text = Utility.sDbnull(this.dtNgayvao.Value.Hour);
			}
			if (string.IsNullOrEmpty(this.txtPhut.Text))
			{
				this.txtPhutvao.Text = Utility.sDbnull(this.dtNgayvao.Value.Minute);
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060014FD RID: 5373 RVA: 0x00299A54 File Offset: 0x00297C54
		// (set) Token: 0x060014FE RID: 5374 RVA: 0x00299A6B File Offset: 0x00297C6B
		private string maluotkham { get; set; }

		// Token: 0x060014FF RID: 5375 RVA: 0x00299A74 File Offset: 0x00297C74
		private void CauHinh()
		{
		}

		// Token: 0x06001500 RID: 5376 RVA: 0x00299A77 File Offset: 0x00297C77
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001501 RID: 5377 RVA: 0x00299A81 File Offset: 0x00297C81
		private void frm_ChuyenKhoa_Load(object sender, EventArgs e)
		{
			this.LoadData();
			this.m_blnHasLoaded = true;
		}

		// Token: 0x06001502 RID: 5378 RVA: 0x00299A94 File Offset: 0x00297C94
		private void LoadData()
		{
			this.maluotkham = Utility.AutoFullPatientCode(this.txtMaLanKham.Text);
			this.txtMaLanKham.Text = this.maluotkham;
			this.BindData();
			this.m_dtKhoaNoItru = THU_VIEN_CHUNG.Laydanhmuckhoa("NOI", 0, Utility.Int32Dbnull(this.txtDepartment_ID.Text));
			this.txtKhoanoitru.Init(this.m_dtKhoaNoItru, new List<string>
			{
				DmucKhoaphong.Columns.IdKhoaphong,
				DmucKhoaphong.Columns.MaKhoaphong,
				DmucKhoaphong.Columns.TenKhoaphong
			});
			this.txtKhoanoitru._TextAlign = HorizontalAlignment.Left;
			this.ModifyCommand();
			this.chkAutoCal_CheckedChanged(this.chkAutoCal, new EventArgs());
			this.txtTotalHour.Text = Math.Ceiling((this.dtNgayChuyen.Value - this.dtNgayvao.Value).TotalHours).ToString();
		}

		// Token: 0x06001503 RID: 5379 RVA: 0x00299B94 File Offset: 0x00297D94
		private void ShowPatientList()
		{
			frm_TimKiem_BN frm_TimKiem_BN = new frm_TimKiem_BN();
			frm_TimKiem_BN.SearchByDate = false;
			frm_TimKiem_BN.txtPatientCode.Text = this.txtMaLanKham.Text;
			frm_TimKiem_BN.ShowDialog();
			if (!frm_TimKiem_BN.m_blnCancel)
			{
				this.txtMaLanKham.Text = Utility.sDbnull(frm_TimKiem_BN.MaLuotkham);
				this.BindData();
			}
		}

		// Token: 0x06001504 RID: 5380 RVA: 0x00299BF8 File Offset: 0x00297DF8
		private void ClearControl()
		{
			foreach (object obj in this.grpThongTinBN.Controls)
			{
				Control control = (Control)obj;
				if (control is EditBox)
				{
					((EditBox)control).Clear();
				}
			}
		}

		// Token: 0x06001505 RID: 5381 RVA: 0x00299C7C File Offset: 0x00297E7C
		private void BindData()
		{
			SqlQuery sqlQuery = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(this.txtMaLanKham.Text);
			if (sqlQuery.GetRecordCount() > 0)
			{
				this.objLuotkham = sqlQuery.ExecuteSingle<KcbLuotkham>();
				if (this.objLuotkham != null)
				{
					this.txtMaLanKham.Text = Utility.sDbnull(this.objLuotkham.MaLuotkham);
					this.txtSoBHYT.Text = Utility.sDbnull(this.objLuotkham.MatheBhyt);
					short? num = this.objLuotkham.IdKhoanoitru;
					DmucKhoaphong dmucKhoaphong = ReadOnlyRecord<DmucKhoaphong>.FetchByID((num != null) ? new int?((int)num.GetValueOrDefault()) : null);
					if (dmucKhoaphong != null)
					{
						this.txtDepartmentName.Tag = Utility.sDbnull(dmucKhoaphong.IdKhoaphong);
						this.txtDepartment_ID.Text = Utility.sDbnull(dmucKhoaphong.IdKhoaphong);
						this.txtDepartmentName.Text = Utility.sDbnull(dmucKhoaphong.TenKhoaphong);
					}
					KcbDanhsachBenhnhan kcbDanhsachBenhnhan = ReadOnlyRecord<KcbDanhsachBenhnhan>.FetchByID(this.objLuotkham.IdBenhnhan);
					if (kcbDanhsachBenhnhan != null)
					{
						this.txtPatient_Name.Text = Utility.sDbnull(kcbDanhsachBenhnhan.TenBenhnhan);
						this.txtPatient_ID.Text = Utility.sDbnull(this.objLuotkham.IdBenhnhan);
						this.txtNamSinh.Text = Utility.sDbnull(kcbDanhsachBenhnhan.NamSinh);
						this.txtTuoi.Text = Utility.sDbnull(DateTime.Now.Year - (int)kcbDanhsachBenhnhan.NamSinh);
						this.txtPatientSex.Text = kcbDanhsachBenhnhan.GioiTinh;
					}
					this.objPhanbuonggiuong = ReadOnlyRecord<NoitruPhanbuonggiuong>.FetchByID(this.objLuotkham.IdRavien);
					this.dtNgayvao.Value = this.objPhanbuonggiuong.NgayVaokhoa;
					if (this.objPhanbuonggiuong != null)
					{
						this.txtPatientDept_ID.Text = Utility.sDbnull(this.objPhanbuonggiuong.Id);
						num = this.objPhanbuonggiuong.IdBuong;
						NoitruDmucBuong noitruDmucBuong = ReadOnlyRecord<NoitruDmucBuong>.FetchByID((num != null) ? new int?((int)num.GetValueOrDefault()) : null);
						if (noitruDmucBuong != null)
						{
							this.txtSoPhong.Text = Utility.sDbnull(noitruDmucBuong.TenBuong);
							this.txtSoPhong.Tag = Utility.sDbnull(this.objPhanbuonggiuong.IdBuong);
						}
						num = this.objPhanbuonggiuong.IdGiuong;
						NoitruDmucGiuongbenh noitruDmucGiuongbenh = ReadOnlyRecord<NoitruDmucGiuongbenh>.FetchByID((num != null) ? new int?((int)num.GetValueOrDefault()) : null);
						if (noitruDmucGiuongbenh != null)
						{
							this.txtSoGiuong.Text = Utility.sDbnull(noitruDmucGiuongbenh.TenGiuong);
							this.txtSoGiuong.Tag = Utility.sDbnull(this.objPhanbuonggiuong.IdGiuong);
						}
					}
				}
			}
			this.ModifyCommand();
		}

		// Token: 0x06001506 RID: 5382 RVA: 0x00299FEC File Offset: 0x002981EC
		private void cmdSave_Click(object sender, EventArgs e)
		{
			if (this.IsValidData())
			{
				this.PerformAction();
				this.ModifyCommand();
			}
		}

		// Token: 0x06001507 RID: 5383 RVA: 0x0029A014 File Offset: 0x00298214
		private bool IsValidData()
		{
			this.objLuotkham = Utility.getKcbLuotkham(this.objLuotkham.MaLuotkham);
			bool result;
			if (this.objLuotkham == null)
			{
				Utility.ShowMsg("Không lấy được dữ liệu lượt khám của bệnh nhân. Đề nghị bạn kiểm tra lại");
				result = false;
			}
			else if (this.objLuotkham.TrangthaiNoitru == 0)
			{
				Utility.ShowMsg("Bệnh nhân chưa nhập viện nội trú nên bạn không thể chuyển khoa. Đề nghị bạn kiểm tra lại");
				result = false;
			}
			else if (this.objLuotkham.TrangthaiNoitru == 4)
			{
				Utility.ShowMsg("Bệnh nhân đã được xác nhận dữ liệu thanh toán nội trú nên bạn không thể chuyển khoa");
				result = false;
			}
			else if (this.objLuotkham.TrangthaiNoitru == 5)
			{
				Utility.ShowMsg("Bệnh nhân đã được duyệt thanh toán nội trú nên bạn không thể chuyển khoa");
				result = false;
			}
			else if (Utility.Byte2Bool(this.objLuotkham.TthaiThanhtoannoitru) || this.objLuotkham.TrangthaiNoitru == 6)
			{
				Utility.ShowMsg("Bệnh nhân đã được thanh toán nội trú nên bạn không thể  chuyển khoa");
				result = false;
			}
			else if (Utility.Int32Dbnull(this.txtKhoanoitru.MyID, -1) == -1)
			{
				Utility.ShowMsg("Bạn phải chọn khoa nội trú chuyển đến", "Thông báo", MessageBoxIcon.Exclamation);
				this.txtKhoanoitru.Focus();
				result = false;
			}
			else if (Utility.Int32Dbnull(Utility.DecimaltoDbnull(this.txtSoluong.Text)) != THU_VIEN_CHUNG.Songay(this.dtNgayvao.Value, this.dtNgayChuyen.Value))
			{
				if (!Utility.AcceptQuestion(string.Format("Bạn có chắc chắn số ngày nằm viện trước khi chuyển là {0} thay vì {1}(Hệ thống tự động tính toán) hay không?", this.txtSoluong.Text, THU_VIEN_CHUNG.Songay(this.dtNgayvao.Value, this.dtNgayChuyen.Value).ToString()), "Cảnh báo", true))
				{
					this.txtSoluong.Focus();
				}
				this.txtSoluong.SelectAll();
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06001508 RID: 5384 RVA: 0x0029A1FC File Offset: 0x002983FC
		private void PerformAction()
		{
			NoitruPhanbuonggiuong noitruPhanbuonggiuong = ReadOnlyRecord<NoitruPhanbuonggiuong>.FetchByID(Utility.Int32Dbnull(this.txtPatientDept_ID.Text));
			if (noitruPhanbuonggiuong != null)
			{
				if (Utility.AcceptQuestion(string.Format("Bạn có chắc chắn muốn chuyển khoa điều trị từ {0} đến {1} hay không?", this.txtDepartmentName.Text, this.txtKhoanoitru.Text), "Thông báo", true))
				{
					DateTime ngayChuyenKhoa = new DateTime(this.dtNgayChuyen.Value.Year, this.dtNgayChuyen.Value.Month, this.dtNgayChuyen.Value.Day, Utility.Int32Dbnull(this.txtGio.Text), Utility.Int32Dbnull(this.txtPhut.Text), 0);
					noitruPhanbuonggiuong.SoLuong = new decimal?(Utility.Int32Dbnull(Utility.DecimaltoDbnull(this.txtSoluong.Text)));
					noitruPhanbuonggiuong.SoluongGio = new int?(Utility.Int32Dbnull(Utility.DecimaltoDbnull(this.txtTotalHour.Text)));
					noitruPhanbuonggiuong.CachtinhSoluong = new byte?(this.chkAutoCal.Checked ? 0 : 1);
					ActionResult actionResult = new noitru_nhapvien().ChuyenKhoaDieuTri(noitruPhanbuonggiuong, this.objLuotkham, ngayChuyenKhoa, Utility.Int16Dbnull(this.txtKhoanoitru.MyID, -1), -1, -1);
					ActionResult actionResult2 = actionResult;
					if (actionResult2 != ActionResult.Error)
					{
						if (actionResult2 == ActionResult.Success)
						{
							this.txtPatientDept_ID.Text = Utility.sDbnull(noitruPhanbuonggiuong.Id);
							Utility.SetMsg(this.lblMsg, "Bạn chuyển phòng thành công", true);
							if (this.b_CallParent)
							{
								this.b_Cancel = false;
								base.Close();
							}
						}
					}
					else
					{
						Utility.ShowMsg("Lỗi trong quá trình chuyển khoa", "Thông báo", MessageBoxIcon.Hand);
					}
				}
			}
		}

		// Token: 0x06001509 RID: 5385 RVA: 0x0029A3D4 File Offset: 0x002985D4
		private void cboKhoaChuyenDen_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasLoaded)
			{
				this.m_dtPhong = THU_VIEN_CHUNG.NoitruTimkiembuongTheokhoa(Utility.Int32Dbnull(this.txtKhoanoitru.MyID));
			}
		}

		// Token: 0x0600150A RID: 5386 RVA: 0x0029A40C File Offset: 0x0029860C
		private void frm_ChuyenKhoa_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.S && e.Control)
			{
				this.cmdSave.PerformClick();
			}
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
			if (e.KeyCode == Keys.Return)
			{
				SendKeys.Send("{TAB}");
			}
			if (e.KeyCode == Keys.F2)
			{
				this.txtMaLanKham.Focus();
				this.txtMaLanKham.SelectAll();
			}
			if (e.KeyCode == Keys.F3)
			{
				this.ShowPatientList();
			}
		}

		// Token: 0x0600150B RID: 5387 RVA: 0x0029A4BF File Offset: 0x002986BF
		private void ModifyCommand()
		{
			this.cmdSave.Enabled = !string.IsNullOrEmpty(this.txtMaLanKham.Text);
		}

		// Token: 0x0600150C RID: 5388 RVA: 0x0029A4E1 File Offset: 0x002986E1
		private void txtMaLanKham_TextChanged(object sender, EventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x0600150D RID: 5389 RVA: 0x0029A4EC File Offset: 0x002986EC
		private void dtNgayChuyen_ValueChanged(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(this.txtGio.Text))
			{
				this.txtGio.Text = Utility.sDbnull(this.dtNgayChuyen.Value.Hour);
			}
			if (string.IsNullOrEmpty(this.txtPhut.Text))
			{
				this.txtPhut.Text = Utility.sDbnull(this.dtNgayChuyen.Value.Minute);
			}
			this.txtTotalHour.Text = Math.Ceiling((this.dtNgayChuyen.Value - this.dtNgayvao.Value).TotalHours).ToString();
			if (this.chkAutoCal.Checked)
			{
				this.txtSoluong.Text = THU_VIEN_CHUNG.Songay(this.dtNgayvao.Value, this.dtNgayChuyen.Value).ToString();
			}
		}

		// Token: 0x0600150E RID: 5390 RVA: 0x0029A5FC File Offset: 0x002987FC
		private void dtNgayChuyen_TextChanged(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(this.txtGio.Text))
			{
				this.txtGio.Text = Utility.sDbnull(this.dtNgayChuyen.Value.Hour);
			}
			if (string.IsNullOrEmpty(this.txtPhut.Text))
			{
				this.txtPhut.Text = Utility.sDbnull(this.dtNgayChuyen.Value.Minute);
			}
			this.txtTotalHour.Text = Math.Ceiling((this.dtNgayChuyen.Value - this.dtNgayvao.Value).TotalHours).ToString();
			if (this.chkAutoCal.Checked)
			{
				this.txtSoluong.Text = THU_VIEN_CHUNG.Songay(this.dtNgayvao.Value, this.dtNgayChuyen.Value).ToString();
			}
		}

		// Token: 0x0600150F RID: 5391 RVA: 0x0029A70C File Offset: 0x0029890C
		private void cmdConfig_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x040023B6 RID: 9142
		public int IDBuonggiuong = -1;

		// Token: 0x040023B7 RID: 9143
		public bool b_CallParent;

		// Token: 0x040023B8 RID: 9144
		public bool b_Cancel = true;

		// Token: 0x040023B9 RID: 9145
		public bool b_HasValue;

		// Token: 0x040023BA RID: 9146
		private bool m_blnHasLoaded;

		// Token: 0x040023BB RID: 9147
		public GridEX grdList;

		// Token: 0x040023BC RID: 9148
		private DataTable m_dtGiuong = new DataTable();

		// Token: 0x040023BD RID: 9149
		private DataTable m_dtKhoaNoItru = new DataTable();

		// Token: 0x040023BE RID: 9150
		private DataTable m_dtPhong = new DataTable();

		// Token: 0x040023BF RID: 9151
		private NoitruPhanbuonggiuong objPhanbuonggiuong;

		// Token: 0x040023C0 RID: 9152
		private KcbLuotkham objLuotkham;

		// Token: 0x040023C1 RID: 9153
		public DataTable p_DanhSachPhanBuongGiuong = new DataTable();
	}
}
