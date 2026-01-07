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
using VNS.HIS.NGHIEPVU;
using VNS.HIS.UCs;
using VNS.Libs;

namespace VNS.HIS.UI.NOITRU
{
	// Token: 0x020000E7 RID: 231
	public partial class frm_phanbuonggiuong : Form
	{
		// Token: 0x06001630 RID: 5680 RVA: 0x002BEF18 File Offset: 0x002BD118
		public frm_phanbuonggiuong()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.InitEvents();
			this.dtNgayChuyen.Value = globalVariables.SysDate;
			this.lblGiaBG.Visible = (this.txtGia.Visible = (this.cboGia.Visible = (THU_VIEN_CHUNG.Laygiatrithamsohethong("NOITRU_APGIABUONGGIUONG_THEODANHMUCGIA", "0", false) == "0")));
		}

		// Token: 0x06001631 RID: 5681 RVA: 0x002BEFC8 File Offset: 0x002BD1C8
		private void InitEvents()
		{
			base.Load += this.frm_phanbuonggiuong_Load;
			base.KeyDown += this.frm_phanbuonggiuong_KeyDown;
			this.cmdExit.Click += this.cmdExit_Click;
			this.cmdSave.Click += this.cmdSave_Click;
			this.dtNgayChuyen.TextChanged += this.dtNgayChuyen_TextChanged;
			this.dtNgayChuyen.ValueChanged += this.dtNgayChuyen_ValueChanged;
			this.txtMaLanKham.KeyDown += this.txtMaLanKham_KeyDown;
			this.cmdChonBNmoi.Click += this.cmdChonBNmoi_Click;
			this.txtGia._OnSelectionChanged += this.txtGia__OnSelectionChanged;
			this.txtRoom_code._OnEnterMe += this.txtRoom_code__OnEnterMe;
			this.grdBuong.SelectionChanged += this.grdBuong_SelectionChanged;
			this.grdBuong.KeyDown += this.grdBuong_KeyDown;
			this.grdGiuong.KeyDown += this.grdGiuong_KeyDown;
			this.grdGiuong.SelectionChanged += this.grdGiuong_SelectionChanged;
			this.grdGiuong.MouseDoubleClick += this.grdGiuong_MouseDoubleClick;
			this.txtBedCode._OnEnterMe += this.txtBedCode__OnEnterMe;
		}

		// Token: 0x06001632 RID: 5682 RVA: 0x002BF14C File Offset: 0x002BD34C
		private void grdGiuong_SelectionChanged(object sender, EventArgs e)
		{
			if (Utility.isValidGrid(this.grdGiuong))
			{
				this.ChonGiuong();
			}
		}

		// Token: 0x06001633 RID: 5683 RVA: 0x002BF174 File Offset: 0x002BD374
		private void ChonGiuong()
		{
			string id = Utility.sDbnull(this.grdGiuong.GetValue(NoitruDmucGiuongbenh.Columns.IdGiuong), -1);
			this.txtBedCode.SetId(id);
		}

		// Token: 0x06001634 RID: 5684 RVA: 0x002BF1AB File Offset: 0x002BD3AB
		private void txtBedCode__OnEnterMe()
		{
			Utility.GotoNewRowJanus(this.grdGiuong, NoitruDmucGiuongbenh.Columns.IdGiuong, Utility.sDbnull(this.txtBedCode.MyID, ""));
		}

		// Token: 0x06001635 RID: 5685 RVA: 0x002BF1D4 File Offset: 0x002BD3D4
		private void txtRoom_code__OnEnterMe()
		{
			Utility.GotoNewRowJanus(this.grdBuong, NoitruDmucBuong.Columns.IdBuong, Utility.sDbnull(this.txtRoom_code.MyID, ""));
		}

		// Token: 0x06001636 RID: 5686 RVA: 0x002BF1FD File Offset: 0x002BD3FD
		private void grdGiuong_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			this.grdGiuong_KeyDown(sender, new KeyEventArgs(Keys.Return));
		}

		// Token: 0x06001637 RID: 5687 RVA: 0x002BF210 File Offset: 0x002BD410
		private void grdGiuong_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return && Utility.isValidGrid(this.grdGiuong))
			{
				this.cmdSave_Click(this.cmdSave, new EventArgs());
			}
		}

		// Token: 0x06001638 RID: 5688 RVA: 0x002BF254 File Offset: 0x002BD454
		private void grdBuong_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.txtBedCode.Focus();
				this.txtRoom_code.Text = Utility.sDbnull(this.grdBuong.GetValue(NoitruDmucBuong.Columns.TenBuong));
			}
		}

		// Token: 0x06001639 RID: 5689 RVA: 0x002BF2A4 File Offset: 0x002BD4A4
		private void grdBuong_SelectionChanged(object sender, EventArgs e)
		{
			if (Utility.isValidGrid(this.grdBuong))
			{
				this.ChonBuong();
			}
		}

		// Token: 0x0600163A RID: 5690 RVA: 0x002BF2CC File Offset: 0x002BD4CC
		private void ChonBuong()
		{
			string text = Utility.sDbnull(this.grdBuong.GetValue(NoitruDmucBuong.Columns.IdBuong), -1);
			this.txtRoom_code.SetId(text);
			this._mDtDatabed = THU_VIEN_CHUNG.NoitruTimkiemgiuongTheobuong(Utility.Int32Dbnull(this.txtDepartment_ID.Text), Utility.Int32Dbnull(text));
			Utility.SetDataSourceForDataGridEx_Basic(this.grdGiuong, this._mDtDatabed, true, true, "1=1", "isFull asc,dang_nam ASC,ten_giuong");
			string myCode = this.txtBedCode.MyCode;
			this.txtBedCode.Init(this._mDtDatabed, new List<string>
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

		// Token: 0x0600163B RID: 5691 RVA: 0x002BF403 File Offset: 0x002BD603
		private void txtGia__OnSelectionChanged()
		{
			this.cboGia.Text = this.txtGia.MyText;
		}

		// Token: 0x0600163C RID: 5692 RVA: 0x002BF41D File Offset: 0x002BD61D
		private void cmdChonBNmoi_Click(object sender, EventArgs e)
		{
			this.ClearControl();
			this.txtMaLanKham.Focus();
		}

		// Token: 0x0600163D RID: 5693 RVA: 0x002BF434 File Offset: 0x002BD634
		private void txtMaLanKham_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return && Utility.DoTrim(this.txtMaLanKham.Text) != "")
			{
				this.ObjPhanbuonggiuong = null;
				string text = Utility.AutoFullPatientCode(this.txtMaLanKham.Text);
				this.ClearControl();
				this.txtMaLanKham.Text = text;
				this.BindData();
			}
		}

		// Token: 0x0600163E RID: 5694 RVA: 0x002BF4A8 File Offset: 0x002BD6A8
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

		// Token: 0x0600163F RID: 5695 RVA: 0x002BF52C File Offset: 0x002BD72C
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
		}

		// Token: 0x06001640 RID: 5696 RVA: 0x002BF5C0 File Offset: 0x002BD7C0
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
		}

		// Token: 0x06001641 RID: 5697 RVA: 0x002BF652 File Offset: 0x002BD852
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001642 RID: 5698 RVA: 0x002BF65C File Offset: 0x002BD85C
		private void cmdSave_Click(object sender, EventArgs e)
		{
			if (this.IsValidData())
			{
				this.PerformAction();
			}
		}

		// Token: 0x06001643 RID: 5699 RVA: 0x002BF680 File Offset: 0x002BD880
		private void PerformAction()
		{
			DateTime dateTime = new DateTime(this.dtNgayChuyen.Value.Year, this.dtNgayChuyen.Value.Month, this.dtNgayChuyen.Value.Day, Utility.Int32Dbnull(this.txtGio.Text), Utility.Int32Dbnull(this.txtPhut.Text), 0);
			this._objPatientExam = new Select().From<KcbLuotkham>().Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(this.ObjPhanbuonggiuong.MaLuotkham).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(this.ObjPhanbuonggiuong.IdBenhnhan).ExecuteSingle<KcbLuotkham>();
			if (this._objPatientExam != null)
			{
				this.ObjPhanbuonggiuong.Id = (long)Utility.Int32Dbnull(this.txtPatientDept_ID.Text);
				this.ObjPhanbuonggiuong.NgayVaokhoa = dateTime;
				this.ObjPhanbuonggiuong.IdBuong = new short?(Utility.Int16Dbnull(this.grdBuong.GetValue(NoitruDmucBuong.Columns.IdBuong)));
				this.ObjPhanbuonggiuong.IdGiuong = new short?(Utility.Int16Dbnull(this.grdGiuong.GetValue(NoitruDmucGiuongbenh.Columns.IdGiuong)));
				this.ObjPhanbuonggiuong.IsGhepGiuong = new byte?(Utility.ByteDbnull(this.chkGhepgiuong.Checked));
				if (this.chkGhepgiuong.Checked)
				{
					this.ObjPhanbuonggiuong.SoLuongGhep = new decimal?(Utility.Int16Dbnull(this.txtsoluongghep.Text, 0));
				}
				this.ObjPhanbuonggiuong.IdGia = new int?(Utility.Int32Dbnull(this.txtGia.MyID, -1));
				ActionResult actionResult = new noitru_nhapvien().PhanGiuongDieuTri(this.ObjPhanbuonggiuong, this._objPatientExam, dateTime, Utility.Int16Dbnull(this.grdBuong.GetValue(NoitruDmucBuong.Columns.IdBuong)), Utility.Int16Dbnull(this.grdGiuong.GetValue(NoitruDmucGiuongbenh.Columns.IdGiuong)));
				ActionResult actionResult2 = actionResult;
				if (actionResult2 != ActionResult.Error)
				{
					if (actionResult2 == ActionResult.Success)
					{
						this.txtPatientDept_ID.Text = Utility.sDbnull(this.ObjPhanbuonggiuong.Id);
						Utility.SetMsg(this.lblMsg, "Bạn chuyển bênh nhân vào giường thành công", true);
						this.ProcessChuyenKhoa();
						this.BCancel = false;
						base.Close();
					}
				}
				else
				{
					Utility.ShowMsg("Lỗi trong quá trình phân buồng giường", "Thông báo", MessageBoxIcon.Hand);
				}
			}
		}

		// Token: 0x06001644 RID: 5700 RVA: 0x002BF900 File Offset: 0x002BDB00
		private bool IsValidData()
		{
			KcbLuotkham kcbLuotkham = Utility.getKcbLuotkham(this.ObjPhanbuonggiuong.IdBenhnhan, this.ObjPhanbuonggiuong.MaLuotkham);
			bool result;
			if (kcbLuotkham != null && kcbLuotkham.TrangthaiNoitru < 1)
			{
				Utility.ShowMsg("Bệnh nhân này chưa nhập viện nên không được phép phân buồng giường", "Thông báo", MessageBoxIcon.Exclamation);
				result = false;
			}
			else if (!Utility.isValidGrid(this.grdBuong))
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải chọn Buồng cần chuyển", true);
				this.txtRoom_code.Focus();
				this.txtRoom_code.SelectAll();
				result = false;
			}
			else if (!Utility.isValidGrid(this.grdGiuong))
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải chọn giường cần chuyển", true);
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
				DataTable dataTable = new noitru_nhapvien().NoitruKiemtraBuongGiuong((int)this.ObjPhanbuonggiuong.IdKhoanoitru, (int)Utility.Int16Dbnull(this.grdBuong.GetValue(NoitruDmucGiuongbenh.Columns.IdBuong)), (int)Utility.Int16Dbnull(this.grdGiuong.GetValue(NoitruDmucGiuongbenh.Columns.IdGiuong)));
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					Utility.SetMsg(this.lblMsg, string.Format("Giường này đang được nằm bởi bệnh nhân: {0}. Mời bạn chọn giường khác", Utility.sDbnull(dataTable.Rows[0][KcbDanhsachBenhnhan.Columns.TenBenhnhan])), true);
					this.txtBedCode.Focus();
					this.txtBedCode.SelectAll();
					result = false;
				}
				else
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06001645 RID: 5701 RVA: 0x002BFB30 File Offset: 0x002BDD30
		private void ProcessChuyenKhoa()
		{
			DataRow dataRow = (from khoa in this.PDanhSachPhanBuongGiuong.AsEnumerable()
			where Utility.Int32Dbnull(khoa[NoitruPhanbuonggiuong.Columns.Id]) == Utility.Int32Dbnull(Utility.Int32Dbnull(this.txtPatientDept_ID.Text))
			select khoa).FirstOrDefault<DataRow>();
			if (dataRow != null)
			{
				NoitruDmucBuong noitruDmucBuong = ReadOnlyRecord<NoitruDmucBuong>.FetchByID(Utility.Int32Dbnull(this.grdBuong.GetValue(NoitruDmucBuong.Columns.IdBuong)));
				if (noitruDmucBuong != null)
				{
					dataRow[NoitruDmucBuong.Columns.IdBuong] = Utility.Int32Dbnull(noitruDmucBuong.IdBuong, -1);
					dataRow[NoitruDmucBuong.Columns.TenBuong] = Utility.sDbnull(noitruDmucBuong.TenBuong);
				}
				NoitruDmucGiuongbenh noitruDmucGiuongbenh = ReadOnlyRecord<NoitruDmucGiuongbenh>.FetchByID(Utility.Int32Dbnull(this.grdGiuong.GetValue(NoitruDmucGiuongbenh.Columns.IdGiuong)));
				if (noitruDmucGiuongbenh != null)
				{
					dataRow[NoitruDmucGiuongbenh.Columns.IdGiuong] = Utility.Int32Dbnull(noitruDmucGiuongbenh.IdGiuong, -1);
					dataRow[NoitruDmucGiuongbenh.Columns.TenGiuong] = Utility.sDbnull(noitruDmucGiuongbenh.TenGiuong);
				}
				dataRow[NoitruPhanbuonggiuong.Columns.Id] = Utility.sDbnull(this.txtPatientDept_ID.Text);
				dataRow.AcceptChanges();
			}
		}

		// Token: 0x06001646 RID: 5702 RVA: 0x002BFC58 File Offset: 0x002BDE58
		private void BindData()
		{
			SqlQuery sqlQuery = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(this.txtMaLanKham.Text);
			if (sqlQuery.GetRecordCount() > 0)
			{
				this._objPatientExam = sqlQuery.ExecuteSingle<KcbLuotkham>();
				if (this._objPatientExam != null)
				{
					if (this.ObjPhanbuonggiuong == null)
					{
						this.ObjPhanbuonggiuong = ReadOnlyRecord<NoitruPhanbuonggiuong>.FetchByID(Utility.Int32Dbnull(this._objPatientExam.IdRavien, 0));
					}
					this.txtMaLanKham.Text = Utility.sDbnull(this._objPatientExam.MaLuotkham);
					this.txtSoBHYT.Text = string.Format("{0}-{1}{2}", Utility.sDbnull(this._objPatientExam.MatheBhyt), Utility.sDbnull(this._objPatientExam.MaNoicapBhyt), Utility.sDbnull(this._objPatientExam.MaKcbbd));
					this.txtphantramhuong.Text = Utility.sDbnull(this._objPatientExam.PtramBhyt);
					short? idKhoanoitru = this._objPatientExam.IdKhoanoitru;
					DmucKhoaphong dmucKhoaphong = ReadOnlyRecord<DmucKhoaphong>.FetchByID((idKhoanoitru != null) ? new int?((int)idKhoanoitru.GetValueOrDefault()) : null);
					if (dmucKhoaphong != null)
					{
						this.txtDepartment_ID.Text = Utility.sDbnull(dmucKhoaphong.IdKhoaphong);
						this.txtDepartmentName.Tag = Utility.sDbnull(dmucKhoaphong.IdKhoaphong);
						this.txtDepartmentName.Text = Utility.sDbnull(dmucKhoaphong.TenKhoaphong);
						this.txtKhoadieutri.Text = this.txtDepartmentName.Text;
					}
					KcbDanhsachBenhnhan kcbDanhsachBenhnhan = ReadOnlyRecord<KcbDanhsachBenhnhan>.FetchByID(this._objPatientExam.IdBenhnhan);
					if (kcbDanhsachBenhnhan != null)
					{
						this.txtPatient_Name.Text = Utility.sDbnull(kcbDanhsachBenhnhan.TenBenhnhan);
						this.txtPatient_ID.Text = Utility.sDbnull(this._objPatientExam.IdBenhnhan);
						this.txtNamSinh.Text = Utility.sDbnull(kcbDanhsachBenhnhan.NamSinh);
						this.txtTuoi.Text = Utility.sDbnull(DateTime.Now.Year - (int)kcbDanhsachBenhnhan.NamSinh);
						this.txtPatientSex.Text = kcbDanhsachBenhnhan.GioiTinh;
					}
					if (this.ObjPhanbuonggiuong != null)
					{
						this.txtPatientDept_ID.Text = Utility.sDbnull(this.ObjPhanbuonggiuong.Id);
						this.txtsoluongghep.Text = Utility.sDbnull(this.ObjPhanbuonggiuong.SoLuongGhep);
						this.chkGhepgiuong.Checked = Utility.Byte2Bool(this.ObjPhanbuonggiuong.IsGhepGiuong);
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
					this._mDtDataRoom = THU_VIEN_CHUNG.NoitruTimkiembuongTheokhoa(Utility.Int32Dbnull(this.txtDepartment_ID.Text));
					Utility.SetDataSourceForDataGridEx_Basic(this.grdBuong, this._mDtDataRoom, true, true, "1=1", "sluong_giuong_trong desc,ten_buong");
					this.txtRoom_code.Init(this._mDtDataRoom, new List<string>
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
					if (this._mDtDataRoom != null)
					{
						this._mDtDataRoom.Clear();
					}
					if (this._mDtDatabed != null && this._mDtDataRoom != null)
					{
						this._mDtDataRoom.Clear();
					}
					this.txtMaLanKham.Text = text;
					this.txtMaLanKham.SelectAll();
					this.txtMaLanKham.Focus();
				}
			}
		}

		// Token: 0x06001647 RID: 5703 RVA: 0x002C014C File Offset: 0x002BE34C
		private void frm_phanbuonggiuong_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.S && e.Control)
			{
				this.cmdSave.PerformClick();
			}
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
			if (e.KeyCode == Keys.F2)
			{
				this.txtRoom_code.Focus();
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

		// Token: 0x06001648 RID: 5704 RVA: 0x002C0244 File Offset: 0x002BE444
		private void ShowPatientList()
		{
			frm_TimKiem_BN frm_TimKiem_BN = new frm_TimKiem_BN();
			frm_TimKiem_BN.SearchByDate = false;
			frm_TimKiem_BN.txtPatientCode.Text = this.txtMaLanKham.Text;
			frm_TimKiem_BN.ShowDialog();
			if (!frm_TimKiem_BN.m_blnCancel)
			{
				this.txtMaLanKham.Text = Utility.sDbnull(frm_TimKiem_BN.MaLuotkham);
				this.txtMaLanKham_KeyDown(this.txtMaLanKham, new KeyEventArgs(Keys.Return));
			}
		}

		// Token: 0x06001649 RID: 5705 RVA: 0x002C02B8 File Offset: 0x002BE4B8
		private void frm_phanbuonggiuong_Load(object sender, EventArgs e)
		{
			if (this.ObjPhanbuonggiuong != null)
			{
				this.txtMaLanKham.Text = this.ObjPhanbuonggiuong.MaLuotkham;
				this.txtPatientDept_ID.Text = Utility.sDbnull(this.ObjPhanbuonggiuong.Id);
				this.txtDepartment_ID.Text = Utility.sDbnull(this.ObjPhanbuonggiuong.IdKhoanoitru);
				DmucKhoaphong dmucKhoaphong = ReadOnlyRecord<DmucKhoaphong>.FetchByID(Utility.Int32Dbnull(this.txtDepartment_ID.Text));
				if (dmucKhoaphong != null)
				{
					this.txtDepartmentName.Text = Utility.sDbnull(dmucKhoaphong.TenKhoaphong);
					this.txtDepartmentName.Tag = Utility.sDbnull(dmucKhoaphong.IdKhoaphong);
				}
				this.dtNgayChuyen.Value = globalVariables.SysDate;
				this.txtGio.Text = Utility.sDbnull(this.dtNgayChuyen.Value.Hour);
				this.txtPhut.Text = Utility.sDbnull(this.dtNgayChuyen.Value.Minute);
				this.BindData();
				this.txtRoom_code.Focus();
				this.txtRoom_code.SelectAll();
			}
		}

		// Token: 0x0600164A RID: 5706 RVA: 0x002C0408 File Offset: 0x002BE608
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

		// Token: 0x04002582 RID: 9602
		public bool BCancel = true;

		// Token: 0x04002583 RID: 9603
		private DataTable _mDtDataRoom = new DataTable();

		// Token: 0x04002584 RID: 9604
		private DataTable _mDtDatabed = new DataTable();

		// Token: 0x04002585 RID: 9605
		private KcbLuotkham _objPatientExam;

		// Token: 0x04002586 RID: 9606
		public NoitruPhanbuonggiuong ObjPhanbuonggiuong;

		// Token: 0x04002587 RID: 9607
		public DataTable PDanhSachPhanBuongGiuong = new DataTable();
	}
}
