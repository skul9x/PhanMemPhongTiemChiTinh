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
using SubSonic;
using VNS.HIS.DAL;
using VNS.HIS.NGHIEPVU;
using VNS.Libs;

namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x0200007D RID: 125
	public partial class frm_dmuc_kieukham : Form
	{
		// Token: 0x0600085D RID: 2141 RVA: 0x0011A80C File Offset: 0x00118A0C
		public frm_dmuc_kieukham()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.InitEvents();
		}

		// Token: 0x0600085E RID: 2142 RVA: 0x0011A8A8 File Offset: 0x00118AA8
		private void InitEvents()
		{
			try
			{
				base.Load += this.frm_dmuc_kieukham_Load;
				base.KeyDown += this.frm_dmuc_kieukham_KeyDown;
				this.grdList.SelectionChanged += this.grdList_SelectionChanged;
				this.grdList.KeyDown += this.grdList_KeyDown;
				this.cmdNew.Click += this.cmdNew_Click;
				this.cmdDelete.Click += this.cmdDelete_Click;
				this.cmdSave.Click += this.cmdSave_Click;
				this.cmdPrint.Click += this.cmdPrint_Click;
				this.cmdCancel.Click += this.cmdCancel_Click;
				this.cmdUpdate.Click += this.cmdUpdate_Click;
				this.txtSTT.KeyPress += this.txtSTT_KeyPress;
				this.mnuInsert.Click += this.mnuInsert_Click;
				this.mnuUpdate.Click += this.mnuUpdate_Click;
				this.mnuDelete.Click += this.mnuDelete_Click;
				this.mnuPrint.Click += this.mnuPrint_Click;
				this.mnuRefresh.Click += this.mnuRefresh_Click;
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600085F RID: 2143 RVA: 0x0011AA54 File Offset: 0x00118C54
		private void mnuRefresh_Click(object sender, EventArgs e)
		{
			this.SearchData();
		}

		// Token: 0x06000860 RID: 2144 RVA: 0x0011AA5E File Offset: 0x00118C5E
		private void mnuPrint_Click(object sender, EventArgs e)
		{
			this.cmdPrint_Click(this.cmdPrint, e);
		}

		// Token: 0x06000861 RID: 2145 RVA: 0x0011AA6F File Offset: 0x00118C6F
		private void mnuDelete_Click(object sender, EventArgs e)
		{
			this.cmdDelete_Click(this.cmdDelete, e);
		}

		// Token: 0x06000862 RID: 2146 RVA: 0x0011AA80 File Offset: 0x00118C80
		private void mnuUpdate_Click(object sender, EventArgs e)
		{
			this.cmdUpdate_Click(this.cmdUpdate, e);
		}

		// Token: 0x06000863 RID: 2147 RVA: 0x0011AA91 File Offset: 0x00118C91
		private void mnuInsert_Click(object sender, EventArgs e)
		{
			this.cmdNew_Click(this.cmdNew, e);
		}

		// Token: 0x06000864 RID: 2148 RVA: 0x0011AAA2 File Offset: 0x00118CA2
		private void txtSTT_KeyPress(object sender, KeyPressEventArgs e)
		{
			Utility.OnlyDigit(e);
		}

		// Token: 0x06000865 RID: 2149 RVA: 0x0011AAAC File Offset: 0x00118CAC
		private void grdList_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Delete && Utility.isValidGrid(this.grdList))
			{
				this.cmdDelete_Click(this.cmdDelete, new EventArgs());
			}
		}

		// Token: 0x06000866 RID: 2150 RVA: 0x0011AAEC File Offset: 0x00118CEC
		private void InitData()
		{
			DataBinding.BindDataCombox(this.cbonhombaocao, THU_VIEN_CHUNG.LayDulieuDanhmucChung("NHOMBAOCAOCLS", true), DmucChung.Columns.Ma, DmucChung.Columns.Ten);
			DataBinding.BindDataCombox(this.cbodoituongkcb, THU_VIEN_CHUNG.LaydanhsachDoituongKcb(), DmucDoituongkcb.Columns.MaDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb, "---Tất cả---", true);
			if (this.m_blnIsLoadDataAfterLoadingForm)
			{
				this.SearchData();
			}
		}

		// Token: 0x06000867 RID: 2151 RVA: 0x0011AB54 File Offset: 0x00118D54
		private void BasicFlow()
		{
			this.InitUI();
			this.InitData();
		}

		// Token: 0x06000868 RID: 2152 RVA: 0x0011AB68 File Offset: 0x00118D68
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

		// Token: 0x06000869 RID: 2153 RVA: 0x0011AB98 File Offset: 0x00118D98
		private bool IsValidInputData()
		{
			bool result;
			try
			{
				Utility.SetMsg(this.lblMsg, "", false);
				if (this.txtMa.Text.Trim() == string.Empty)
				{
					Utility.SetMsg(this.lblMsg, "Bạn cần nhập mã " + this.m_strListName, true);
					this.txtMa.Focus();
					result = false;
				}
				else if (this.txtTen.Text.Trim() == string.Empty)
				{
					Utility.SetMsg(this.lblMsg, "Bạn cần nhập tên " + this.m_strListName, true);
					this.txtTen.Focus();
					result = false;
				}
				else if (this.txtSTT.Text.Trim() == string.Empty)
				{
					Utility.SetMsg(this.lblMsg, "Bạn cần nhập Số thứ tự", true);
					this.txtSTT.Focus();
					result = false;
				}
				else if (!Utility.IsNumeric(this.txtSTT.Text.Trim()))
				{
					Utility.SetMsg(this.lblMsg, "Số thứ tự phải là số", true);
					this.txtSTT.Focus();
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

		// Token: 0x0600086A RID: 2154 RVA: 0x0011AD08 File Offset: 0x00118F08
		private void InsertDataTable()
		{
			try
			{
				if (this.m_dtData != null && this.m_dtData.Columns.Count > 0)
				{
					DataRow dataRow = this.m_dtData.NewRow();
					dataRow[DmucKieukham.Columns.IdKieukham] = Utility.Int32Dbnull(this.txtID.Text);
					dataRow[DmucKieukham.Columns.MaKieukham] = Utility.DoTrim(this.txtMa.Text);
					dataRow[DmucKieukham.Columns.TenKieukham] = Utility.DoTrim(this.txtTen.Text);
					dataRow[DmucKieukham.Columns.NhomBaocao] = this.cbonhombaocao.SelectedValue.ToString();
					dataRow[DmucKieukham.Columns.MaDoituongkcb] = this.cbodoituongkcb.SelectedValue.ToString();
					dataRow["ten_nhom_baocao"] = ((this.cbonhombaocao.SelectedIndex == 0) ? "Chưa có" : this.cbonhombaocao.Text);
					dataRow[DmucDoituongkcb.Columns.TenDoituongKcb] = ((this.cbonhombaocao.SelectedIndex == 0) ? "Tất cả" : this.cbodoituongkcb.Text);
					dataRow[DmucKieukham.Columns.SttHthi] = Convert.ToInt16(this.txtSTT.Text);
					dataRow[DmucKieukham.Columns.DonGia] = this.nmrDongia.Value;
					dataRow[DmucKieukham.Columns.TrangThai] = (this.chkTrangthai.Checked ? 1 : 0);
					dataRow[DmucKieukham.Columns.NguoiTao] = globalVariables.UserName;
					dataRow[DmucKieukham.Columns.NgayTao] = globalVariables.SysDate;
					this.m_dtData.Rows.Add(dataRow);
					this.m_dtData.AcceptChanges();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi thêm dữ liệu vào lưới: \n" + ex.Message, "Thông báo lỗi");
			}
		}

		// Token: 0x0600086B RID: 2155 RVA: 0x0011AF1C File Offset: 0x0011911C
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

		// Token: 0x0600086C RID: 2156 RVA: 0x0011AF94 File Offset: 0x00119194
		private void UpdateDataTable()
		{
			try
			{
				DataRow dataRow = Utility.FetchOnebyCondition(this.m_dtData, DmucKieukham.Columns.IdKieukham + "=" + this.txtID.Text.ToString());
				if (dataRow != null)
				{
					dataRow[DmucKieukham.Columns.MaKieukham] = Utility.DoTrim(this.txtMa.Text);
					dataRow[DmucKieukham.Columns.TenKieukham] = Utility.DoTrim(this.txtTen.Text);
					dataRow[DmucKieukham.Columns.NhomBaocao] = this.cbonhombaocao.SelectedValue.ToString();
					dataRow[DmucKieukham.Columns.MaDoituongkcb] = this.cbodoituongkcb.SelectedValue.ToString();
					dataRow["ten_nhom_baocao"] = ((this.cbonhombaocao.SelectedIndex == 0) ? "Chưa có" : this.cbonhombaocao.Text);
					dataRow[DmucDoituongkcb.Columns.TenDoituongKcb] = ((this.cbonhombaocao.SelectedIndex == 0) ? "Tất cả" : this.cbodoituongkcb.Text);
					dataRow[DmucKieukham.Columns.SttHthi] = Convert.ToInt16(this.txtSTT.Text);
					dataRow[DmucKieukham.Columns.DonGia] = this.nmrDongia.Value;
					dataRow[DmucKieukham.Columns.TrangThai] = (this.chkTrangthai.Checked ? 1 : 0);
					this.m_dtData.AcceptChanges();
					this.UpdateSTT((int)short.Parse(this.txtSTT.Text));
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x0600086D RID: 2157 RVA: 0x0011B150 File Offset: 0x00119350
		private void ModifyActButtons_Insert_Update()
		{
			this.cmdNew.Visible = false;
			this.cmdUpdate.Visible = false;
			this.cmdDelete.Visible = false;
			this.cmdPrint.Enabled = Utility.isValidGrid(this.grdList);
			this.cmdSave.Visible = true;
			this.cmdCancel.Text = "Hủy";
			this.cmdCancel.Enabled = true;
			this.mnuInsert.Visible = this.cmdNew.Visible;
			this.mnuUpdate.Visible = this.cmdUpdate.Visible;
			this.mnuDelete.Visible = this.cmdDelete.Visible;
			this.mnuInsert.Enabled = this.cmdNew.Enabled;
			this.mnuUpdate.Enabled = this.cmdUpdate.Enabled;
			this.mnuDelete.Enabled = this.cmdDelete.Enabled;
			this.mnuPrint.Enabled = this.cmdPrint.Enabled;
		}

		// Token: 0x0600086E RID: 2158 RVA: 0x0011B268 File Offset: 0x00119468
		private void ModifyActButtons()
		{
			if (this.m_blnAllowCurrentCellChanged)
			{
				this.cmdNew.Visible = true;
				this.cmdUpdate.Visible = true;
				this.cmdDelete.Visible = true;
				this.cmdUpdate.Enabled = Utility.isValidGrid(this.grdList);
				this.cmdDelete.Enabled = Utility.isValidGrid(this.grdList);
				this.cmdPrint.Enabled = Utility.isValidGrid(this.grdList);
				this.cmdSave.Visible = false;
				this.cmdCancel.Text = "Thoát";
				this.cmdCancel.Enabled = true;
				this.mnuInsert.Visible = this.cmdNew.Visible;
				this.mnuUpdate.Visible = this.cmdUpdate.Visible;
				this.mnuDelete.Visible = this.cmdDelete.Visible;
				this.mnuInsert.Enabled = this.cmdNew.Enabled;
				this.mnuUpdate.Enabled = this.cmdUpdate.Enabled;
				this.mnuDelete.Enabled = this.cmdDelete.Enabled;
				this.mnuPrint.Enabled = this.cmdPrint.Enabled;
			}
		}

		// Token: 0x0600086F RID: 2159 RVA: 0x0011B3C0 File Offset: 0x001195C0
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

		// Token: 0x06000870 RID: 2160 RVA: 0x0011B45C File Offset: 0x0011965C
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

		// Token: 0x06000871 RID: 2161 RVA: 0x0011B4AC File Offset: 0x001196AC
		private DmucKieukham GetObject()
		{
			DmucKieukham result;
			try
			{
				DmucKieukham dmucKieukham = new DmucKieukham();
				dmucKieukham.MaKieukham = Utility.DoTrim(this.txtMa.Text);
				dmucKieukham.TenKieukham = Utility.DoTrim(this.txtTen.Text);
				dmucKieukham.NhomBaocao = Utility.sDbnull(this.cbonhombaocao.SelectedValue, "-1");
				dmucKieukham.TrangThai = new byte?(Convert.ToByte(this.chkTrangthai.Checked ? 1 : 0));
				dmucKieukham.DonGia = new decimal?(this.nmrDongia.Value);
				dmucKieukham.MaDoituongkcb = ((this.cbodoituongkcb.SelectedIndex == 0) ? "ALL" : this.cbodoituongkcb.SelectedValue.ToString());
				if (this.m_enAct == action.Update)
				{
					dmucKieukham.IdKieukham = Utility.Int16Dbnull(this.txtID.Text);
					dmucKieukham.NguoiSua = globalVariables.UserName;
					dmucKieukham.NgaySua = new DateTime?(globalVariables.SysDate);
				}
				else
				{
					dmucKieukham.NguoiTao = globalVariables.UserName;
					dmucKieukham.NgayTao = new DateTime?(globalVariables.SysDate);
				}
				dmucKieukham.SttHthi = new short?(short.Parse(this.txtSTT.Text));
				result = dmucKieukham;
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi xảy ra khi đóng gói dữ liệu vào DataTable để gửi lên Webservice\n" + ex.Message, "Thông báo");
				result = null;
			}
			return result;
		}

		// Token: 0x06000872 RID: 2162 RVA: 0x0011B638 File Offset: 0x00119838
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
					DmucKieukham @object = this.GetObject();
					this.m_BusRules.InsertList(@object, this.m_intOldOrder, ref text);
					if (text == ActionResult.Success.ToString())
					{
						this.txtID.Text = @object.IdKieukham.ToString();
						this.m_blnAllowCurrentCellChanged = true;
						this.InsertDataTable();
						this.UpdateSTT(this.m_intOldOrder);
						Utility.GonewRowJanus(this.grdList, DmucKieukham.Columns.IdKieukham, this.txtID.Text.Trim());
						this.m_intCurrIdx = this.grdList.CurrentRow.Position;
						this.PerformCancelAction();
						Utility.SetMsg(this.lblMsg, "Thêm mới dịch vụ khám thành công", false);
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

		// Token: 0x06000873 RID: 2163 RVA: 0x0011B838 File Offset: 0x00119A38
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
						Utility.SetMsg(this.lblMsg, "Cập nhật dịch vụ khám thành công!", false);
						this.UpdateDataTable();
						Utility.GonewRowJanus(this.grdList, DmucKieukham.Columns.IdKieukham, this.txtID.Text.Trim());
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

		// Token: 0x06000874 RID: 2164 RVA: 0x0011B9B4 File Offset: 0x00119BB4
		private bool PerformDeleteAct()
		{
			bool result;
			try
			{
				string text = "";
				if (!Utility.AcceptQuestion("Bạn có muốn xóa dịch vụ khám đang chọn hay không?", "Xác nhận trước khi xóa danh mục", true))
				{
					result = false;
				}
				else
				{
					DmucDichvukcb dmucDichvukcb = new Select().From(DmucDichvukcb.Schema).Where(DmucDichvukcb.Columns.IdKieukham).IsEqualTo(Utility.Int16Dbnull(this.txtID.Text.Trim())).ExecuteSingle<DmucDichvukcb>();
					if (dmucDichvukcb != null)
					{
						Utility.ShowMsg("Kiểu khám đang chọn xóa đã được sử dụng trong danh mục dịch vụ khám nên bạn không thể xóa");
						result = false;
					}
					else
					{
						this.m_BusRules.DeleteList(Utility.Int16Dbnull(this.txtID.Text.Trim()), ref text);
						if (text == ActionResult.Success.ToString())
						{
							this.RemoveRowfromDataTable(this.txtID.Text.Trim());
							Utility.SetMsg(this.lblMsg, "Đã xóa dịch vụ khám thành công ?", false);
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

		// Token: 0x06000875 RID: 2165 RVA: 0x0011BB08 File Offset: 0x00119D08
		private void RemoveRowfromDataTable(string id)
		{
			try
			{
				DataRow dataRow = Utility.FetchOnebyCondition(this.m_dtData, DmucKieukham.Columns.IdKieukham + "=" + id);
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

		// Token: 0x06000876 RID: 2166 RVA: 0x0011BB74 File Offset: 0x00119D74
		public void SearchData()
		{
			try
			{
				this.m_dtData = this.m_BusRules.dsGetList("-1", "ALL").Tables[0];
				if (this.m_dtData == null)
				{
					Utility.ShowMsg("Có lỗi khi tìm kiếm dữ liệu:\n", "Thông báo");
				}
				Utility.SetDataSourceForDataGridEx(this.grdList, this.m_dtData, true, true, "1=1", DmucKieukham.Columns.SttHthi + "," + DmucKieukham.Columns.TenKieukham);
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

		// Token: 0x06000877 RID: 2167 RVA: 0x0011BC68 File Offset: 0x00119E68
		private void EnableDataRegion(bool isEnable)
		{
			this.txtMa.Enabled = isEnable;
			this.txtTen.Enabled = isEnable;
			this.txtSTT.Enabled = isEnable;
			this.cbodoituongkcb.Enabled = isEnable;
			this.chkTrangthai.Enabled = isEnable;
			this.cbonhombaocao.Enabled = isEnable;
			this.nmrDongia.Enabled = isEnable;
		}

		// Token: 0x06000878 RID: 2168 RVA: 0x0011BCD4 File Offset: 0x00119ED4
		private void ResetDataRegion()
		{
			this.txtID.Text = "-1";
			this.txtMa.Text = "";
			this.txtTen.Text = "";
			this.txtSTT.Text = "";
			this.nmrDongia.Value = 0m;
			this.cbonhombaocao.SelectedIndex = 0;
			this.cbodoituongkcb.SelectedIndex = 0;
			this.chkTrangthai.Checked = true;
		}

		// Token: 0x06000879 RID: 2169 RVA: 0x0011BD60 File Offset: 0x00119F60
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

		// Token: 0x0600087A RID: 2170 RVA: 0x0011BDE8 File Offset: 0x00119FE8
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

		// Token: 0x0600087B RID: 2171 RVA: 0x0011BE78 File Offset: 0x0011A078
		private void frm_dmuc_kieukham_Load(object sender, EventArgs e)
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

		// Token: 0x0600087C RID: 2172 RVA: 0x0011BECC File Offset: 0x0011A0CC
		private void frm_dmuc_kieukham_KeyDown(object sender, KeyEventArgs e)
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
					if (e.Control && e.KeyCode == Keys.P)
					{
						this.cmdPrint_Click(this.cmdPrint, new EventArgs());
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

		// Token: 0x0600087D RID: 2173 RVA: 0x0011C050 File Offset: 0x0011A250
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
								this.txtID.Text = currentDataRow[DmucKieukham.Columns.IdKieukham].ToString();
								this.txtMa.Text = currentDataRow[DmucKieukham.Columns.MaKieukham].ToString();
								this.txtTen.Text = currentDataRow[DmucKieukham.Columns.TenKieukham].ToString();
								this.cbonhombaocao.SelectedIndex = Utility.GetSelectedIndex(this.cbonhombaocao, currentDataRow[DmucKieukham.Columns.NhomBaocao].ToString(), 0);
								this.cbodoituongkcb.SelectedIndex = Utility.GetSelectedIndex(this.cbodoituongkcb, currentDataRow[DmucKieukham.Columns.MaDoituongkcb].ToString(), 0);
								this.txtSTT.Text = currentDataRow[DmucKieukham.Columns.SttHthi].ToString();
								this.nmrDongia.Value = Utility.DecimaltoDbnull(currentDataRow[DmucKieukham.Columns.DonGia], 0);
								this.chkTrangthai.Checked = (currentDataRow[DmucKieukham.Columns.TrangThai].ToString() == "1");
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

		// Token: 0x0600087E RID: 2174 RVA: 0x0011C244 File Offset: 0x0011A444
		private void cmdSave_Click(object sender, EventArgs e)
		{
			this.PerformAction();
		}

		// Token: 0x0600087F RID: 2175 RVA: 0x0011C250 File Offset: 0x0011A450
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

		// Token: 0x06000880 RID: 2176 RVA: 0x0011C288 File Offset: 0x0011A488
		private void cmdNew_Click(object sender, EventArgs e)
		{
			this.m_enAct = action.Insert;
			this.SubFlow1_StartInsertAct();
		}

		// Token: 0x06000881 RID: 2177 RVA: 0x0011C29C File Offset: 0x0011A49C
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

		// Token: 0x06000882 RID: 2178 RVA: 0x0011C2F3 File Offset: 0x0011A4F3
		private void cmdDelete_Click(object sender, EventArgs e)
		{
			this.m_enAct = action.Delete;
			this.PerformAction();
		}

		// Token: 0x06000883 RID: 2179 RVA: 0x0011C304 File Offset: 0x0011A504
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			this.PerformCancelAction();
			this.SearchData();
		}

		// Token: 0x06000884 RID: 2180 RVA: 0x0011C318 File Offset: 0x0011A518
		private void cmdPrint_Click(object sender, EventArgs e)
		{
			try
			{
			}
			catch
			{
			}
		}

		// Token: 0x06000885 RID: 2181 RVA: 0x0011C340 File Offset: 0x0011A540
		private void window_Closed(object sender, EventArgs e)
		{
		}

		// Token: 0x04000FC3 RID: 4035
		private const string _CANCEL = "Hủy";

		// Token: 0x04000FC4 RID: 4036
		private const string _THOAT = "Thoát";

		// Token: 0x04000FC5 RID: 4037
		private dmuckieukham_busrule m_BusRules = new dmuckieukham_busrule();

		// Token: 0x04000FC6 RID: 4038
		private string m_strListType = "";

		// Token: 0x04000FC7 RID: 4039
		private string m_strListName = string.Empty;

		// Token: 0x04000FC8 RID: 4040
		private bool m_blnIsLoadDataAfterLoadingForm = true;

		// Token: 0x04000FC9 RID: 4041
		private List<string> m_lstHeaders = new List<string>();

		// Token: 0x04000FCA RID: 4042
		private DataTable m_dtData = null;

		// Token: 0x04000FCB RID: 4043
		private action m_enAct = action.Normal;

		// Token: 0x04000FCC RID: 4044
		private string m_strOldCode = "";

		// Token: 0x04000FCD RID: 4045
		private int m_intOldOrder = 0;

		// Token: 0x04000FCE RID: 4046
		public bool m_blnHasLoad = false;

		// Token: 0x04000FCF RID: 4047
		private bool m_blnAllowCurrentCellChanged = true;

		// Token: 0x04000FD0 RID: 4048
		private int m_intCurrIdx = 0;
	}
}
