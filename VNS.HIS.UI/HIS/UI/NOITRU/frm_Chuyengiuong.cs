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
using MaskedTextBox;
using NLog;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.NGHIEPVU;
using VNS.HIS.UCs;
using VNS.Libs;

namespace VNS.HIS.UI.NOITRU
{
	// Token: 0x020000E8 RID: 232
	public partial class frm_Chuyengiuong : Form
	{
		// Token: 0x0600164E RID: 5710 RVA: 0x002C37CC File Offset: 0x002C19CC
		public frm_Chuyengiuong()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.InitEvents();
			this.dtNgayChuyen.Value = globalVariables.SysDate;
			this.txtGio.Value = globalVariables.SysDate.Hour;
			this.txtPhut.Value = globalVariables.SysDate.Minute;
			this.txtDepartment_ID.Visible = globalVariables.IsAdmin;
			this.txtPatientDept_ID.Visible = globalVariables.IsAdmin;
			this.lblGiaBG.Visible = (this.txtGia.Visible = (this.cboGia.Visible = (THU_VIEN_CHUNG.Laygiatrithamsohethong("NOITRU_APGIABUONGGIUONG_THEODANHMUCGIA", "0", false) == "0")));
			this.txtHour2Cal.Text = THU_VIEN_CHUNG.Laygiatrithamsohethong("NOITRU_SOGIO_LAMTRONNGAY", "1", false);
			this.CauHinh();
		}

		// Token: 0x0600164F RID: 5711 RVA: 0x002C3910 File Offset: 0x002C1B10
		private void InitEvents()
		{
			base.Load += this.frm_Chuyengiuong_Load;
			base.KeyDown += this.frm_Chuyengiuong_KeyDown;
			this.cmdSave.Click += this.cmdSave_Click;
			this.txtDepartment_ID.TextChanged += this.txtDepartment_ID_TextChanged;
			this.txtMaLanKham.KeyDown += this.txtMaLanKham_KeyDown;
			this.cmdExit.Click += this.cmdExit_Click;
			this.dtNgayChuyen.ValueChanged += this.dtNgayChuyen_ValueChanged;
			this.dtNgayChuyen.TextChanged += this.dtNgayChuyen_TextChanged;
			this.dtNgayvao.ValueChanged += this.dtNgayvao_ValueChanged;
			this.chkAutoCal.CheckedChanged += this.chkAutoCal_CheckedChanged;
			this.txtGia._OnSelectionChanged += this.txtGia__OnSelectionChanged;
			this.txtRoom_code._OnEnterMe += this.txtRoom_code__OnEnterMe;
			this.grdBuong.SelectionChanged += this.grdBuong_SelectionChanged;
			this.grdBuong.KeyDown += this.grdBuong_KeyDown;
			this.grdGiuong.KeyDown += this.grdGiuong_KeyDown;
			this.grdGiuong.SelectionChanged += this.grdGiuong_SelectionChanged;
			this.grdGiuong.MouseDoubleClick += this.grdGiuong_MouseDoubleClick;
			this.txtBedCode._OnEnterMe += this.txtBedCode__OnEnterMe;
		}

		// Token: 0x06001650 RID: 5712 RVA: 0x002C3AC4 File Offset: 0x002C1CC4
		private void grdGiuong_SelectionChanged(object sender, EventArgs e)
		{
			if (this.AllowGridSelecttionChanged && Utility.isValidGrid(this.grdGiuong))
			{
				this.ChonGiuong();
			}
		}

		// Token: 0x06001651 RID: 5713 RVA: 0x002C3AF8 File Offset: 0x002C1CF8
		private void ChonGiuong()
		{
			string id = Utility.sDbnull(this.grdGiuong.GetValue(NoitruDmucGiuongbenh.Columns.IdGiuong), -1);
			this.txtBedCode.SetId(id);
		}

		// Token: 0x06001652 RID: 5714 RVA: 0x002C3B2F File Offset: 0x002C1D2F
		private void txtBedCode__OnEnterMe()
		{
			Utility.GotoNewRowJanus(this.grdGiuong, NoitruDmucGiuongbenh.Columns.IdGiuong, Utility.sDbnull(this.txtBedCode.MyID, ""));
		}

		// Token: 0x06001653 RID: 5715 RVA: 0x002C3B58 File Offset: 0x002C1D58
		private void txtRoom_code__OnEnterMe()
		{
			Utility.GotoNewRowJanus(this.grdBuong, NoitruDmucBuong.Columns.IdBuong, Utility.sDbnull(this.txtRoom_code.MyID, ""));
		}

		// Token: 0x06001654 RID: 5716 RVA: 0x002C3B81 File Offset: 0x002C1D81
		private void grdGiuong_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			this.grdGiuong_KeyDown(sender, new KeyEventArgs(Keys.Return));
		}

		// Token: 0x06001655 RID: 5717 RVA: 0x002C3B94 File Offset: 0x002C1D94
		private void grdGiuong_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return && Utility.isValidGrid(this.grdGiuong))
			{
				this.cmdSave_Click(this.cmdSave, new EventArgs());
			}
		}

		// Token: 0x06001656 RID: 5718 RVA: 0x002C3BD8 File Offset: 0x002C1DD8
		private void grdBuong_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.txtBedCode.Focus();
				this.txtRoom_code.Text = Utility.sDbnull(this.grdBuong.GetValue(NoitruDmucBuong.Columns.TenBuong));
			}
		}

		// Token: 0x06001657 RID: 5719 RVA: 0x002C3C28 File Offset: 0x002C1E28
		private void grdBuong_SelectionChanged(object sender, EventArgs e)
		{
			if (this.AllowGridSelecttionChanged && Utility.isValidGrid(this.grdBuong))
			{
				this.ChonBuong();
			}
		}

		// Token: 0x06001658 RID: 5720 RVA: 0x002C3C5C File Offset: 0x002C1E5C
		private void ChonBuong()
		{
			string text = Utility.sDbnull(this.grdBuong.GetValue(NoitruDmucBuong.Columns.IdBuong), -1);
			this.txtRoom_code.SetId(text);
			this.m_dtDatabed = THU_VIEN_CHUNG.NoitruTimkiemgiuongTheobuong(Utility.Int32Dbnull(this.txtDepartment_ID.Text), Utility.Int32Dbnull(text));
			Utility.SetDataSourceForDataGridEx_Basic(this.grdGiuong, this.m_dtDatabed, true, true, "1=1", "isFull asc,dang_nam ASC,ten_giuong");
			string myCode = this.txtBedCode.MyCode;
			this.txtBedCode.Init(this.m_dtDatabed, new List<string>
			{
				NoitruDmucGiuongbenh.Columns.IdGiuong,
				NoitruDmucGiuongbenh.Columns.MaGiuong,
				NoitruDmucGiuongbenh.Columns.TenGiuong
			});
			this.txtBedCode.SetCode(myCode);
			if (this.grdGiuong.DataSource != null)
			{
				this.grdGiuong.MoveFirst();
			}
			if (this.txtBedCode.MyCode == "-1")
			{
				string id = Utility.sDbnull(this.grdGiuong.GetValue(NoitruDmucGiuongbenh.Columns.IdGiuong), -1);
				this.txtBedCode.SetId(id);
			}
		}

		// Token: 0x06001659 RID: 5721 RVA: 0x002C3D93 File Offset: 0x002C1F93
		private void txtGia__OnSelectionChanged()
		{
			this.cboGia.Text = this.txtGia.MyText;
		}

		// Token: 0x0600165A RID: 5722 RVA: 0x002C3DB0 File Offset: 0x002C1FB0
		private void chkAutoCal_CheckedChanged(object sender, EventArgs e)
		{
			if (this.chkAutoCal.Checked)
			{
				this.txtSoluong.Text = THU_VIEN_CHUNG.Songay(this.dtNgayvao.Value, this.dtNgayChuyen.Value).ToString();
			}
		}

		// Token: 0x0600165B RID: 5723 RVA: 0x002C3E00 File Offset: 0x002C2000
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

		// Token: 0x0600165C RID: 5724 RVA: 0x002C3E94 File Offset: 0x002C2094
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

		// Token: 0x0600165D RID: 5725 RVA: 0x002C3FA4 File Offset: 0x002C21A4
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

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600165E RID: 5726 RVA: 0x002C40B8 File Offset: 0x002C22B8
		// (set) Token: 0x0600165F RID: 5727 RVA: 0x002C40CF File Offset: 0x002C22CF
		private string maluotkham { get; set; }

		// Token: 0x06001660 RID: 5728 RVA: 0x002C40D8 File Offset: 0x002C22D8
		private void CauHinh()
		{
		}

		// Token: 0x06001661 RID: 5729 RVA: 0x002C40DB File Offset: 0x002C22DB
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001662 RID: 5730 RVA: 0x002C40E8 File Offset: 0x002C22E8
		private void frm_Chuyengiuong_Load(object sender, EventArgs e)
		{
			if (this.b_CallParent)
			{
				this.LoadData();
				this.chkAutoCal_CheckedChanged(this.chkAutoCal, e);
				this.txtRoom_code.SelectAll();
				this.txtRoom_code.Focus();
			}
			this.txtTotalHour.Text = Math.Ceiling((this.dtNgayChuyen.Value - this.dtNgayvao.Value).TotalHours).ToString();
		}

		// Token: 0x06001663 RID: 5731 RVA: 0x002C4170 File Offset: 0x002C2370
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

		// Token: 0x06001664 RID: 5732 RVA: 0x002C41D4 File Offset: 0x002C23D4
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

		// Token: 0x06001665 RID: 5733 RVA: 0x002C4258 File Offset: 0x002C2458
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
						this.txtDepartment_ID.Text = Utility.sDbnull(dmucKhoaphong.IdKhoaphong);
						this.txtDepartmentName.Tag = Utility.sDbnull(dmucKhoaphong.IdKhoaphong);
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
					NoitruPhanbuonggiuong noitruPhanbuonggiuong = ReadOnlyRecord<NoitruPhanbuonggiuong>.FetchByID(this.IDBuonggiuong);
					if (noitruPhanbuonggiuong != null)
					{
						this.dtNgayvao.Value = noitruPhanbuonggiuong.NgayVaokhoa;
						this.txtPatientDept_ID.Text = Utility.sDbnull(noitruPhanbuonggiuong.Id);
						num = noitruPhanbuonggiuong.IdBuong;
						NoitruDmucBuong noitruDmucBuong = ReadOnlyRecord<NoitruDmucBuong>.FetchByID((num != null) ? new int?((int)num.GetValueOrDefault()) : null);
						if (noitruDmucBuong != null)
						{
							this.txtSoPhong.Text = Utility.sDbnull(noitruDmucBuong.TenBuong);
							this.txtSoPhong.Tag = Utility.sDbnull(noitruPhanbuonggiuong.IdBuong);
						}
						num = noitruPhanbuonggiuong.IdGiuong;
						NoitruDmucGiuongbenh noitruDmucGiuongbenh = ReadOnlyRecord<NoitruDmucGiuongbenh>.FetchByID((num != null) ? new int?((int)num.GetValueOrDefault()) : null);
						if (noitruDmucGiuongbenh != null)
						{
							this.txtSoGiuong.Text = Utility.sDbnull(noitruDmucGiuongbenh.TenGiuong);
							this.txtSoGiuong.Tag = Utility.sDbnull(noitruPhanbuonggiuong.IdGiuong);
						}
					}
					DataTable dataTable = new dmucgiagiuong_busrule().dsGetList("-1").Tables[0];
					dataTable.DefaultView.Sort = NoitruGiabuonggiuong.Columns.SttHthi + "," + NoitruGiabuonggiuong.Columns.TenGia;
					this.txtGia.Init(dataTable, new List<string>
					{
						NoitruGiabuonggiuong.Columns.IdGia,
						NoitruGiabuonggiuong.Columns.MaGia,
						NoitruGiabuonggiuong.Columns.TenGia
					});
					this.cboGia.DataSource = dataTable;
					this.cboGia.DataMember = NoitruGiabuonggiuong.Columns.IdGia;
					this.cboGia.ValueMember = NoitruGiabuonggiuong.Columns.IdGia;
					this.cboGia.DisplayMember = NoitruGiabuonggiuong.Columns.TenGia;
					this.m_dtDataRoom = THU_VIEN_CHUNG.NoitruTimkiembuongTheokhoa(Utility.Int32Dbnull(this.txtDepartment_ID.Text));
					Utility.SetDataSourceForDataGridEx_Basic(this.grdBuong, this.m_dtDataRoom, true, true, "1=1", "sluong_giuong_trong desc,ten_buong");
					this.txtRoom_code.Init(this.m_dtDataRoom, new List<string>
					{
						NoitruDmucBuong.Columns.IdBuong,
						NoitruDmucBuong.Columns.MaBuong,
						NoitruDmucBuong.Columns.TenBuong
					});
					if (this.grdBuong.DataSource != null)
					{
						this.grdBuong.MoveFirst();
					}
				}
				else
				{
					string text = this.txtMaLanKham.Text;
					this.ClearControl();
					if (this.m_dtDataRoom != null)
					{
						this.m_dtDataRoom.Clear();
					}
					if (this.m_dtDatabed != null)
					{
						this.m_dtDataRoom.Clear();
					}
					this.txtMaLanKham.Text = text;
					this.txtMaLanKham.SelectAll();
					this.txtMaLanKham.Focus();
				}
			}
		}

		// Token: 0x06001666 RID: 5734 RVA: 0x002C4764 File Offset: 0x002C2964
		private void txtMaLanKham_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return && Utility.DoTrim(this.txtMaLanKham.Text) != "")
			{
				string text = Utility.AutoFullPatientCode(this.txtMaLanKham.Text);
				this.ClearControl();
				this.txtMaLanKham.Text = text;
				this.BindData();
			}
		}

		// Token: 0x06001667 RID: 5735 RVA: 0x002C47D0 File Offset: 0x002C29D0
		private void LoadData()
		{
			this.maluotkham = Utility.AutoFullPatientCode(this.txtMaLanKham.Text);
			this.txtMaLanKham.Text = this.maluotkham;
			this.BindData();
			this.ModifyCommand();
			this.chkAutoCal_CheckedChanged(this.chkAutoCal, new EventArgs());
			this.txtTotalHour.Text = Math.Ceiling((this.dtNgayChuyen.Value - this.dtNgayvao.Value).TotalHours).ToString();
		}

		// Token: 0x06001668 RID: 5736 RVA: 0x002C4864 File Offset: 0x002C2A64
		private void cmdSave_Click(object sender, EventArgs e)
		{
			if (this.IsValidData())
			{
				this.PerformAction();
			}
		}

		// Token: 0x06001669 RID: 5737 RVA: 0x002C4888 File Offset: 0x002C2A88
		private bool IsValidData()
		{
			KcbLuotkham kcbLuotkham = Utility.getKcbLuotkham(Utility.Int64Dbnull(this.txtPatient_ID.Text), this.txtMaLanKham.Text);
			bool result;
			if (kcbLuotkham != null && kcbLuotkham.TrangthaiNoitru < 1)
			{
				Utility.ShowMsg("Bệnh nhân này chưa nhập viện nên không được phép phân buồng giường", "Thông báo", MessageBoxIcon.Exclamation);
				this.txtMaLanKham.Focus();
				this.txtMaLanKham.SelectAll();
				result = false;
			}
			else if (!Utility.isValidGrid(this.grdBuong))
			{
				Utility.ShowMsg("Bạn phải chọn Buồng cần chuyển", "Thông báo", MessageBoxIcon.Exclamation);
				this.txtRoom_code.Focus();
				this.txtRoom_code.SelectAll();
				result = false;
			}
			else if (!Utility.isValidGrid(this.grdGiuong))
			{
				Utility.ShowMsg("Bạn phải chọn giường cần chuyển", "Thông báo", MessageBoxIcon.Exclamation);
				this.txtBedCode.Focus();
				this.txtBedCode.SelectAll();
				result = false;
			}
			else if (this.lblGiaBG.Visible && Utility.Int32Dbnull(this.txtGia.MyID, -1) == -1)
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải chọn giá buồng giường", true);
				this.txtGia.Focus();
				this.txtGia.SelectAll();
				result = false;
			}
			else
			{
				DataTable dataTable = new noitru_nhapvien().NoitruKiemtraBuongGiuong((int)this.objLuotkham.IdKhoanoitru.Value, (int)Utility.Int16Dbnull(this.grdBuong.GetValue(NoitruDmucGiuongbenh.Columns.IdBuong)), (int)Utility.Int16Dbnull(this.grdGiuong.GetValue(NoitruDmucGiuongbenh.Columns.IdGiuong)));
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					Utility.SetMsg(this.lblMsg, string.Format("Giường này đang được nằm bởi bệnh nhân\n{0}\nMời bạn chọn giường khác", Utility.sDbnull(dataTable.Rows[0][KcbDanhsachBenhnhan.Columns.TenBenhnhan])), true);
					this.txtBedCode.Focus();
					this.txtBedCode.SelectAll();
				}
				if (Utility.Int32Dbnull(Utility.DecimaltoDbnull(this.txtSoluong.Text)) != THU_VIEN_CHUNG.Songay(this.dtNgayvao.Value, this.dtNgayChuyen.Value))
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
			}
			return result;
		}

		// Token: 0x0600166A RID: 5738 RVA: 0x002C4B3C File Offset: 0x002C2D3C
		private void PerformAction()
		{
			NoitruPhanbuonggiuong noitruPhanbuonggiuong = ReadOnlyRecord<NoitruPhanbuonggiuong>.FetchByID(Utility.Int32Dbnull(this.txtPatientDept_ID.Text));
			if (noitruPhanbuonggiuong != null)
			{
				if (Utility.AcceptQuestion("Bạn có muốn chuyển Buồng và giường không", "Thông báo", true))
				{
					DateTime ngayChuyenKhoa = new DateTime(this.dtNgayChuyen.Value.Year, this.dtNgayChuyen.Value.Month, this.dtNgayChuyen.Value.Day, Utility.Int32Dbnull(this.txtGio.Text), Utility.Int32Dbnull(this.txtPhut.Text), 0);
					noitruPhanbuonggiuong.SoLuong = new decimal?(Utility.DecimaltoDbnull(this.txtSoluong.Text));
					noitruPhanbuonggiuong.SoluongGio = new int?(Utility.Int32Dbnull(this.txtTotalHour.Text));
					noitruPhanbuonggiuong.CachtinhSoluong = new byte?(this.chkAutoCal.Checked ? 0 : 1);
					decimal soluongghep;
					if (this.chkGhepgiuong.Checked)
					{
						soluongghep = Utility.Int16Dbnull(this.txtsoluongghep.Text, 0);
					}
					else
					{
						soluongghep = 0m;
					}
					ActionResult actionResult = new noitru_nhapvien().ChuyenGiuongDieuTri(noitruPhanbuonggiuong, this.objLuotkham, ngayChuyenKhoa, Utility.Int16Dbnull(this.grdBuong.GetValue(NoitruDmucBuong.Columns.IdBuong)), Utility.Int16Dbnull(this.grdGiuong.GetValue(NoitruDmucGiuongbenh.Columns.IdGiuong)), Utility.Int32Dbnull(this.txtGia.MyID, -1), Utility.ByteDbnull(this.chkGhepgiuong.Checked), soluongghep);
					ActionResult actionResult2 = actionResult;
					if (actionResult2 != ActionResult.Error)
					{
						if (actionResult2 == ActionResult.Success)
						{
							this.txtPatientDept_ID.Text = Utility.sDbnull(noitruPhanbuonggiuong.Id);
							Utility.SetMsg(this.lblMsg, "Bạn chuyển Buồng thành công", true);
							if (this.b_CallParent)
							{
								this.ProcessChuyenKhoa();
								this.b_Cancel = false;
								base.Close();
							}
							else
							{
								this.ClearControl();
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

		// Token: 0x0600166B RID: 5739 RVA: 0x002C4DB0 File Offset: 0x002C2FB0
		private void ProcessChuyenKhoa()
		{
			DataRow dataRow = (from khoa in this.p_DanhSachPhanBuongGiuong.AsEnumerable()
			where Utility.Int32Dbnull(khoa[NoitruPhanbuonggiuong.Columns.Id]) == Utility.Int32Dbnull(this.IDBuonggiuong)
			select khoa).FirstOrDefault<DataRow>();
			if (dataRow != null)
			{
				NoitruDmucBuong noitruDmucBuong = ReadOnlyRecord<NoitruDmucBuong>.FetchByID(Utility.Int32Dbnull(Utility.Int32Dbnull(this.grdBuong.GetValue(NoitruDmucBuong.Columns.IdBuong))));
				if (noitruDmucBuong != null)
				{
					dataRow[NoitruDmucBuong.Columns.IdBuong] = Utility.Int32Dbnull(noitruDmucBuong.IdBuong, -1);
					dataRow[NoitruDmucBuong.Columns.TenBuong] = Utility.sDbnull(noitruDmucBuong.TenBuong);
				}
				NoitruDmucGiuongbenh noitruDmucGiuongbenh = ReadOnlyRecord<NoitruDmucGiuongbenh>.FetchByID(Utility.Int32Dbnull(Utility.Int32Dbnull(this.grdGiuong.GetValue(NoitruDmucGiuongbenh.Columns.IdGiuong))));
				if (noitruDmucGiuongbenh != null)
				{
					dataRow[NoitruDmucGiuongbenh.Columns.IdGiuong] = Utility.Int32Dbnull(noitruDmucGiuongbenh.IdGiuong, -1);
					dataRow[NoitruDmucGiuongbenh.Columns.TenGiuong] = Utility.sDbnull(noitruDmucGiuongbenh.TenGiuong);
				}
				dataRow[NoitruPhanbuonggiuong.Columns.Id] = Utility.sDbnull(this.txtPatientDept_ID.Text);
				dataRow.AcceptChanges();
			}
		}

		// Token: 0x0600166C RID: 5740 RVA: 0x002C4EEC File Offset: 0x002C30EC
		private void frm_Chuyengiuong_KeyDown(object sender, KeyEventArgs e)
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
			if (e.KeyCode == Keys.F5)
			{
				this.grdBuong_SelectionChanged(this.grdBuong, new EventArgs());
			}
		}

		// Token: 0x0600166D RID: 5741 RVA: 0x002C4FC8 File Offset: 0x002C31C8
		private void ModifyCommand()
		{
			this.cmdSave.Enabled = !string.IsNullOrEmpty(this.txtMaLanKham.Text);
			this.grpThongTinChuyenKhoa.Enabled = !string.IsNullOrEmpty(this.txtMaLanKham.Text);
		}

		// Token: 0x0600166E RID: 5742 RVA: 0x002C5014 File Offset: 0x002C3214
		private void cmdConfig_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600166F RID: 5743 RVA: 0x002C5017 File Offset: 0x002C3217
		private void lblMessage_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06001670 RID: 5744 RVA: 0x002C501A File Offset: 0x002C321A
		private void txtDepartment_ID_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06001671 RID: 5745 RVA: 0x002C5020 File Offset: 0x002C3220
		private void chkGhepgiuong_CheckedChanged(object sender, EventArgs e)
		{
			if (this.chkGhepgiuong.Checked)
			{
				this.lblsoluongghep.Visible = true;
				this.txtsoluongghep.Visible = true;
			}
			else
			{
				this.lblsoluongghep.Visible = false;
				this.txtsoluongghep.Visible = false;
			}
		}

		// Token: 0x06001672 RID: 5746 RVA: 0x002C507A File Offset: 0x002C327A
		private void cmdSave_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x040025C3 RID: 9667
		public int IDBuonggiuong = -1;

		// Token: 0x040025C4 RID: 9668
		public bool b_CallParent;

		// Token: 0x040025C5 RID: 9669
		public bool b_Cancel = true;

		// Token: 0x040025C6 RID: 9670
		public bool b_HasValue;

		// Token: 0x040025C7 RID: 9671
		public GridEX grdList;

		// Token: 0x040025C8 RID: 9672
		private DataTable m_dtDataRoom = new DataTable();

		// Token: 0x040025C9 RID: 9673
		private DataTable m_dtDatabed = new DataTable();

		// Token: 0x040025CA RID: 9674
		private KcbLuotkham objLuotkham;

		// Token: 0x040025CB RID: 9675
		public DataTable p_DanhSachPhanBuongGiuong = new DataTable();

		// Token: 0x040025CC RID: 9676
		private string rowFilter = "1=1";

		// Token: 0x040025CD RID: 9677
		private readonly Logger log;

		// Token: 0x040025CE RID: 9678
		private bool AllowGridSelecttionChanged = true;
	}
}
