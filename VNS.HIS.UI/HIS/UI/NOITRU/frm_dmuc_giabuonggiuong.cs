using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.Ribbon;
using Janus.Windows.UI;
using Janus.Windows.UI.Tab;
using MaskedTextBox;
using SubSonic;
using VNS.HIS.DAL;
using VNS.HIS.NGHIEPVU;
using VNS.Libs;

namespace VNS.HIS.UI.NOITRU
{
	// Token: 0x020000D3 RID: 211
	public partial class frm_dmuc_giabuonggiuong : Form
	{
		// Token: 0x06001307 RID: 4871 RVA: 0x0025F320 File Offset: 0x0025D520
		public frm_dmuc_giabuonggiuong()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.InitEvents();
		}

		// Token: 0x06001308 RID: 4872 RVA: 0x0025F3BC File Offset: 0x0025D5BC
		private void InitEvents()
		{
			try
			{
				base.Load += this.frm_dmuc_giabuonggiuong_Load;
				base.KeyDown += this.frm_dmuc_giabuonggiuong_KeyDown;
				this.grdList.SelectionChanged += this.grdList_SelectionChanged;
				this.grdList.KeyDown += this.grdList_KeyDown;
				this.cmdNew.Click += this.cmdNew_Click;
				this.cmdDelete.Click += this.cmdDelete_Click;
				this.cmdSave.Click += this.cmdSave_Click;
				this.cmdCancel.Click += this.cmdCancel_Click;
				this.cmdUpdate.Click += this.cmdUpdate_Click;
				this.txtSTT.KeyPress += this.txtSTT_KeyPress;
				this.mnuInsert.Click += this.mnuInsert_Click;
				this.mnuUpdate.Click += this.mnuUpdate_Click;
				this.mnuDelete.Click += this.mnuDelete_Click;
				this.mnuRefresh.Click += this.mnuRefresh_Click;
				this.chkChungGia.CheckedChanged += this.chkChungGia_CheckedChanged;
				this.txtGiaDV.TextChanged += this.txtGiaDV_TextChanged;
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06001309 RID: 4873 RVA: 0x0025F568 File Offset: 0x0025D768
		private void txtGiaDV_TextChanged(object sender, EventArgs e)
		{
			if (this.chkChungGia.Checked)
			{
				this.txtGiaBHYT.Text = (this.txtGiakhac.Text = this.txtGiaDV.Text);
			}
		}

		// Token: 0x0600130A RID: 4874 RVA: 0x0025F5B0 File Offset: 0x0025D7B0
		private void chkChungGia_CheckedChanged(object sender, EventArgs e)
		{
			this.txtGiaBHYT.TabStop = (this.txtGiakhac.TabStop = !this.chkChungGia.Checked);
			if (this.chkChungGia.Checked)
			{
				this.txtGiaBHYT.Text = (this.txtGiakhac.Text = this.txtGiaDV.Text);
			}
		}

		// Token: 0x0600130B RID: 4875 RVA: 0x0025F61F File Offset: 0x0025D81F
		private void mnuRefresh_Click(object sender, EventArgs e)
		{
			this.SearchData();
		}

		// Token: 0x0600130C RID: 4876 RVA: 0x0025F629 File Offset: 0x0025D829
		private void mnuDelete_Click(object sender, EventArgs e)
		{
			this.cmdDelete_Click(this.cmdDelete, e);
		}

		// Token: 0x0600130D RID: 4877 RVA: 0x0025F63A File Offset: 0x0025D83A
		private void mnuUpdate_Click(object sender, EventArgs e)
		{
			this.cmdUpdate_Click(this.cmdUpdate, e);
		}

		// Token: 0x0600130E RID: 4878 RVA: 0x0025F64B File Offset: 0x0025D84B
		private void mnuInsert_Click(object sender, EventArgs e)
		{
			this.cmdNew_Click(this.cmdNew, e);
		}

		// Token: 0x0600130F RID: 4879 RVA: 0x0025F65C File Offset: 0x0025D85C
		private void txtSTT_KeyPress(object sender, KeyPressEventArgs e)
		{
			Utility.OnlyDigit(e);
		}

		// Token: 0x06001310 RID: 4880 RVA: 0x0025F668 File Offset: 0x0025D868
		private void grdList_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Delete && Utility.isValidGrid(this.grdList))
			{
				this.cmdDelete_Click(this.cmdDelete, new EventArgs());
			}
		}

		// Token: 0x06001311 RID: 4881 RVA: 0x0025F6A8 File Offset: 0x0025D8A8
		private void InitData()
		{
			DataBinding.BindDataCombox(this.cbonhombaocao, THU_VIEN_CHUNG.LayDulieuDanhmucChung("NHOMBAOCAOCLS", true), DmucChung.Columns.Ma, DmucChung.Columns.Ten);
			if (this.m_blnIsLoadDataAfterLoadingForm)
			{
				this.SearchData();
			}
		}

		// Token: 0x06001312 RID: 4882 RVA: 0x0025F6EF File Offset: 0x0025D8EF
		private void BasicFlow()
		{
			this.InitUI();
			this.InitData();
		}

		// Token: 0x06001313 RID: 4883 RVA: 0x0025F700 File Offset: 0x0025D900
		private void InitUI()
		{
			try
			{
				this.EnableDataRegion(false);
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06001314 RID: 4884 RVA: 0x0025F730 File Offset: 0x0025D930
		private bool IsValidInputData()
		{
			bool result;
			try
			{
				Utility.SetMsg(this.lblMsg, "", false);
				if (this.txtMa.Text.Trim() == string.Empty)
				{
					Utility.SetMsg(this.lblMsg, "Bạn cần nhập mã giá", true);
					this.txtMa.Focus();
					result = false;
				}
				else if (this.txtTen.Text.Trim() == string.Empty)
				{
					Utility.SetMsg(this.lblMsg, "Bạn cần nhập tên giá", true);
					this.txtTen.Focus();
					result = false;
				}
				else if (this.txtSTT.Text.Trim() == string.Empty)
				{
					Utility.SetMsg(this.lblMsg, "Bạn cần nhập Số thứ tự hiển thị", true);
					this.txtSTT.Focus();
					result = false;
				}
				else if (!Utility.IsNumeric(this.txtSTT.Text.Trim()))
				{
					Utility.SetMsg(this.lblMsg, "Số thứ tự hiển thị phải là số", true);
					this.txtSTT.Focus();
					result = false;
				}
				else if (Utility.DecimaltoDbnull(this.txtGiaDV.Text, 0) < 0m)
				{
					Utility.SetMsg(this.lblMsg, "Giá áp dụng cho đối tượng Dịch vụ phải >=0.", true);
					this.txtGiaDV.Focus();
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
					result = true;
				}
			}
			catch (Exception ex)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06001315 RID: 4885 RVA: 0x0025FA10 File Offset: 0x0025DC10
		private void InsertDataTable()
		{
			try
			{
				if (this.m_dtData != null && this.m_dtData.Columns.Count > 0)
				{
					DataRow dataRow = this.m_dtData.NewRow();
					dataRow[NoitruGiabuonggiuong.Columns.IdGia] = Utility.Int32Dbnull(this.txtID.Text);
					dataRow[NoitruGiabuonggiuong.Columns.MaGia] = Utility.DoTrim(this.txtMa.Text);
					dataRow[NoitruGiabuonggiuong.Columns.TenGia] = Utility.DoTrim(this.txtTen.Text);
					dataRow[NoitruGiabuonggiuong.Columns.NhomBaocao] = this.cbonhombaocao.SelectedValue.ToString();
					dataRow["ten_nhom_baocao"] = ((this.cbonhombaocao.SelectedIndex == 0) ? "Chưa có" : this.cbonhombaocao.Text);
					dataRow[NoitruGiabuonggiuong.Columns.SttHthi] = Convert.ToInt16(this.txtSTT.Text);
					dataRow[NoitruGiabuonggiuong.Columns.GiaDichvu] = Utility.DecimaltoDbnull(this.txtGiaDV.Text, 0);
					dataRow[NoitruGiabuonggiuong.Columns.GiaBhyt] = Utility.DecimaltoDbnull(this.txtGiaBHYT.Text, 0);
					dataRow[NoitruGiabuonggiuong.Columns.GiaKhac] = Utility.DecimaltoDbnull(this.txtGiakhac.Text, 0);
					dataRow[NoitruGiabuonggiuong.Columns.PhuthuDungtuyen] = Utility.DecimaltoDbnull(this.txtPTDT.Text, 0);
					dataRow[NoitruGiabuonggiuong.Columns.PhuthuTraituyen] = Utility.DecimaltoDbnull(this.txtPTTT.Text, 0);
					dataRow[NoitruGiabuonggiuong.Columns.TrangThai] = (this.chkTrangthai.Checked ? 1 : 0);
					dataRow[NoitruGiabuonggiuong.Columns.NguoiTao] = globalVariables.UserName;
					dataRow[NoitruGiabuonggiuong.Columns.NgayTao] = globalVariables.SysDate;
					this.m_dtData.Rows.Add(dataRow);
					this.m_dtData.AcceptChanges();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi thêm dữ liệu vào lưới: \n" + ex.Message, "Thông báo lỗi");
			}
		}

		// Token: 0x06001316 RID: 4886 RVA: 0x0025FC84 File Offset: 0x0025DE84
		public void UpdateSTT(int STTMoi)
		{
			try
			{
				DataRow[] array = Utility.FetchAllsbyCondition(this.m_dtData, "STT_HTHI=" + STTMoi);
				if (array.Length > 0)
				{
					array[0]["STT_HTHI"] = this.m_intOldOrder;
					this.m_dtData.AcceptChanges();
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001317 RID: 4887 RVA: 0x0025FCFC File Offset: 0x0025DEFC
		private void UpdateDataTable()
		{
			try
			{
				DataRow dataRow = Utility.FetchOnebyCondition(this.m_dtData, NoitruGiabuonggiuong.Columns.IdGia + "=" + this.txtID.Text.ToString());
				if (dataRow != null)
				{
					dataRow[NoitruGiabuonggiuong.Columns.MaGia] = Utility.DoTrim(this.txtMa.Text);
					dataRow[NoitruGiabuonggiuong.Columns.TenGia] = Utility.DoTrim(this.txtTen.Text);
					dataRow[NoitruGiabuonggiuong.Columns.NhomBaocao] = this.cbonhombaocao.SelectedValue.ToString();
					dataRow["ten_nhom_baocao"] = ((this.cbonhombaocao.SelectedIndex == 0) ? "Chưa có" : this.cbonhombaocao.Text);
					dataRow[NoitruGiabuonggiuong.Columns.SttHthi] = Convert.ToInt16(this.txtSTT.Text);
					dataRow[NoitruGiabuonggiuong.Columns.GiaDichvu] = Utility.DecimaltoDbnull(this.txtGiaDV.Text, 0);
					dataRow[NoitruGiabuonggiuong.Columns.GiaBhyt] = Utility.DecimaltoDbnull(this.txtGiaBHYT.Text, 0);
					dataRow[NoitruGiabuonggiuong.Columns.GiaKhac] = Utility.DecimaltoDbnull(this.txtGiakhac.Text, 0);
					dataRow[NoitruGiabuonggiuong.Columns.PhuthuDungtuyen] = Utility.DecimaltoDbnull(this.txtPTDT.Text, 0);
					dataRow[NoitruGiabuonggiuong.Columns.PhuthuTraituyen] = Utility.DecimaltoDbnull(this.txtPTTT.Text, 0);
					dataRow[NoitruGiabuonggiuong.Columns.TrangThai] = (this.chkTrangthai.Checked ? 1 : 0);
					this.m_dtData.AcceptChanges();
					this.UpdateSTT((int)short.Parse(this.txtSTT.Text));
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001318 RID: 4888 RVA: 0x0025FF18 File Offset: 0x0025E118
		private void ModifyActButtons_Insert_Update()
		{
			this.cmdNew.Visible = false;
			this.cmdUpdate.Visible = false;
			this.cmdDelete.Visible = false;
			this.cmdSave.Visible = true;
			this.cmdCancel.Text = "Hủy";
			this.cmdCancel.Enabled = true;
			this.mnuInsert.Visible = this.cmdNew.Visible;
			this.mnuUpdate.Visible = this.cmdUpdate.Visible;
			this.mnuDelete.Visible = this.cmdDelete.Visible;
			this.mnuInsert.Enabled = this.cmdNew.Enabled;
			this.mnuUpdate.Enabled = this.cmdUpdate.Enabled;
			this.mnuDelete.Enabled = this.cmdDelete.Enabled;
		}

		// Token: 0x06001319 RID: 4889 RVA: 0x00260004 File Offset: 0x0025E204
		private void ModifyActButtons()
		{
			if (this.m_blnAllowCurrentCellChanged)
			{
				this.cmdNew.Visible = true;
				this.cmdUpdate.Visible = true;
				this.cmdDelete.Visible = true;
				this.cmdUpdate.Enabled = Utility.isValidGrid(this.grdList);
				this.cmdDelete.Enabled = Utility.isValidGrid(this.grdList);
				this.cmdSave.Visible = false;
				this.cmdCancel.Text = "Thoát";
				this.cmdCancel.Enabled = true;
				this.mnuInsert.Visible = this.cmdNew.Visible;
				this.mnuUpdate.Visible = this.cmdUpdate.Visible;
				this.mnuDelete.Visible = this.cmdDelete.Visible;
				this.mnuInsert.Enabled = this.cmdNew.Enabled;
				this.mnuUpdate.Enabled = this.cmdUpdate.Enabled;
				this.mnuDelete.Enabled = this.cmdDelete.Enabled;
			}
		}

		// Token: 0x0600131A RID: 4890 RVA: 0x0026012C File Offset: 0x0025E32C
		private void PerformAction()
		{
			bool flag = false;
			try
			{
				switch (this.m_enAct)
				{
				case action.Insert:
					flag = this.PerformInserAct();
					break;
				case action.Update:
					flag = this.PerformUpdateAct();
					break;
				case action.Delete:
					flag = this.PerformDeleteAct();
					break;
				}
			}
			catch (Exception ex)
			{
			}
			finally
			{
				if (flag && !this.chkAutoNew.Checked)
				{
					this.m_enAct = action.Normal;
					this.ModifyActButtons();
				}
			}
		}

		// Token: 0x0600131B RID: 4891 RVA: 0x002601C8 File Offset: 0x0025E3C8
		private void PerformCancelAction()
		{
			try
			{
				this.m_enAct = action.FirstOrFinished;
				this.EnableDataRegion(false);
			}
			catch
			{
			}
			finally
			{
				this.ModifyActButtons();
			}
		}

		// Token: 0x0600131C RID: 4892 RVA: 0x00260218 File Offset: 0x0025E418
		private NoitruGiabuonggiuong GetObject()
		{
			NoitruGiabuonggiuong result;
			try
			{
				NoitruGiabuonggiuong noitruGiabuonggiuong = new NoitruGiabuonggiuong();
				noitruGiabuonggiuong.MaGia = Utility.DoTrim(this.txtMa.Text);
				noitruGiabuonggiuong.TenGia = Utility.DoTrim(this.txtTen.Text);
				noitruGiabuonggiuong.NhomBaocao = Utility.sDbnull(this.cbonhombaocao.SelectedValue, "-1");
				noitruGiabuonggiuong.TrangThai = Convert.ToByte(this.chkTrangthai.Checked ? 1 : 0);
				noitruGiabuonggiuong.GiaDichvu = Utility.DecimaltoDbnull(this.txtGiaDV.Text, 0);
				noitruGiabuonggiuong.GiaBhyt = Utility.DecimaltoDbnull(this.txtGiaBHYT.Text, 0);
				noitruGiabuonggiuong.GiaKhac = Utility.DecimaltoDbnull(this.txtGiakhac.Text, 0);
				noitruGiabuonggiuong.PhuthuDungtuyen = Utility.DecimaltoDbnull(this.txtPTDT.Text, 0);
				noitruGiabuonggiuong.PhuthuTraituyen = Utility.DecimaltoDbnull(this.txtPTTT.Text, 0);
				if (this.m_enAct == action.Update)
				{
					noitruGiabuonggiuong.IdGia = Utility.Int16Dbnull(this.txtID.Text);
					noitruGiabuonggiuong.NguoiSua = globalVariables.UserName;
					noitruGiabuonggiuong.NgaySua = new DateTime?(globalVariables.SysDate);
				}
				else
				{
					noitruGiabuonggiuong.NguoiTao = globalVariables.UserName;
					noitruGiabuonggiuong.NgayTao = globalVariables.SysDate;
				}
				noitruGiabuonggiuong.SttHthi = short.Parse(this.txtSTT.Text);
				result = noitruGiabuonggiuong;
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi xảy ra khi đóng gói dữ liệu vào DataTable để gửi lên Webservice\n" + ex.Message, "Thông báo");
				result = null;
			}
			return result;
		}

		// Token: 0x0600131D RID: 4893 RVA: 0x002603E4 File Offset: 0x0025E5E4
		private bool PerformInserAct()
		{
			bool result;
			try
			{
				if (!this.IsValidInputData())
				{
					result = false;
				}
				else
				{
					this.m_intOldOrder = Convert.ToInt32(this.txtSTT.Text);
					string text = "";
					NoitruGiabuonggiuong @object = this.GetObject();
					this.m_BusRules.InsertList(@object, this.m_intOldOrder, ref text);
					if (text == ActionResult.Success.ToString())
					{
						this.txtID.Text = @object.IdGia.ToString();
						this.m_blnAllowCurrentCellChanged = true;
						this.InsertDataTable();
						this.UpdateSTT(this.m_intOldOrder);
						Utility.GonewRowJanus(this.grdList, NoitruGiabuonggiuong.Columns.IdGia, this.txtID.Text.Trim());
						this.m_intCurrIdx = this.grdList.CurrentRow.Position;
						this.PerformCancelAction();
						Utility.SetMsg(this.lblMsg, "Thêm mới giá buồng giường thành công", false);
						if (this.chkAutoNew.Checked)
						{
							this.cmdNew_Click(this.cmdNew, new EventArgs());
						}
						else
						{
							this.cmdNew.Focus();
						}
					}
					else
					{
						if (text == ActionResult.ExistedRecord.ToString())
						{
							Utility.SetMsg(this.lblMsg, this.m_lstHeaders[0] + "(" + this.txtMa.Text + ") đã được sử dụng. Đề nghị bạn nhập mã khác!", true);
							this.txtMa.Focus();
							return false;
						}
						if (text == ActionResult.Exception.ToString())
						{
							Utility.ShowMsg("Lỗi khi thực hiện thêm mới " + this.m_strListName + "\n" + text, "Thông báo");
							return false;
						}
					}
					result = true;
				}
			}
			catch (Exception ex)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0600131E RID: 4894 RVA: 0x002605E4 File Offset: 0x0025E7E4
		private bool PerformUpdateAct()
		{
			bool result;
			try
			{
				if (!this.IsValidInputData())
				{
					result = false;
				}
				else
				{
					string a = "";
					this.m_BusRules.UpdateList(this.GetObject(), this.m_strOldCode, this.m_intOldOrder, ref a);
					if (a == ActionResult.Success.ToString())
					{
						this.m_blnAllowCurrentCellChanged = true;
						Utility.SetMsg(this.lblMsg, "Cập nhật giá buồng giường thành công!", false);
						this.UpdateDataTable();
						Utility.GonewRowJanus(this.grdList, NoitruGiabuonggiuong.Columns.IdGia, this.txtID.Text.Trim());
						this.PerformCancelAction();
					}
					else
					{
						if (a == ActionResult.ExistedRecord.ToString())
						{
							Utility.SetMsg(this.lblMsg, "Mã " + this.txtMa.Text + " đã được sử dụng. Đề nghị bạn nhập mã khác!", true);
							this.txtMa.Focus();
							return false;
						}
						if (a == ActionResult.Exception.ToString() || a == ActionResult.Error.ToString())
						{
							Utility.ShowMsg("Lỗi khi Update danh mục. Liên hệ với VNS để được hỗ trợ");
							this.txtTen.Focus();
							return false;
						}
					}
					result = true;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				result = false;
			}
			return result;
		}

		// Token: 0x0600131F RID: 4895 RVA: 0x00260760 File Offset: 0x0025E960
		private bool PerformDeleteAct()
		{
			bool result;
			try
			{
				string text = "";
				if (!Utility.AcceptQuestion("Bạn có muốn xóa giá buồng giường đang chọn hay không?", "Xác nhận trước khi xóa danh mục", true))
				{
					result = false;
				}
				else
				{
					NoitruPhanbuonggiuong noitruPhanbuonggiuong = new Select().From(NoitruPhanbuonggiuong.Schema).Where(NoitruPhanbuonggiuong.Columns.IdGia).IsEqualTo(Utility.Int16Dbnull(this.txtID.Text.Trim())).ExecuteSingle<NoitruPhanbuonggiuong>();
					if (noitruPhanbuonggiuong != null)
					{
						Utility.ShowMsg("Giá buồng giường đang chọn xóa đã được sử dụng nên bạn không thể xóa. Bạn chỉ có quyền đánh dấu hết hiệu lực");
						result = false;
					}
					else
					{
						this.m_BusRules.DeleteList(Utility.Int16Dbnull(this.txtID.Text.Trim()), ref text);
						if (text == ActionResult.Success.ToString())
						{
							this.RemoveRowfromDataTable(this.txtID.Text.Trim());
							Utility.SetMsg(this.lblMsg, "Đã xóa giá buồng giường thành công ?", false);
						}
						else if (text == ActionResult.Exception.ToString())
						{
							Utility.ShowMsg(text);
							return false;
						}
						result = true;
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				result = false;
			}
			return result;
		}

		// Token: 0x06001320 RID: 4896 RVA: 0x002608B4 File Offset: 0x0025EAB4
		private void RemoveRowfromDataTable(string id)
		{
			try
			{
				DataRow dataRow = Utility.FetchOnebyCondition(this.m_dtData, NoitruGiabuonggiuong.Columns.IdGia + "=" + id);
				if (dataRow != null)
				{
					this.m_dtData.Rows.Remove(dataRow);
					this.m_dtData.AcceptChanges();
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001321 RID: 4897 RVA: 0x00260920 File Offset: 0x0025EB20
		public void SearchData()
		{
			try
			{
				this.m_dtData = this.m_BusRules.dsGetList("-1").Tables[0];
				if (this.m_dtData == null)
				{
					Utility.ShowMsg("Có lỗi khi tìm kiếm dữ liệu:\n", "Thông báo");
				}
				Utility.SetDataSourceForDataGridEx(this.grdList, this.m_dtData, true, true, "1=1", NoitruGiabuonggiuong.Columns.SttHthi + "," + NoitruGiabuonggiuong.Columns.TenGia);
				if (this.grdList.RowCount > 0)
				{
					this.grdList.MoveFirst();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi exception khi thực hiện tìm kiếm dữ liệu:\n" + ex.Message, "Thông báo");
			}
			finally
			{
				this.ModifyActButtons();
			}
		}

		// Token: 0x06001322 RID: 4898 RVA: 0x00260A10 File Offset: 0x0025EC10
		private void EnableDataRegion(bool isEnable)
		{
			this.txtMa.Enabled = isEnable;
			this.txtTen.Enabled = isEnable;
			this.txtSTT.Enabled = isEnable;
			this.chkTrangthai.Enabled = isEnable;
			this.cbonhombaocao.Enabled = isEnable;
			this.txtGiaDV.Enabled = isEnable;
			this.txtGiaBHYT.Enabled = isEnable;
			this.txtGiakhac.Enabled = isEnable;
			this.txtPTDT.Enabled = isEnable;
			this.txtPTTT.Enabled = isEnable;
		}

		// Token: 0x06001323 RID: 4899 RVA: 0x00260AA0 File Offset: 0x0025ECA0
		private void ResetDataRegion()
		{
			this.txtID.Text = "-1";
			this.txtMa.Text = "";
			this.txtTen.Text = "";
			this.txtSTT.Text = "";
			this.txtGiaDV.Text = "0";
			this.txtGiaBHYT.Text = "0";
			this.txtGiakhac.Text = "0";
			this.txtPTDT.Text = "0";
			this.txtPTTT.Text = "0";
			this.cbonhombaocao.SelectedIndex = 0;
			this.chkTrangthai.Checked = true;
		}

		// Token: 0x06001324 RID: 4900 RVA: 0x00260B64 File Offset: 0x0025ED64
		private void SubFlow1_StartInsertAct()
		{
			try
			{
				Utility.SetMsg(this.lblMsg, "", false);
				this.m_blnAllowCurrentCellChanged = false;
				this.EnableDataRegion(true);
				this.ResetDataRegion();
				this.txtSTT.Text = this.m_BusRules.GetMaxSTT(this.m_strListType).ToString();
				this.ModifyActButtons_Insert_Update();
				this.txtMa.Focus();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06001325 RID: 4901 RVA: 0x00260BEC File Offset: 0x0025EDEC
		private void SubFlow2_StartUpdateAct()
		{
			try
			{
				Utility.SetMsg(this.lblMsg, "", false);
				this.m_blnAllowCurrentCellChanged = false;
				this.m_enAct = action.Update;
				this.EnableDataRegion(true);
				this.m_strOldCode = this.txtMa.Text.Trim();
				this.m_intOldOrder = Convert.ToInt32(this.txtSTT.Text);
				this.ModifyActButtons_Insert_Update();
				this.txtTen.Focus();
			}
			catch
			{
			}
		}

		// Token: 0x06001326 RID: 4902 RVA: 0x00260C7C File Offset: 0x0025EE7C
		private void frm_dmuc_giabuonggiuong_Load(object sender, EventArgs e)
		{
			try
			{
				if (!this.m_blnHasLoad)
				{
					this.BasicFlow();
					this.grdList.Focus();
					this.m_blnHasLoad = true;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06001327 RID: 4903 RVA: 0x00260CD0 File Offset: 0x0025EED0
		private void frm_dmuc_giabuonggiuong_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				if (e.KeyCode == Keys.F5)
				{
					this.SearchData();
				}
				if (e.KeyCode == Keys.Return)
				{
					SendKeys.Send("{TAB}");
				}
				else if (e.KeyCode == Keys.Escape)
				{
					this.cmdCancel_Click(this.cmdCancel, new EventArgs());
				}
				else
				{
					if (e.Control && e.KeyCode == Keys.N)
					{
						this.cmdNew_Click(this.cmdNew, new EventArgs());
					}
					if (e.Control && e.KeyCode == Keys.U)
					{
						this.cmdUpdate_Click(this.cmdUpdate, new EventArgs());
					}
					if (e.Control && e.KeyCode == Keys.D)
					{
						this.cmdDelete_Click(this.cmdDelete, new EventArgs());
					}
					if (e.Control && e.KeyCode == Keys.S)
					{
						this.cmdSave_Click(this.cmdSave, new EventArgs());
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001328 RID: 4904 RVA: 0x00260E24 File Offset: 0x0025F024
		private void grdList_SelectionChanged(object sender, EventArgs e)
		{
			try
			{
				if (!Utility.isValidGrid(this.grdList))
				{
					this.ResetDataRegion();
				}
				else if (this.m_enAct != action.Insert && this.m_enAct != action.Update)
				{
					if (this.m_blnAllowCurrentCellChanged)
					{
						this.m_intCurrIdx = this.grdList.CurrentRow.Position;
						DataRow currentDataRow = Utility.getCurrentDataRow(this.grdList);
						if (currentDataRow != null)
						{
							if (currentDataRow != null)
							{
								this.txtID.Text = currentDataRow[NoitruGiabuonggiuong.Columns.IdGia].ToString();
								this.txtMa.Text = currentDataRow[NoitruGiabuonggiuong.Columns.MaGia].ToString();
								this.txtTen.Text = currentDataRow[NoitruGiabuonggiuong.Columns.TenGia].ToString();
								this.cbonhombaocao.SelectedIndex = Utility.GetSelectedIndex(this.cbonhombaocao, currentDataRow[NoitruGiabuonggiuong.Columns.NhomBaocao].ToString(), 0);
								this.txtSTT.Text = currentDataRow[NoitruGiabuonggiuong.Columns.SttHthi].ToString();
								this.txtGiaDV.Text = Utility.sDbnull(currentDataRow[NoitruGiabuonggiuong.Columns.GiaDichvu], "0");
								this.txtGiaBHYT.Text = Utility.sDbnull(currentDataRow[NoitruGiabuonggiuong.Columns.GiaBhyt], "0");
								this.txtGiakhac.Text = Utility.sDbnull(currentDataRow[NoitruGiabuonggiuong.Columns.GiaKhac], "0");
								this.txtPTDT.Text = Utility.sDbnull(currentDataRow[NoitruGiabuonggiuong.Columns.PhuthuDungtuyen], "0");
								this.txtPTTT.Text = Utility.sDbnull(currentDataRow[NoitruGiabuonggiuong.Columns.PhuthuTraituyen], "0");
								this.chkTrangthai.Checked = (currentDataRow[NoitruGiabuonggiuong.Columns.TrangThai].ToString() == "1");
							}
						}
					}
				}
			}
			catch
			{
			}
			finally
			{
				this.ModifyActButtons();
			}
		}

		// Token: 0x06001329 RID: 4905 RVA: 0x00261074 File Offset: 0x0025F274
		private void cmdSave_Click(object sender, EventArgs e)
		{
			this.PerformAction();
		}

		// Token: 0x0600132A RID: 4906 RVA: 0x00261080 File Offset: 0x0025F280
		private void cmdUpdate_Click(object sender, EventArgs e)
		{
			try
			{
				this.m_enAct = action.Update;
				this.SubFlow2_StartUpdateAct();
			}
			catch
			{
			}
		}

		// Token: 0x0600132B RID: 4907 RVA: 0x002610B8 File Offset: 0x0025F2B8
		private void cmdNew_Click(object sender, EventArgs e)
		{
			this.m_enAct = action.Insert;
			this.SubFlow1_StartInsertAct();
		}

		// Token: 0x0600132C RID: 4908 RVA: 0x002610CC File Offset: 0x0025F2CC
		private void cmdCancel_Click(object sender, EventArgs e)
		{
			if (this.cmdCancel.Text == "Thoát")
			{
				base.Close();
			}
			else
			{
				this.m_blnAllowCurrentCellChanged = true;
				this.PerformCancelAction();
				this.grdList_SelectionChanged(this.grdList, new EventArgs());
			}
		}

		// Token: 0x0600132D RID: 4909 RVA: 0x00261123 File Offset: 0x0025F323
		private void cmdDelete_Click(object sender, EventArgs e)
		{
			this.m_enAct = action.Delete;
			this.PerformAction();
		}

		// Token: 0x0600132E RID: 4910 RVA: 0x00261134 File Offset: 0x0025F334
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			this.PerformCancelAction();
			this.SearchData();
		}

		// Token: 0x0600132F RID: 4911 RVA: 0x00261148 File Offset: 0x0025F348
		private void cmdPrint_Click(object sender, EventArgs e)
		{
			try
			{
			}
			catch
			{
			}
		}

		// Token: 0x06001330 RID: 4912 RVA: 0x00261170 File Offset: 0x0025F370
		private void window_Closed(object sender, EventArgs e)
		{
		}

		// Token: 0x0400208E RID: 8334
		private const string _CANCEL = "Hủy";

		// Token: 0x0400208F RID: 8335
		private const string _THOAT = "Thoát";

		// Token: 0x04002090 RID: 8336
		private dmucgiagiuong_busrule m_BusRules = new dmucgiagiuong_busrule();

		// Token: 0x04002091 RID: 8337
		private string m_strListType = "";

		// Token: 0x04002092 RID: 8338
		private string m_strListName = string.Empty;

		// Token: 0x04002093 RID: 8339
		private bool m_blnIsLoadDataAfterLoadingForm = true;

		// Token: 0x04002094 RID: 8340
		private List<string> m_lstHeaders = new List<string>();

		// Token: 0x04002095 RID: 8341
		private DataTable m_dtData = null;

		// Token: 0x04002096 RID: 8342
		private action m_enAct = action.Normal;

		// Token: 0x04002097 RID: 8343
		private string m_strOldCode = "";

		// Token: 0x04002098 RID: 8344
		private int m_intOldOrder = 0;

		// Token: 0x04002099 RID: 8345
		public bool m_blnHasLoad = false;

		// Token: 0x0400209A RID: 8346
		private bool m_blnAllowCurrentCellChanged = true;

		// Token: 0x0400209B RID: 8347
		private int m_intCurrIdx = 0;
	}
}
