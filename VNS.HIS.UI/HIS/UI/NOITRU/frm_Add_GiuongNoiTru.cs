using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using MaskedTextBox;
using SubSonic;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.DANHMUC;
using VNS.Libs;

namespace VNS.HIS.UI.NOITRU
{
	// Token: 0x020000DA RID: 218
	public partial class frm_Add_GiuongNoiTru : Form
	{
		// Token: 0x0600144E RID: 5198 RVA: 0x002893E0 File Offset: 0x002875E0
		public frm_Add_GiuongNoiTru()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.txtGiaBHYT.TabStop = (this.txtGiakhac.TabStop = !this.chkChungGia.Checked);
			this.InitEvents();
		}

		// Token: 0x0600144F RID: 5199 RVA: 0x00289494 File Offset: 0x00287694
		private void InitEvents()
		{
			this.chkcodefrom.CheckedChanged += this.chkcodefrom_CheckedChanged;
			this.cmdSaoChep.LinkClicked += this.cmdSaoChep_LinkClicked;
			this.txtBuong._OnSelectionChanged += this.txtBuong__OnSelectionChanged;
			this.cboKhoaNoiTru.SelectedIndexChanged += this.cboKhoaNoiTru_SelectedIndexChanged;
			this.txtTEN.TextChanged += this.txtTEN_TextChanged;
			this.txtMa.TextChanged += this.txtMa_TextChanged;
			base.Load += this.frm_Add_DCHUNG_Load;
			this.cmdThemMoi.Click += this.cmdThemMoi_Click;
			base.KeyDown += this.frm_Add_DCHUNG_KeyDown;
			this.cmdSave.Click += this.cmdSave_Click;
			this.cmdExit.Click += this.cmdExit_Click;
			this.chkChungGia.CheckedChanged += this.chkChungGia_CheckedChanged;
			this.txtDongia.TextChanged += this.txtDongia_TextChanged;
			this.txtDonvitinh._OnShowData += this.txtDonvitinh__OnShowData;
		}

		// Token: 0x06001450 RID: 5200 RVA: 0x002895E8 File Offset: 0x002877E8
		private void txtDonvitinh__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtDonvitinh.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtDonvitinh.myCode;
				this.txtDonvitinh.Init();
				this.txtDonvitinh.SetCode(myCode);
				this.txtDonvitinh.Focus();
			}
		}

		// Token: 0x06001451 RID: 5201 RVA: 0x0028964B File Offset: 0x0028784B
		private void txtBuong__OnSelectionChanged()
		{
			this.SinhSTT();
		}

		// Token: 0x06001452 RID: 5202 RVA: 0x00289658 File Offset: 0x00287858
		private void txtDongia_TextChanged(object sender, EventArgs e)
		{
			if (this.chkChungGia.Checked)
			{
				this.txtGiaBHYT.Text = (this.txtGiakhac.Text = this.txtDongia.Text);
			}
		}

		// Token: 0x06001453 RID: 5203 RVA: 0x002896A0 File Offset: 0x002878A0
		private void chkChungGia_CheckedChanged(object sender, EventArgs e)
		{
			this.txtGiaBHYT.TabStop = (this.txtGiakhac.TabStop = !this.chkChungGia.Checked);
			if (this.chkChungGia.Checked)
			{
				this.txtGiaBHYT.Text = (this.txtGiakhac.Text = this.txtDongia.Text);
			}
		}

		// Token: 0x06001454 RID: 5204 RVA: 0x00289710 File Offset: 0x00287910
		private void frm_Add_DCHUNG_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.Control && e.KeyCode == Keys.S)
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
			if (e.KeyCode == Keys.F5)
			{
				this.NhapLienTuc();
			}
		}

		// Token: 0x06001455 RID: 5205 RVA: 0x00289798 File Offset: 0x00287998
		private void frm_Add_DCHUNG_Load(object sender, EventArgs e)
		{
			this.InitData();
			if (this.m_enAct == action.Insert)
			{
				this.SinhSTT();
			}
			this.Getdata();
			this.txtMa.Focus();
			this.txtMa.SelectAll();
			this.bHasloaded = true;
		}

		// Token: 0x06001456 RID: 5206 RVA: 0x002897EC File Offset: 0x002879EC
		private void InitData()
		{
			this.m_dtKhoaNoiTru = THU_VIEN_CHUNG.Laydanhmuckhoa("NOI", 0);
			DataBinding.BindDataCombobox(this.cboKhoaNoiTru, this.m_dtKhoaNoiTru, DmucKhoaphong.Columns.IdKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "", true);
			this.txtDonvitinh.Init();
			DataTable dataTable = SPs.NoitruTimkiembuongTheokhoa(new int?(-1)).GetDataSet().Tables[0];
			this.txtBuong.Init(dataTable, new List<string>
			{
				NoitruDmucBuong.Columns.IdBuong,
				NoitruDmucBuong.Columns.MaBuong,
				NoitruDmucBuong.Columns.TenBuong
			});
		}

		// Token: 0x06001457 RID: 5207 RVA: 0x002898D8 File Offset: 0x00287AD8
		private void Getdata()
		{
			if (this.m_enAct == action.Update)
			{
				this.chkcodefrom.Enabled = false;
				this.chkAutoupdate.Visible = (this.lblSample.Visible = (this.lblSuffix.Visible = false));
				if (this.objBed != null)
				{
					this.txtID.Text = Utility.sDbnull(this.objBed.IdGiuong);
					this.txtMa.Text = this.objBed.MaGiuong;
					this.txtMaBHYT.Text = this.objBed.MaBhyt;
					this.txtTen_BHYT.Text = Utility.sDbnull(this.objBed.TenBhyt);
					this.txt_Mo_Ta.Text = Utility.sDbnull(this.objBed.MotaThem);
					this.txt_STT_HTHI.Text = Utility.sDbnull(this.objBed.SttHthi);
					this.txtTEN.Text = Utility.sDbnull(this.objBed.TenGiuong);
					this.txtSuChua.Text = Utility.sDbnull(this.objBed.SonguoiToida);
					this.txtDongia.Text = Utility.sDbnull(this.objBed.GiaDichvu);
					this.txtGiaBHYT.Text = Utility.sDbnull(this.objBed.GiaBhyt);
					this.txtGiakhac.Text = Utility.sDbnull(this.objBed.GiaKhac);
					this.txtPTDT.Text = Utility.sDbnull(this.objBed.PhuthuDungtuyen);
					this.txtPTTT.Text = Utility.sDbnull(this.objBed.PhuthuTraituyen);
					this.chktutuc.Checked = Utility.Byte2Bool(this.objBed.TthaiTunguyen);
					this.chkTrangThai.Checked = (Utility.Int32Dbnull(this.objBed.TrangThai) == 1);
					if (Utility.Int32Dbnull(this.objBed.IdKhoanoitru) > 0)
					{
						this.cboKhoaNoiTru.SelectedIndex = Utility.GetSelectedIndex(this.cboKhoaNoiTru, this.objBed.IdKhoanoitru.ToString());
					}
					this.txtBuong.SetId(Utility.Int32Dbnull(this.objBed.IdBuong, 0));
					this.txtDonvitinh.SetCode(this.objBed.MaDonvitinh);
				}
			}
			this.m_dtQuanHe = SPs.NoitruLaydulieuqheDoituongBuonggiuong(new int?(Utility.Int32Dbnull(this.txtID.Text))).GetDataSet().Tables[0];
			Utility.SetDataSourceForDataGridEx(this.grdQuanheGiuong, this.m_dtQuanHe, false, true, "1=1", "");
			NoitruQheDoituongBuonggiuongCollection source = new Select().From(NoitruQheDoituongBuonggiuong.Schema).Where(NoitruQheDoituongBuonggiuong.Columns.IdGiuong).IsEqualTo(Utility.Int32Dbnull(this.objBed.IdGiuong)).ExecuteAsCollection<NoitruQheDoituongBuonggiuongCollection>();
			GridEXRow[] dataRows = this.grdQuanheGiuong.GetDataRows();
			for (int i = 0; i < dataRows.Length; i++)
			{
				GridEXRow gridExRow = dataRows[i];
				IEnumerable<NoitruQheDoituongBuonggiuong> source2 = from giuong in source.AsEnumerable<NoitruQheDoituongBuonggiuong>()
				where Utility.sDbnull(giuong.MaDoituongKcb) == Utility.sDbnull(gridExRow.Cells[NoitruQheDoituongBuonggiuong.Columns.MaDoituongKcb].Value)
				select giuong;
				if (source2.Any<NoitruQheDoituongBuonggiuong>())
				{
					gridExRow.IsChecked = true;
				}
				else
				{
					gridExRow.IsChecked = false;
				}
			}
			if (source.Count<NoitruQheDoituongBuonggiuong>() <= 0)
			{
				this.grdQuanheGiuong.GetCheckedRows();
			}
			this.chkApDungGia.Checked = (source.Count<NoitruQheDoituongBuonggiuong>() > 0);
		}

		// Token: 0x06001458 RID: 5208 RVA: 0x00289CEC File Offset: 0x00287EEC
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001459 RID: 5209 RVA: 0x00289CF8 File Offset: 0x00287EF8
		private void cmdSave_Click(object sender, EventArgs e)
		{
			if (this.IsValidData())
			{
				this.PerformAction();
			}
		}

		// Token: 0x0600145A RID: 5210 RVA: 0x00289D1C File Offset: 0x00287F1C
		private bool IsValidData()
		{
			Utility.SetMsg(this.lblMsg, "", true);
			bool result;
			if (string.IsNullOrEmpty(this.txtMa.Text))
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải nhập thông tin mã giường ", true);
				this.txtMa.Focus();
				result = false;
			}
			else
			{
				if (this.chkcodefrom.Checked)
				{
					if (Utility.DoTrim(this.txtCodefrom.Text) == "")
					{
						Utility.SetMsg(this.lblMsg, "Bạn phải nhập mã bắt đầu", true);
						this.txtCodefrom.Focus();
						this.txtCodefrom.SelectAll();
						return false;
					}
					if (Utility.DecimaltoDbnull(this.txtCodefrom.Text, 0) <= 0m)
					{
						Utility.SetMsg(this.lblMsg, "Hậu tố mã phòng bắt đầu phải >0", true);
						this.txtCodefrom.Focus();
						this.txtCodefrom.SelectAll();
						return false;
					}
					if (Utility.DoTrim(this.txtCode2.Text) == "")
					{
						Utility.SetMsg(this.lblMsg, "Bạn phải nhập mã kết thúc", true);
						this.txtCode2.Focus();
						this.txtCode2.SelectAll();
						return false;
					}
					if (Utility.DecimaltoDbnull(this.txtCodefrom.Text, 0) > Utility.DecimaltoDbnull(this.txtCode2.Text, 0))
					{
						Utility.SetMsg(this.lblMsg, "Hậu tố mã phòng bắt đầu < mã phòng đến", true);
						this.txtCode2.Focus();
						this.txtCode2.SelectAll();
						return false;
					}
				}
				if (string.IsNullOrEmpty(this.txtTEN.Text))
				{
					Utility.SetMsg(this.lblMsg, "Bạn phải nhập thông tin tên giường ", true);
					this.txtTEN.Focus();
					result = false;
				}
				else if (Utility.Int32Dbnull(this.txtSuChua.Text) <= 0)
				{
					Utility.SetMsg(this.lblMsg, "Sức chứa không được <=0 ", true);
					this.txtSuChua.Focus();
					result = false;
				}
				else
				{
					DmucKhoaphong dmucKhoaphong = ReadOnlyRecord<DmucKhoaphong>.FetchByID(Utility.Int32Dbnull(this.cboKhoaNoiTru.SelectedValue));
					if (dmucKhoaphong == null)
					{
						Utility.SetMsg(this.lblMsg, "Bạn chọn khoa nội trú ", true);
						this.cboKhoaNoiTru.Focus();
						result = false;
					}
					else if (Utility.Int32Dbnull(this.txtBuong.MyID) <= 0)
					{
						Utility.SetMsg(this.lblMsg, "Bạn cần chọn phòng nội trú(Có thể nhấn phím cách để hiện thị các buồng thuộc phòng nội trú đang chọn)", true);
						this.txtBuong.Focus();
						result = false;
					}
					else if (Utility.DecimaltoDbnull(this.txtDongia.Text, 0) < 0m)
					{
						Utility.SetMsg(this.lblMsg, "Giá áp dụng cho đối tượng Dịch vụ phải >=0.", true);
						this.txtDongia.Focus();
						result = false;
					}
					else if (Utility.DecimaltoDbnull(this.txtGiaBHYT.Text, 0) < 0m)
					{
						Utility.SetMsg(this.lblMsg, "Giá áp dụng cho đối tượng BHYT phải >=0.", true);
						this.txtGiaBHYT.Focus();
						result = false;
					}
					else if (Utility.DecimaltoDbnull(this.txtGiakhac.Text, 0) < 0m)
					{
						Utility.SetMsg(this.lblMsg, "Giá áp dụng cho đối tượng khác phải >=0.", true);
						this.txtGiakhac.Focus();
						result = false;
					}
					else if (Utility.DecimaltoDbnull(this.txtPTDT.Text, 0) < 0m)
					{
						Utility.SetMsg(this.lblMsg, "Giá phụ thu đúng tuyến áp dụng cho đối tượng BHYT phải >=0.", true);
						this.txtPTDT.Focus();
						result = false;
					}
					else if (Utility.DecimaltoDbnull(this.txtPTTT.Text, 0) < 0m)
					{
						Utility.SetMsg(this.lblMsg, "Giá phụ thu trái tuyến áp dụng cho đối tượng BHYT phải >=0.", true);
						this.txtPTTT.Focus();
						result = false;
					}
					else
					{
						if (this.m_enAct == action.Insert)
						{
							if (!this.chkcodefrom.Checked)
							{
								SqlQuery sqlQuery = new Select().From(NoitruDmucGiuongbenh.Schema).Where(NoitruDmucGiuongbenh.Columns.IdBuong).IsEqualTo(Utility.sDbnull(this.txtBuong.MyID, ""));
								sqlQuery.And(NoitruDmucGiuongbenh.Columns.MaGiuong).IsEqualTo(Utility.sDbnull(this.txtMa.Text));
								if (sqlQuery.GetRecordCount() > 0)
								{
									Utility.ShowMsg("Mã giường đã tồn tại. Đề nghị bạn nhập mã khác", "Thông báo", MessageBoxIcon.Exclamation);
									this.txtMa.Focus();
									return false;
								}
								sqlQuery = new Select().From(NoitruDmucGiuongbenh.Schema).Where(NoitruDmucGiuongbenh.Columns.IdBuong).IsEqualTo(Utility.sDbnull(this.txtBuong.MyID, ""));
								sqlQuery.And(NoitruDmucGiuongbenh.Columns.TenGiuong).IsEqualTo(Utility.sDbnull(this.txtTEN.Text));
								if (sqlQuery.GetRecordCount() > 0)
								{
									Utility.ShowMsg("Tên giường đã tồn tại. Đề nghị bạn nhập tên khác", "Thông báo", MessageBoxIcon.Exclamation);
									this.txtTEN.Focus();
									return false;
								}
							}
						}
						else
						{
							SqlQuery sqlQuery = new Select().From(NoitruDmucGiuongbenh.Schema).Where(NoitruDmucGiuongbenh.Columns.IdBuong).IsEqualTo(Utility.sDbnull(this.txtBuong.MyID, "")).And(NoitruDmucGiuongbenh.Columns.MaGiuong).IsEqualTo(Utility.sDbnull(this.txtMa.Text)).And(NoitruDmucGiuongbenh.Columns.IdGiuong).IsNotEqualTo(Utility.Int32Dbnull(this.txtID.Text));
							if (sqlQuery.GetRecordCount() > 0)
							{
								Utility.ShowMsg("Mã giường đã tồn tại. Đề nghị bạn nhập mã khác", "Thông báo", MessageBoxIcon.Exclamation);
								this.txtMa.Focus();
								return false;
							}
							sqlQuery = new Select().From(NoitruDmucGiuongbenh.Schema).Where(NoitruDmucGiuongbenh.Columns.IdBuong).IsEqualTo(Utility.sDbnull(this.txtBuong.MyID, "")).And(NoitruDmucGiuongbenh.Columns.TenGiuong).IsEqualTo(Utility.sDbnull(this.txtTEN.Text)).And(NoitruDmucGiuongbenh.Columns.IdGiuong).IsNotEqualTo(Utility.Int32Dbnull(this.txtID.Text));
							if (sqlQuery.GetRecordCount() > 0)
							{
								Utility.ShowMsg("Tên giường đã tồn tại. Đề nghị bạn nhập tên khác", "Thông báo", MessageBoxIcon.Exclamation);
								this.txtTEN.Focus();
								return false;
							}
						}
						result = true;
					}
				}
			}
			return result;
		}

		// Token: 0x0600145B RID: 5211 RVA: 0x0028A420 File Offset: 0x00288620
		private void PerformAction()
		{
			switch (this.m_enAct)
			{
			case action.Insert:
				if (this.chkcodefrom.Checked)
				{
					this.MultiInsertData();
				}
				else
				{
					this.InsertData();
				}
				break;
			case action.Update:
				this.UpdateData();
				break;
			}
			this.b_Cancel = true;
		}

		// Token: 0x0600145C RID: 5212 RVA: 0x0028A47C File Offset: 0x0028867C
		private NoitruDmucGiuongbenh createBed()
		{
			NoitruDmucGiuongbenh noitruDmucGiuongbenh = new NoitruDmucGiuongbenh();
			noitruDmucGiuongbenh.IsNew = true;
			if (this.m_enAct == action.Update)
			{
				noitruDmucGiuongbenh = ReadOnlyRecord<NoitruDmucGiuongbenh>.FetchByID((int)Utility.Int16Dbnull(this.txtID.Text));
				noitruDmucGiuongbenh.MarkOld();
				noitruDmucGiuongbenh.IsNew = false;
			}
			noitruDmucGiuongbenh.IdKhoanoitru = Utility.Int16Dbnull(this.cboKhoaNoiTru.SelectedValue);
			noitruDmucGiuongbenh.IdBuong = Utility.Int16Dbnull(this.txtBuong.MyID);
			noitruDmucGiuongbenh.MotaThem = Utility.sDbnull(this.txt_Mo_Ta.Text);
			noitruDmucGiuongbenh.SonguoiToida = Utility.Int16Dbnull(this.txtSuChua.Value);
			noitruDmucGiuongbenh.SttHthi = new short?(Utility.Int16Dbnull(this.txt_STT_HTHI.Value));
			noitruDmucGiuongbenh.MaGiuong = Utility.sDbnull(this.txtMa.Text);
			noitruDmucGiuongbenh.MaBhyt = Utility.sDbnull(this.txtMaBHYT.Text);
			noitruDmucGiuongbenh.TenGiuong = Utility.sDbnull(this.txtTEN.Text);
			noitruDmucGiuongbenh.TenBhyt = Utility.sDbnull(this.txtTen_BHYT.Text);
			noitruDmucGiuongbenh.MaDonvitinh = this.txtDonvitinh.myCode;
			noitruDmucGiuongbenh.TthaiTunguyen = new byte?(Utility.Bool2byte(this.chktutuc.Checked));
			noitruDmucGiuongbenh.GiaDichvu = Utility.DecimaltoDbnull(this.txtDongia.Text, 0);
			noitruDmucGiuongbenh.GiaBhyt = new decimal?(Utility.DecimaltoDbnull(this.txtGiaBHYT.Text, 0));
			noitruDmucGiuongbenh.GiaKhac = new decimal?(Utility.DecimaltoDbnull(this.txtGiakhac.Text, 0));
			noitruDmucGiuongbenh.PhuthuDungtuyen = new decimal?(Utility.DecimaltoDbnull(this.txtPTDT.Text, 0));
			noitruDmucGiuongbenh.PhuthuTraituyen = new decimal?(Utility.DecimaltoDbnull(this.txtPTTT.Text, 0));
			noitruDmucGiuongbenh.TrangThai = new byte?(this.chkTrangThai.Checked ? 1 : 0);
			return noitruDmucGiuongbenh;
		}

		// Token: 0x0600145D RID: 5213 RVA: 0x0028A6A4 File Offset: 0x002888A4
		private void MultiInsertData()
		{
			try
			{
				short num = Utility.Int16Dbnull(this.txt_STT_HTHI.Text);
				int i = Utility.Int32Dbnull(Utility.DecimaltoDbnull(this.txtCodefrom.Text), 0);
				while (i <= Utility.Int32Dbnull(Utility.DecimaltoDbnull(this.txtCode2.Text), 0))
				{
					NoitruDmucGiuongbenh noitruDmucGiuongbenh = new NoitruDmucGiuongbenh();
					noitruDmucGiuongbenh.IdKhoanoitru = Utility.Int16Dbnull(this.cboKhoaNoiTru.SelectedValue);
					noitruDmucGiuongbenh.IdBuong = Utility.Int16Dbnull(this.txtBuong.MyID);
					noitruDmucGiuongbenh.MotaThem = Utility.sDbnull(this.txt_Mo_Ta.Text);
					noitruDmucGiuongbenh.SonguoiToida = Utility.Int16Dbnull(this.txtSuChua.Value);
					noitruDmucGiuongbenh.SttHthi = new short?(Utility.Int16Dbnull(this.txt_STT_HTHI.Value));
					noitruDmucGiuongbenh.MaGiuong = Utility.sDbnull(this.txtMa.Text) + i.ToString();
					noitruDmucGiuongbenh.MaBhyt = Utility.sDbnull(this.txtMaBHYT.Text) + i.ToString();
					noitruDmucGiuongbenh.TenGiuong = Utility.sDbnull(this.txtTEN.Text) + " " + i.ToString();
					noitruDmucGiuongbenh.TenBhyt = Utility.sDbnull(this.txtTEN.Text) + " " + i.ToString();
					noitruDmucGiuongbenh.MaDonvitinh = this.txtDonvitinh.myCode;
					noitruDmucGiuongbenh.TthaiTunguyen = new byte?(Utility.Bool2byte(this.chktutuc.Checked));
					noitruDmucGiuongbenh.GiaDichvu = Utility.DecimaltoDbnull(this.txtDongia.Text, 0);
					noitruDmucGiuongbenh.GiaBhyt = new decimal?(Utility.DecimaltoDbnull(this.txtGiaBHYT.Text, 0));
					noitruDmucGiuongbenh.GiaKhac = new decimal?(Utility.DecimaltoDbnull(this.txtGiakhac.Text, 0));
					noitruDmucGiuongbenh.PhuthuDungtuyen = new decimal?(Utility.DecimaltoDbnull(this.txtPTDT.Text, 0));
					noitruDmucGiuongbenh.PhuthuTraituyen = new decimal?(Utility.DecimaltoDbnull(this.txtPTTT.Text, 0));
					noitruDmucGiuongbenh.TrangThai = new byte?(this.chkTrangThai.Checked ? 1 : 0);
					NoitruDmucGiuongbenh noitruDmucGiuongbenh2 = new Select().From(NoitruDmucGiuongbenh.Schema).Where(NoitruDmucGiuongbenh.Columns.MaGiuong).IsEqualTo(noitruDmucGiuongbenh.MaGiuong).And(NoitruDmucGiuongbenh.Columns.IdKhoanoitru).IsEqualTo(noitruDmucGiuongbenh.IdKhoanoitru).And(NoitruDmucGiuongbenh.Columns.IdBuong).IsEqualTo(noitruDmucGiuongbenh.IdBuong).ExecuteSingle<NoitruDmucGiuongbenh>();
					if (noitruDmucGiuongbenh2 == null)
					{
						num += 1;
						noitruDmucGiuongbenh.IsNew = true;
						goto IL_2FF;
					}
					if (this.chkAutoupdate.Checked)
					{
						noitruDmucGiuongbenh.IdGiuong = noitruDmucGiuongbenh2.IdGiuong;
						noitruDmucGiuongbenh.MarkOld();
						noitruDmucGiuongbenh.IsNew = false;
						goto IL_2FF;
					}
					IL_581:
					i++;
					continue;
					IL_2FF:
					noitruDmucGiuongbenh.SttHthi = new short?(num);
					noitruDmucGiuongbenh.Save();
					if (noitruDmucGiuongbenh != null)
					{
						if (this.chkApDungGia.Checked)
						{
							new Delete().From(NoitruQheDoituongBuonggiuong.Schema).Where(NoitruQheDoituongBuonggiuong.Columns.IdGiuong).IsEqualTo(Utility.Int32Dbnull(this.txtID.Text)).Execute();
							foreach (GridEXRow gridEXRow in this.grdQuanheGiuong.GetCheckedRows())
							{
								NoitruQheDoituongBuonggiuong noitruQheDoituongBuonggiuong = new NoitruQheDoituongBuonggiuong();
								noitruQheDoituongBuonggiuong.DonGia = ((noitruQheDoituongBuonggiuong.MaDoituongKcb == "DV") ? Utility.DecimaltoDbnull(gridEXRow.Cells[NoitruQheDoituongBuonggiuong.Columns.DonGia].Value, noitruDmucGiuongbenh.GiaDichvu) : ((noitruQheDoituongBuonggiuong.MaDoituongKcb == "BHYT") ? Utility.DecimaltoDbnull(gridEXRow.Cells[NoitruQheDoituongBuonggiuong.Columns.DonGia].Value, noitruDmucGiuongbenh.GiaBhyt) : Utility.DecimaltoDbnull(gridEXRow.Cells[NoitruQheDoituongBuonggiuong.Columns.DonGia].Value, noitruDmucGiuongbenh.GiaKhac)));
								noitruQheDoituongBuonggiuong.PhuthuDungtuyen = Utility.DecimaltoDbnull(gridEXRow.Cells[NoitruQheDoituongBuonggiuong.Columns.PhuthuDungtuyen].Value, 0);
								noitruQheDoituongBuonggiuong.PhuthuTraituyen = new decimal?(Utility.DecimaltoDbnull(gridEXRow.Cells[NoitruQheDoituongBuonggiuong.Columns.PhuthuTraituyen].Value, 0));
								noitruQheDoituongBuonggiuong.MaDoituongKcb = Utility.sDbnull(gridEXRow.Cells[NoitruQheDoituongBuonggiuong.Columns.MaDoituongKcb].Value);
								SqlQuery sqlQuery = new Select().From(DmucDoituongkcb.Schema).Where(DmucDoituongkcb.Columns.MaDoituongKcb).IsEqualTo(noitruQheDoituongBuonggiuong.MaDoituongKcb);
								DmucDoituongkcb dmucDoituongkcb = sqlQuery.ExecuteSingle<DmucDoituongkcb>();
								if (dmucDoituongkcb != null)
								{
									noitruQheDoituongBuonggiuong.IdLoaidoituongKcb = new int?(Utility.Int32Dbnull(dmucDoituongkcb.IdLoaidoituongKcb));
								}
								noitruQheDoituongBuonggiuong.KieuThue = "GIUONG";
								noitruQheDoituongBuonggiuong.IdBuong = (int)Utility.Int16Dbnull(this.txtBuong.MyID);
								noitruQheDoituongBuonggiuong.IdGiuong = (int)Utility.Int16Dbnull(noitruDmucGiuongbenh.IdGiuong, -1);
								noitruQheDoituongBuonggiuong.IsNew = true;
								noitruQheDoituongBuonggiuong.Save();
							}
						}
					}
					goto IL_581;
				}
				if (this.MyGetData != null)
				{
					this.MyGetData();
					Utility.GonewRowJanus(this.grdList, NoitruDmucGiuongbenh.Columns.IdGiuong, Utility.sDbnull(this.txtID.Text));
				}
				Utility.SetMsg(this.lblMsg, "Bạn thực hiện thêm mới thành công", true);
				if (this.chkthemmoilientuc.Checked)
				{
					this.ClearControl();
				}
				else
				{
					base.Close();
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x0600145E RID: 5214 RVA: 0x0028AD00 File Offset: 0x00288F00
		private void InsertData()
		{
			try
			{
				NoitruDmucGiuongbenh noitruDmucGiuongbenh = this.createBed();
				NoitruDmucGiuongbenh noitruDmucGiuongbenh2 = new Select().From(NoitruDmucGiuongbenh.Schema).Where(NoitruDmucGiuongbenh.Columns.MaGiuong).IsEqualTo(noitruDmucGiuongbenh.MaGiuong).And(NoitruDmucGiuongbenh.Columns.IdKhoanoitru).IsEqualTo(noitruDmucGiuongbenh.IdKhoanoitru).And(NoitruDmucGiuongbenh.Columns.IdBuong).IsEqualTo(noitruDmucGiuongbenh.IdBuong).ExecuteSingle<NoitruDmucGiuongbenh>();
				if (noitruDmucGiuongbenh2 != null)
				{
					if (this.chkAutoupdate.Checked)
					{
						noitruDmucGiuongbenh.IdGiuong = noitruDmucGiuongbenh2.IdGiuong;
						noitruDmucGiuongbenh.MarkOld();
						noitruDmucGiuongbenh.IsNew = false;
					}
				}
				else
				{
					noitruDmucGiuongbenh.IsNew = true;
				}
				noitruDmucGiuongbenh.Save();
				if (noitruDmucGiuongbenh != null)
				{
					if (this.MyGetData != null)
					{
						this.MyGetData();
						Utility.GonewRowJanus(this.grdList, NoitruDmucGiuongbenh.Columns.IdGiuong, Utility.sDbnull(this.txtID.Text));
					}
					if (this.chkApDungGia.Checked)
					{
						new Delete().From(NoitruQheDoituongBuonggiuong.Schema).Where(NoitruQheDoituongBuonggiuong.Columns.IdGiuong).IsEqualTo(Utility.Int32Dbnull(this.txtID.Text)).Execute();
						foreach (GridEXRow gridEXRow in this.grdQuanheGiuong.GetCheckedRows())
						{
							NoitruQheDoituongBuonggiuong noitruQheDoituongBuonggiuong = new NoitruQheDoituongBuonggiuong();
							noitruQheDoituongBuonggiuong.DonGia = ((noitruQheDoituongBuonggiuong.MaDoituongKcb == "DV") ? Utility.DecimaltoDbnull(gridEXRow.Cells[NoitruQheDoituongBuonggiuong.Columns.DonGia].Value, noitruDmucGiuongbenh.GiaDichvu) : ((noitruQheDoituongBuonggiuong.MaDoituongKcb == "BHYT") ? Utility.DecimaltoDbnull(gridEXRow.Cells[NoitruQheDoituongBuonggiuong.Columns.DonGia].Value, noitruDmucGiuongbenh.GiaBhyt) : Utility.DecimaltoDbnull(gridEXRow.Cells[NoitruQheDoituongBuonggiuong.Columns.DonGia].Value, noitruDmucGiuongbenh.GiaKhac)));
							noitruQheDoituongBuonggiuong.PhuthuDungtuyen = Utility.DecimaltoDbnull(gridEXRow.Cells[NoitruQheDoituongBuonggiuong.Columns.PhuthuDungtuyen].Value, 0);
							noitruQheDoituongBuonggiuong.PhuthuTraituyen = new decimal?(Utility.DecimaltoDbnull(gridEXRow.Cells[NoitruQheDoituongBuonggiuong.Columns.PhuthuTraituyen].Value, 0));
							noitruQheDoituongBuonggiuong.MaDoituongKcb = Utility.sDbnull(gridEXRow.Cells[NoitruQheDoituongBuonggiuong.Columns.MaDoituongKcb].Value);
							SqlQuery sqlQuery = new Select().From(DmucDoituongkcb.Schema).Where(DmucDoituongkcb.Columns.MaDoituongKcb).IsEqualTo(noitruQheDoituongBuonggiuong.MaDoituongKcb);
							DmucDoituongkcb dmucDoituongkcb = sqlQuery.ExecuteSingle<DmucDoituongkcb>();
							if (dmucDoituongkcb != null)
							{
								noitruQheDoituongBuonggiuong.IdLoaidoituongKcb = new int?(Utility.Int32Dbnull(dmucDoituongkcb.IdLoaidoituongKcb));
							}
							noitruQheDoituongBuonggiuong.KieuThue = "GIUONG";
							noitruQheDoituongBuonggiuong.IdBuong = (int)Utility.Int16Dbnull(this.txtBuong.MyID);
							noitruQheDoituongBuonggiuong.IdGiuong = (int)Utility.Int16Dbnull(noitruDmucGiuongbenh.IdGiuong, -1);
							noitruQheDoituongBuonggiuong.IsNew = true;
							noitruQheDoituongBuonggiuong.Save();
						}
					}
				}
				Utility.SetMsg(this.lblMsg, "Bạn thực hiện thêm mới thành công", true);
				if (this.chkthemmoilientuc.Checked)
				{
					this.ClearControl();
				}
				else
				{
					base.Close();
				}
			}
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x0600145F RID: 5215 RVA: 0x0028B0B8 File Offset: 0x002892B8
		private void UpdateData()
		{
			this.objBed = this.createBed();
			this.objBed.MarkOld();
			this.objBed.IsNew = false;
			this.objBed.Save();
			if (this.MyGetData != null)
			{
				this.MyGetData();
				Utility.GonewRowJanus(this.grdList, NoitruDmucGiuongbenh.Columns.IdGiuong, Utility.sDbnull(this.txtID.Text));
			}
			if (this.chkApDungGia.Checked)
			{
				new Delete().From(NoitruQheDoituongBuonggiuong.Schema).Where(NoitruQheDoituongBuonggiuong.Columns.IdGiuong).IsEqualTo(Utility.Int32Dbnull(this.txtID.Text)).Execute();
				foreach (GridEXRow gridEXRow in this.grdQuanheGiuong.GetCheckedRows())
				{
					NoitruQheDoituongBuonggiuong noitruQheDoituongBuonggiuong = new NoitruQheDoituongBuonggiuong();
					noitruQheDoituongBuonggiuong.DonGia = ((noitruQheDoituongBuonggiuong.MaDoituongKcb == "DV") ? Utility.DecimaltoDbnull(gridEXRow.Cells[NoitruQheDoituongBuonggiuong.Columns.DonGia].Value, this.objBed.GiaDichvu) : ((noitruQheDoituongBuonggiuong.MaDoituongKcb == "BHYT") ? Utility.DecimaltoDbnull(gridEXRow.Cells[NoitruQheDoituongBuonggiuong.Columns.DonGia].Value, this.objBed.GiaBhyt) : Utility.DecimaltoDbnull(gridEXRow.Cells[NoitruQheDoituongBuonggiuong.Columns.DonGia].Value, this.objBed.GiaKhac)));
					noitruQheDoituongBuonggiuong.PhuthuDungtuyen = Utility.DecimaltoDbnull(gridEXRow.Cells[NoitruQheDoituongBuonggiuong.Columns.PhuthuDungtuyen].Value, 0);
					noitruQheDoituongBuonggiuong.PhuthuTraituyen = new decimal?(Utility.DecimaltoDbnull(gridEXRow.Cells[NoitruQheDoituongBuonggiuong.Columns.PhuthuTraituyen].Value, 0));
					noitruQheDoituongBuonggiuong.MaDoituongKcb = Utility.sDbnull(gridEXRow.Cells[NoitruQheDoituongBuonggiuong.Columns.MaDoituongKcb].Value);
					SqlQuery sqlQuery = new Select().From(DmucDoituongkcb.Schema).Where(DmucDoituongkcb.Columns.MaDoituongKcb).IsEqualTo(noitruQheDoituongBuonggiuong.MaDoituongKcb);
					DmucDoituongkcb dmucDoituongkcb = sqlQuery.ExecuteSingle<DmucDoituongkcb>();
					if (dmucDoituongkcb != null)
					{
						noitruQheDoituongBuonggiuong.IdLoaidoituongKcb = new int?(Utility.Int32Dbnull(dmucDoituongkcb.IdLoaidoituongKcb));
					}
					noitruQheDoituongBuonggiuong.KieuThue = "GIUONG";
					noitruQheDoituongBuonggiuong.IdBuong = (int)Utility.Int16Dbnull(this.txtBuong.MyID);
					noitruQheDoituongBuonggiuong.IdGiuong = (int)Utility.Int16Dbnull(this.objBed.IdGiuong, -1);
					noitruQheDoituongBuonggiuong.IsNew = true;
					noitruQheDoituongBuonggiuong.Save();
				}
			}
			Utility.SetMsg(this.lblMsg, "Bạn thực hiện sửa thông tin  thành công", true);
			if (this.chkthemmoilientuc.Checked)
			{
				this.ClearControl();
			}
			else
			{
				base.Close();
			}
		}

		// Token: 0x06001460 RID: 5216 RVA: 0x0028B3C5 File Offset: 0x002895C5
		private void txtTEN_TextChanged(object sender, EventArgs e)
		{
			this.txtTen_BHYT.Text = this.txtTEN.Text;
		}

		// Token: 0x06001461 RID: 5217 RVA: 0x0028B3DF File Offset: 0x002895DF
		private void txtMa_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06001462 RID: 5218 RVA: 0x0028B3E2 File Offset: 0x002895E2
		private void NhapLienTuc()
		{
			this.m_enAct = action.Insert;
			this.ClearControl();
			this.SinhSTT();
		}

		// Token: 0x06001463 RID: 5219 RVA: 0x0028B3FC File Offset: 0x002895FC
		private void SinhSTT()
		{
			if (this.m_enAct == action.Insert)
			{
				int num = Utility.Int32Dbnull(this._Query.AddWhere(NoitruDmucGiuongbenh.Columns.IdBuong, Comparison.Equals, Utility.Int32Dbnull(this.txtBuong.MyID)).GetMax(NoitruDmucBuong.Columns.SttHthi), 0);
				this.txt_STT_HTHI.Value = Utility.Int32Dbnull(num + 1);
			}
		}

		// Token: 0x06001464 RID: 5220 RVA: 0x0028B474 File Offset: 0x00289674
		private void ClearControl()
		{
			this.m_enAct = action.Insert;
			foreach (object obj in this.grpControl.Controls)
			{
				Control control = (Control)obj;
				if (control is EditBox)
				{
					control.Text = string.Empty;
				}
			}
			if (this.chkcodefrom.Checked)
			{
				this.txtCodefrom.Text = (Utility.Int32Dbnull(Utility.DecimaltoDbnull(this.txtCode2.Text)) + 1).ToString();
				this.txtCode2.Text = this.txtCodefrom.Text;
			}
			this.chkcodefrom.Checked = false;
			this.txtMa.Enabled = true;
			this.txtMa.Focus();
			this.txtID.Text = "Tự sinh";
		}

		// Token: 0x06001465 RID: 5221 RVA: 0x0028B590 File Offset: 0x00289790
		private void cboKhoaNoiTru_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.bHasloaded)
			{
				DataTable dataTable = SPs.NoitruTimkiembuongTheokhoa(new int?(Utility.Int32Dbnull(this.cboKhoaNoiTru.SelectedValue))).GetDataSet().Tables[0];
				this.txtBuong.Init(dataTable, new List<string>
				{
					NoitruDmucBuong.Columns.IdBuong,
					NoitruDmucBuong.Columns.MaBuong,
					NoitruDmucBuong.Columns.TenBuong
				});
				this.SinhSTT();
			}
		}

		// Token: 0x06001466 RID: 5222 RVA: 0x0028B617 File Offset: 0x00289817
		private void cboPhongNoiTru_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.SinhSTT();
		}

		// Token: 0x06001467 RID: 5223 RVA: 0x0028B624 File Offset: 0x00289824
		private void cmdThemMoi_Click(object sender, EventArgs e)
		{
			this.ClearControl();
			this.chkcodefrom.Enabled = true;
			this.chkAutoupdate.Visible = (this.lblSample.Visible = (this.lblSuffix.Visible = this.chkcodefrom.Enabled));
		}

		// Token: 0x06001468 RID: 5224 RVA: 0x0028B67B File Offset: 0x0028987B
		private void cmdSaoChep_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			this.txtTen_BHYT.Text = this.txtTEN.Text;
		}

		// Token: 0x06001469 RID: 5225 RVA: 0x0028B698 File Offset: 0x00289898
		private void chkcodefrom_CheckedChanged(object sender, EventArgs e)
		{
			this.txtCodefrom.Enabled = (this.txtCode2.Enabled = this.chkcodefrom.Checked);
			this.lblmatiento.Text = (this.chkcodefrom.Checked ? "Mã chung" : "Mã giường");
			this.lblSuffix.Visible = (this.lblSample.Visible = this.chkcodefrom.Checked);
		}

		// Token: 0x040022C6 RID: 8902
		private string sKieuDanhMuc = "LYDOTANG";

		// Token: 0x040022C7 RID: 8903
		public NoitruDmucGiuongbenh objBed;

		// Token: 0x040022C8 RID: 8904
		public frm_Add_GiuongNoiTru.timkiem MyGetData;

		// Token: 0x040022C9 RID: 8905
		public DataTable p_dtDataGiuong = new DataTable();

		// Token: 0x040022CA RID: 8906
		public action m_enAct = action.Insert;

		// Token: 0x040022CB RID: 8907
		public GridEX grdList;

		// Token: 0x040022CC RID: 8908
		public string Loai = "";

		// Token: 0x040022CD RID: 8909
		private DataTable m_dtQuanHe = new DataTable();

		// Token: 0x040022CE RID: 8910
		private DataTable m_dtKhoaNoiTru = new DataTable();

		// Token: 0x040022CF RID: 8911
		public bool b_Cancel = false;

		// Token: 0x040022D0 RID: 8912
		private Query _Query = NoitruDmucGiuongbenh.CreateQuery();

		// Token: 0x040022D1 RID: 8913
		private bool bHasloaded = false;

		// Token: 0x020000DB RID: 219
		// (Invoke) Token: 0x0600146D RID: 5229
		public delegate void timkiem();
	}
}
