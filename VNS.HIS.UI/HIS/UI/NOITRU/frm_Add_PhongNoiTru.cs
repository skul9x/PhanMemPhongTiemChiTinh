using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using MaskedTextBox;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.NOITRU
{
	// Token: 0x020000E0 RID: 224
	public partial class frm_Add_PhongNoiTru : Form
	{
		// Token: 0x060014C4 RID: 5316 RVA: 0x002946F0 File Offset: 0x002928F0
		public frm_Add_PhongNoiTru()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			base.KeyDown += this.frm_Add_DCHUNG_KeyDown;
			this.cmdSave.Click += this.cmdSave_Click;
			this.cmdExit.Click += this.cmdExit_Click;
			this.txtTEN.LostFocus += this.txtTEN_LostFocus;
		}

		// Token: 0x060014C5 RID: 5317 RVA: 0x002947C4 File Offset: 0x002929C4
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

		// Token: 0x060014C6 RID: 5318 RVA: 0x0029484C File Offset: 0x00292A4C
		private void frm_Add_DCHUNG_Load(object sender, EventArgs e)
		{
			try
			{
				this.InitData();
				if (this.m_enAct == action.Insert)
				{
					this.IntialDataControl();
				}
				this.bHasloaded = true;
				this.Getdata();
				this.txtMa.Focus();
				this.txtMa.SelectAll();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060014C7 RID: 5319 RVA: 0x002948BC File Offset: 0x00292ABC
		private void InitData()
		{
			this.m_dtKhoaNoiTru = THU_VIEN_CHUNG.Laydanhmuckhoa("NOI", 0);
			DataBinding.BindDataCombobox(this.cboKhoaNoiTru, this.m_dtKhoaNoiTru, DmucKhoaphong.Columns.IdKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "", true);
		}

		// Token: 0x060014C8 RID: 5320 RVA: 0x002948F4 File Offset: 0x00292AF4
		private void Getdata()
		{
			if (this.m_enAct == action.Update)
			{
				this.chkcodefrom.Enabled = false;
				this.lblSample.Visible = (this.lblSuffix.Visible = false);
				this.txtID.Text = this.objRoom.IdBuong.ToString();
				this.txtMa.Text = Utility.sDbnull(this.objRoom.MaBuong, "");
				this.txtTEN.Text = Utility.sDbnull(this.objRoom.TenBuong, "");
				this.txt_Mo_Ta.Text = Utility.sDbnull(this.objRoom.MotaThem, "");
				this.chkTrangThai.Checked = Utility.Byte2Bool(this.objRoom.TrangThai.Value);
				this.cboKhoaNoiTru.SelectedValue = this.objRoom.IdKhoanoitru.ToString();
				this.txt_STT_HTHI.Text = this.objRoom.SttHthi.ToString();
			}
		}

		// Token: 0x060014C9 RID: 5321 RVA: 0x00294A2B File Offset: 0x00292C2B
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060014CA RID: 5322 RVA: 0x00294A38 File Offset: 0x00292C38
		private void cmdSave_Click(object sender, EventArgs e)
		{
			if (this.InValiData())
			{
				this.PerformAction();
			}
		}

		// Token: 0x060014CB RID: 5323 RVA: 0x00294A5C File Offset: 0x00292C5C
		private bool InValiData()
		{
			bool result;
			if (string.IsNullOrEmpty(this.txtMa.Text))
			{
				Utility.SetMsg(this.lblMessage, "Bạn phải nhập thông tin mã phòng ", true);
				this.txtMa.Focus();
				result = false;
			}
			else
			{
				if (this.chkcodefrom.Checked)
				{
					if (Utility.DoTrim(this.txtCodefrom.Text) == "")
					{
						Utility.SetMsg(this.lblMessage, "Bạn phải nhập mã bắt đầu", true);
						this.txtCodefrom.Focus();
						this.txtCodefrom.SelectAll();
						return false;
					}
					if (Utility.DecimaltoDbnull(this.txtCodefrom.Text, 0) <= 0m)
					{
						Utility.SetMsg(this.lblMessage, "Hậu tố mã phòng bắt đầu phải >0", true);
						this.txtCodefrom.Focus();
						this.txtCodefrom.SelectAll();
						return false;
					}
					if (Utility.DoTrim(this.txtCode2.Text) == "")
					{
						Utility.SetMsg(this.lblMessage, "Bạn phải nhập mã kết thúc", true);
						this.txtCode2.Focus();
						this.txtCode2.SelectAll();
						return false;
					}
					if (Utility.DecimaltoDbnull(this.txtCodefrom.Text, 0) > Utility.DecimaltoDbnull(this.txtCode2.Text, 0))
					{
						Utility.SetMsg(this.lblMessage, "Hậu tố mã phòng bắt đầu < mã phòng đến", true);
						this.txtCode2.Focus();
						this.txtCode2.SelectAll();
						return false;
					}
				}
				if (string.IsNullOrEmpty(this.txtTEN.Text))
				{
					Utility.SetMsg(this.lblMessage, "Bạn phải nhập thông tin tên phòng ", true);
					this.txtTEN.Focus();
					result = false;
				}
				else if (this.cboKhoaNoiTru.SelectedIndex < 0)
				{
					Utility.SetMsg(this.lblMessage, "Bạn phải chọn khoa nội trú ", true);
					this.cboKhoaNoiTru.Focus();
					result = false;
				}
				else
				{
					DmucKhoaphong dmucKhoaphong = ReadOnlyRecord<DmucKhoaphong>.FetchByID(Utility.Int32Dbnull(this.cboKhoaNoiTru.SelectedValue));
					if (dmucKhoaphong == null)
					{
						Utility.SetMsg(this.lblMessage, "Bạn chọn khoa nội trú ", true);
						this.cboKhoaNoiTru.Focus();
						result = false;
					}
					else
					{
						if (this.m_enAct == action.Insert)
						{
							if (!this.chkcodefrom.Checked)
							{
								SqlQuery sqlQuery = new Select().From(NoitruDmucBuong.Schema).Where(NoitruDmucBuong.Columns.IdKhoanoitru).IsEqualTo(Utility.Int32Dbnull(this.cboKhoaNoiTru.SelectedValue, ""));
								sqlQuery.And(NoitruDmucBuong.Columns.MaBuong).IsEqualTo(Utility.sDbnull(this.txtMa.Text));
								if (sqlQuery.GetRecordCount() > 0)
								{
									Utility.ShowMsg("Mã buồng đã tồn tại. Đề nghị bạn nhập mã khác", "Thông báo", MessageBoxIcon.Exclamation);
									this.txtMa.Focus();
									return false;
								}
								sqlQuery = new Select().From(NoitruDmucBuong.Schema).Where(NoitruDmucBuong.Columns.IdKhoanoitru).IsEqualTo(Utility.Int32Dbnull(this.cboKhoaNoiTru.SelectedValue, ""));
								sqlQuery.And(NoitruDmucBuong.Columns.TenBuong).IsEqualTo(Utility.sDbnull(this.txtTEN.Text));
								if (sqlQuery.GetRecordCount() > 0)
								{
									Utility.ShowMsg("Tên buồng đã tồn tại. Đề nghị bạn nhập mã khác", "Thông báo", MessageBoxIcon.Exclamation);
									this.txtTEN.Focus();
									return false;
								}
							}
						}
						else
						{
							SqlQuery sqlQuery = new Select().From(NoitruDmucBuong.Schema).Where(NoitruDmucBuong.Columns.IdKhoanoitru).IsEqualTo(Utility.sDbnull(this.cboKhoaNoiTru.SelectedValue, ""));
							sqlQuery.And(NoitruDmucBuong.Columns.MaBuong).IsEqualTo(Utility.sDbnull(this.txtMa.Text)).And(NoitruDmucBuong.Columns.IdBuong).IsNotEqualTo(Utility.Int32Dbnull(this.txtID.Text));
							if (sqlQuery.GetRecordCount() > 0)
							{
								Utility.ShowMsg("Mã buồng đã tồn tại. Đề nghị bạn nhập mã khác", "Thông báo", MessageBoxIcon.Exclamation);
								this.txtMa.Focus();
								return false;
							}
							sqlQuery = new Select().From(NoitruDmucBuong.Schema).Where(NoitruDmucBuong.Columns.IdKhoanoitru).IsEqualTo(Utility.sDbnull(this.cboKhoaNoiTru.SelectedValue, ""));
							sqlQuery.And(NoitruDmucBuong.Columns.TenBuong).IsEqualTo(Utility.sDbnull(this.txtTEN.Text)).And(NoitruDmucBuong.Columns.IdBuong).IsNotEqualTo(Utility.Int32Dbnull(this.txtID.Text));
							if (sqlQuery.GetRecordCount() > 0)
							{
								Utility.ShowMsg("Tên buồng đã tồn tại. Đề nghị bạn nhập mã khác", "Thông báo", MessageBoxIcon.Exclamation);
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

		// Token: 0x060014CC RID: 5324 RVA: 0x00294F98 File Offset: 0x00293198
		private void PerformAction()
		{
			switch (this.m_enAct)
			{
			case action.Insert:
				if (this.chkcodefrom.Checked)
				{
					this.MultiInsert();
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

		// Token: 0x060014CD RID: 5325 RVA: 0x00294FF4 File Offset: 0x002931F4
		private void MultiInsert()
		{
			try
			{
				short num = Utility.Int16Dbnull(this.txt_STT_HTHI.Text);
				int i = Utility.Int32Dbnull(Utility.DecimaltoDbnull(this.txtCodefrom.Text), 0);
				while (i <= Utility.Int32Dbnull(Utility.DecimaltoDbnull(this.txtCode2.Text), 0))
				{
					this.objRoom = new NoitruDmucBuong();
					this.objRoom.IdBuong = -1;
					this.objRoom.IdBuong = Utility.Int16Dbnull(this.txtID.Text);
					this.objRoom.MaBuong = Utility.DoTrim(this.txtMa.Text) + i.ToString();
					this.objRoom.TenBuong = Utility.DoTrim(this.txtTEN.Text) + " " + i.ToString();
					this.objRoom.MotaThem = Utility.DoTrim(this.txt_Mo_Ta.Text);
					this.objRoom.TrangThai = new byte?(Utility.Bool2byte(this.chkTrangThai.Checked));
					this.objRoom.IdKhoanoitru = Utility.Int16Dbnull(this.cboKhoaNoiTru.SelectedValue);
					NoitruDmucBuong noitruDmucBuong = new Select().From(NoitruDmucBuong.Schema).Where(NoitruDmucBuong.Columns.MaBuong).IsEqualTo(this.objRoom.MaBuong).ExecuteSingle<NoitruDmucBuong>();
					if (noitruDmucBuong == null)
					{
						goto IL_1A0;
					}
					if (this.chkAutoupdate.Checked)
					{
						this.objRoom.IdBuong = noitruDmucBuong.IdBuong;
						this.objRoom.MarkOld();
						this.objRoom.IsNew = true;
						goto IL_1A0;
					}
					IL_268:
					i++;
					continue;
					IL_1A0:
					num += 1;
					this.objRoom.IsNew = true;
					this.objRoom.SttHthi = new short?(num);
					this.objRoom.Save();
					if (this.objRoom != null)
					{
						DataRow dataRow = this.p_dtDataPhong.NewRow();
						Utility.FromObjectToDatarow(this.objRoom, ref dataRow);
						dataRow["ten_khoanoitru"] = this.cboKhoaNoiTru.Text;
						this.p_dtDataPhong.Rows.Add(dataRow);
						if (this.MyGetData != null)
						{
							this.MyGetData();
						}
						Utility.GonewRowJanus(this.grdList, NoitruDmucBuong.Columns.IdBuong, Utility.sDbnull(this.txtID.Text));
					}
					goto IL_268;
				}
				Utility.SetMsg(this.lblMessage, "Bạn thực hiện thêm mới thành công", true);
				if (this.chkthemmoilientuc.Checked)
				{
					this.ClearControl();
				}
				else
				{
					base.Close();
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x060014CE RID: 5326 RVA: 0x00295300 File Offset: 0x00293500
		private void InsertData()
		{
			try
			{
				this.objRoom = new NoitruDmucBuong();
				this.objRoom.IdBuong = -1;
				this.objRoom.IdBuong = Utility.Int16Dbnull(this.txtID.Text);
				this.objRoom.MaBuong = Utility.DoTrim(this.txtMa.Text);
				this.objRoom.TenBuong = Utility.DoTrim(this.txtTEN.Text);
				this.objRoom.MotaThem = Utility.DoTrim(this.txt_Mo_Ta.Text);
				this.objRoom.TrangThai = new byte?(Utility.Bool2byte(this.chkTrangThai.Checked));
				this.objRoom.IdKhoanoitru = Utility.Int16Dbnull(this.cboKhoaNoiTru.SelectedValue);
				this.objRoom.SttHthi = new short?(Utility.Int16Dbnull(this.txt_STT_HTHI.Text));
				this.objRoom.IsNew = true;
				this.objRoom.Save();
				if (this.objRoom != null)
				{
					DataRow dataRow = this.p_dtDataPhong.NewRow();
					Utility.FromObjectToDatarow(this.objRoom, ref dataRow);
					dataRow["ten_khoanoitru"] = this.cboKhoaNoiTru.Text;
					this.p_dtDataPhong.Rows.Add(dataRow);
					if (this.MyGetData != null)
					{
						this.MyGetData();
					}
					Utility.GonewRowJanus(this.grdList, NoitruDmucBuong.Columns.IdBuong, Utility.sDbnull(this.txtID.Text));
				}
				Utility.SetMsg(this.lblMessage, "Bạn thực hiện thêm mới thành công", true);
				if (this.chkthemmoilientuc.Checked)
				{
					this.ClearControl();
				}
				else
				{
					base.Close();
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x060014CF RID: 5327 RVA: 0x00295500 File Offset: 0x00293700
		private void UpdateData()
		{
			try
			{
				this.objRoom = new NoitruDmucBuongController().FetchByID(this.txtID.Text)[0];
				this.objRoom.IdBuong = Utility.Int16Dbnull(this.txtID.Text);
				this.objRoom.MaBuong = this.txtMa.Text;
				this.objRoom.TenBuong = this.txtTEN.Text;
				this.txt_Mo_Ta.Text = this.objRoom.MotaThem;
				this.objRoom.TrangThai = new byte?(Utility.Bool2byte(this.chkTrangThai.Checked));
				this.objRoom.IdKhoanoitru = Utility.Int16Dbnull(this.cboKhoaNoiTru.SelectedValue);
				this.objRoom.SttHthi = new short?(Utility.Int16Dbnull(this.txt_STT_HTHI.Text));
				this.objRoom.MotaThem = Utility.DoTrim(this.txt_Mo_Ta.Text);
				this.objRoom.IsNew = false;
				this.objRoom.MarkOld();
				this.objRoom.Save();
				if (this.MyGetData != null)
				{
					DataRow dataRow = this.p_dtDataPhong.Select(NoitruDmucBuong.Columns.IdBuong + "=" + this.objRoom.IdBuong.ToString())[0];
					Utility.FromObjectToDatarow(this.objRoom, ref dataRow);
					dataRow["ten_khoanoitru"] = this.cboKhoaNoiTru.Text;
					this.p_dtDataPhong.AcceptChanges();
					this.MyGetData();
				}
				Utility.GonewRowJanus(this.grdList, NoitruDmucBuong.Columns.IdBuong, Utility.sDbnull(this.txtID.Text));
				if (this.chkthemmoilientuc.Checked)
				{
					this.ClearControl();
				}
				else
				{
					base.Close();
				}
				Utility.SetMsg(this.lblMessage, "Bạn thực hiện sửa thông tin  thành công", true);
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x060014D0 RID: 5328 RVA: 0x00295730 File Offset: 0x00293930
		private void txtTEN_LostFocus(object sender, EventArgs e)
		{
		}

		// Token: 0x060014D1 RID: 5329 RVA: 0x00295733 File Offset: 0x00293933
		private void txtTEN_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060014D2 RID: 5330 RVA: 0x00295736 File Offset: 0x00293936
		private void cboLoaiChung_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060014D3 RID: 5331 RVA: 0x00295739 File Offset: 0x00293939
		private void txtMa_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060014D4 RID: 5332 RVA: 0x0029573C File Offset: 0x0029393C
		private void NhapLienTuc()
		{
			this.m_enAct = action.Insert;
			this.ClearControl();
			this.IntialDataControl();
		}

		// Token: 0x060014D5 RID: 5333 RVA: 0x00295754 File Offset: 0x00293954
		private void IntialDataControl()
		{
			if (this.m_enAct == action.Insert)
			{
				int num = Utility.Int32Dbnull(this._Query.AddWhere(NoitruDmucBuong.Columns.IdKhoanoitru, Comparison.Equals, Utility.Int32Dbnull(this.cboKhoaNoiTru.SelectedValue)).GetMax(NoitruDmucBuong.Columns.SttHthi), 0);
				this.txt_STT_HTHI.Value = Utility.Int32Dbnull(num + 1);
				this.txtMa.Focus();
			}
		}

		// Token: 0x060014D6 RID: 5334 RVA: 0x002957D8 File Offset: 0x002939D8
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
			this.txtMa.Enabled = true;
			this.cboKhoaNoiTru.SelectedIndex = 0;
			this.txtMa.Focus();
		}

		// Token: 0x060014D7 RID: 5335 RVA: 0x00295888 File Offset: 0x00293A88
		private void cboKhoaNoiTru_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.bHasloaded)
			{
				this.IntialDataControl();
			}
		}

		// Token: 0x060014D8 RID: 5336 RVA: 0x002958AC File Offset: 0x00293AAC
		private void chkcodefrom_CheckedChanged(object sender, EventArgs e)
		{
			this.txtCodefrom.Enabled = (this.txtCode2.Enabled = this.chkcodefrom.Checked);
			this.lblmatiento.Text = (this.chkcodefrom.Checked ? "Mã chung" : "Mã buồng");
			this.lblSuffix.Visible = (this.lblSample.Visible = this.chkcodefrom.Checked);
		}

		// Token: 0x0400236A RID: 9066
		private string sKieuDanhMuc = "LYDOTANG";

		// Token: 0x0400236B RID: 9067
		public NoitruDmucBuong objRoom;

		// Token: 0x0400236C RID: 9068
		public frm_Add_PhongNoiTru.timkiem MyGetData;

		// Token: 0x0400236D RID: 9069
		public DataTable p_dtDataPhong = new DataTable();

		// Token: 0x0400236E RID: 9070
		public action m_enAct = action.Insert;

		// Token: 0x0400236F RID: 9071
		public GridEX grdList;

		// Token: 0x04002370 RID: 9072
		public string Loai = "";

		// Token: 0x04002371 RID: 9073
		private DataTable m_dtKhoaNoiTru = new DataTable();

		// Token: 0x04002372 RID: 9074
		public bool b_Cancel = false;

		// Token: 0x04002373 RID: 9075
		private Query _Query = NoitruDmucBuong.CreateQuery();

		// Token: 0x04002374 RID: 9076
		private bool bHasloaded = false;

		// Token: 0x020000E1 RID: 225
		// (Invoke) Token: 0x060014DC RID: 5340
		public delegate void timkiem();
	}
}
