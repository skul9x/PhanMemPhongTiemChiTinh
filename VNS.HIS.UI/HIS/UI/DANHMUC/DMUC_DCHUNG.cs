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
using VNS.HIS.DAL;
using VNS.HIS.NGHIEPVU;
using VNS.HIS.UCs;
using VNS.Libs;

namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x0200007E RID: 126
	public partial class DMUC_DCHUNG : Form
	{
		// Token: 0x06000888 RID: 2184 RVA: 0x0011DC0C File Offset: 0x0011BE0C
		public DMUC_DCHUNG(string p_strArgs)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.InitEvents();
			this.loaidanhmuc = p_strArgs;
			this.AnalyzeArguments(p_strArgs);
		}

		// Token: 0x06000889 RID: 2185 RVA: 0x0011DCE8 File Offset: 0x0011BEE8
		private void InitEvents()
		{
			try
			{
				base.Load += this.DMUC_DCHUNG_Load;
				base.KeyDown += this.DMUC_DCHUNG_KeyDown;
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

		// Token: 0x0600088A RID: 2186 RVA: 0x0011DE94 File Offset: 0x0011C094
		public void SetStatus(bool SaveAs, string _name)
		{
			this.SaveAs = SaveAs;
			this._name = _name;
		}

		// Token: 0x0600088B RID: 2187 RVA: 0x0011DEA5 File Offset: 0x0011C0A5
		private void mnuRefresh_Click(object sender, EventArgs e)
		{
			this.SearchData();
		}

		// Token: 0x0600088C RID: 2188 RVA: 0x0011DEAF File Offset: 0x0011C0AF
		private void mnuPrint_Click(object sender, EventArgs e)
		{
			this.cmdPrint_Click(this.cmdPrint, e);
		}

		// Token: 0x0600088D RID: 2189 RVA: 0x0011DEC0 File Offset: 0x0011C0C0
		private void mnuDelete_Click(object sender, EventArgs e)
		{
			this.cmdDelete_Click(this.cmdDelete, e);
		}

		// Token: 0x0600088E RID: 2190 RVA: 0x0011DED1 File Offset: 0x0011C0D1
		private void mnuUpdate_Click(object sender, EventArgs e)
		{
			this.cmdUpdate_Click(this.cmdUpdate, e);
		}

		// Token: 0x0600088F RID: 2191 RVA: 0x0011DEE2 File Offset: 0x0011C0E2
		private void mnuInsert_Click(object sender, EventArgs e)
		{
			this.cmdNew_Click(this.cmdNew, e);
		}

		// Token: 0x06000890 RID: 2192 RVA: 0x0011DEF3 File Offset: 0x0011C0F3
		private void txtSTT_KeyPress(object sender, KeyPressEventArgs e)
		{
			Utility.OnlyDigit(e);
		}

		// Token: 0x06000891 RID: 2193 RVA: 0x0011DF00 File Offset: 0x0011C100
		private void grdList_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Delete && Utility.isValidGrid(this.grdList))
			{
				this.cmdDelete_Click(this.cmdDelete, new EventArgs());
			}
		}

		// Token: 0x06000892 RID: 2194 RVA: 0x0011DF40 File Offset: 0x0011C140
		private void InitData()
		{
			if (this.m_blnIsLoadDataAfterLoadingForm)
			{
				this.SearchData();
			}
		}

		// Token: 0x06000893 RID: 2195 RVA: 0x0011DF66 File Offset: 0x0011C166
		private void BasicFlow()
		{
			this.InitUI();
			this.InitData();
		}

		// Token: 0x06000894 RID: 2196 RVA: 0x0011DF78 File Offset: 0x0011C178
		private void AnalyzeArguments(string p_strArgs)
		{
			try
			{
				string[] array = p_strArgs.Split(new char[]
				{
					'|'
				});
				this.m_strListType = array[0];
				if (array.Length > 1)
				{
					this.grdList.RootTable.Columns["VIET_TAT"].Caption = array[1];
					this.lblViettat.Text = array[1];
				}
				DmucKieudmuc kieuDanhMuc = this.m_BusRules.GetKieuDanhMuc(this.m_strListType);
				if (kieuDanhMuc != null)
				{
					this.m_strListName = kieuDanhMuc.TenLoai;
					this.chuakhaibaokieu = false;
				}
				else
				{
					this.m_strListName = string.Format("{0} : {1}", "Chưa khai báo loại danh mục chung", "");
					this.chuakhaibaokieu = true;
				}
				this.Text = this.m_strListName;
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000895 RID: 2197 RVA: 0x0011E064 File Offset: 0x0011C264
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

		// Token: 0x06000896 RID: 2198 RVA: 0x0011E094 File Offset: 0x0011C294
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

		// Token: 0x06000897 RID: 2199 RVA: 0x0011E204 File Offset: 0x0011C404
		private void InsertDataTable()
		{
			try
			{
				if (this.m_dtData != null && this.m_dtData.Columns.Count > 0)
				{
					DataRow dataRow = this.m_dtData.NewRow();
					dataRow[DmucChung.Columns.Ma] = Utility.DoTrim(this.txtMa.Text);
					dataRow[DmucChung.Columns.Ten] = Utility.DoTrim(this.txtTen.Text);
					dataRow[DmucChung.Columns.Loai] = this.m_strListType;
					dataRow[DmucChung.Columns.VietTat] = Utility.DoTrim(this.txtViettat.Text);
					dataRow[DmucChung.Columns.SttHthi] = Convert.ToInt16(this.txtSTT.Text);
					dataRow[DmucChung.Columns.TrangThai] = (this.chkTrangthai.Checked ? 1 : 0);
					dataRow[DmucChung.Columns.TrangthaiMacdinh] = Utility.Bool2byte(this.chkDefault.Checked);
					dataRow[DmucChung.Columns.MotaThem] = Utility.DoTrim(this.txtMotathem.Text);
					dataRow[DmucChung.Columns.NguoiTao] = globalVariables.UserName;
					dataRow[DmucChung.Columns.NgayTao] = globalVariables.SysDate;
					this.m_dtData.Rows.Add(dataRow);
					if (this.chkDefault.Checked)
					{
						foreach (object obj in this.m_dtData.Rows)
						{
							DataRow dataRow2 = (DataRow)obj;
							if (dataRow2[DmucChung.Columns.Ma].ToString() != dataRow[DmucChung.Columns.Ma].ToString())
							{
								dataRow2[DmucChung.Columns.TrangthaiMacdinh] = 0;
							}
						}
					}
					this.m_dtData.AcceptChanges();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi thêm dữ liệu vào lưới: \n" + ex.Message, "Thông báo lỗi");
			}
		}

		// Token: 0x06000898 RID: 2200 RVA: 0x0011E470 File Offset: 0x0011C670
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

		// Token: 0x06000899 RID: 2201 RVA: 0x0011E4E8 File Offset: 0x0011C6E8
		private void UpdateDataTable()
		{
			try
			{
				DataRow dataRow = Utility.FetchOnebyCondition(this.m_dtData, "Ma='" + this.m_strOldCode + "'");
				if (dataRow != null)
				{
					dataRow[DmucChung.Columns.Ten] = Utility.DoTrim(this.txtTen.Text);
					dataRow[DmucChung.Columns.Loai] = this.m_strListType;
					dataRow[DmucChung.Columns.Ma] = Utility.DoTrim(this.txtMa.Text);
					dataRow[DmucChung.Columns.SttHthi] = short.Parse(this.txtSTT.Text);
					dataRow[DmucChung.Columns.TrangThai] = (this.chkTrangthai.Checked ? 1 : 0);
					dataRow[DmucChung.Columns.TrangthaiMacdinh] = Utility.Bool2byte(this.chkDefault.Checked);
					dataRow[DmucChung.Columns.MotaThem] = Utility.DoTrim(this.txtMotathem.Text);
					dataRow[DmucChung.Columns.VietTat] = Utility.DoTrim(this.txtViettat.Text);
					if (this.chkDefault.Checked)
					{
						foreach (object obj in this.m_dtData.Rows)
						{
							DataRow dataRow2 = (DataRow)obj;
							if (dataRow2[DmucChung.Columns.Ma].ToString() != dataRow[DmucChung.Columns.Ma].ToString())
							{
								dataRow2[DmucChung.Columns.TrangthaiMacdinh] = 0;
							}
						}
					}
					this.m_dtData.AcceptChanges();
					this.UpdateSTT((int)short.Parse(this.txtSTT.Text));
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x0600089A RID: 2202 RVA: 0x0011E710 File Offset: 0x0011C910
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

		// Token: 0x0600089B RID: 2203 RVA: 0x0011E828 File Offset: 0x0011CA28
		private void ModifyActButtons()
		{
			if (this.m_blnAllowCurrentCellChanged)
			{
				this.cmdNew.Visible = true;
				this.cmdUpdate.Visible = true;
				this.cmdUpdate.Enabled = Utility.isValidGrid(this.grdList);
				this.cmdPrint.Enabled = Utility.isValidGrid(this.grdList);
				this.cmdSave.Visible = false;
				this.cmdCancel.Text = "Thoát";
				this.cmdCancel.Enabled = true;
				this.mnuInsert.Visible = this.cmdNew.Visible;
				this.mnuUpdate.Visible = this.cmdUpdate.Visible;
				this.mnuInsert.Enabled = this.cmdNew.Enabled;
				this.mnuUpdate.Enabled = this.cmdUpdate.Enabled;
				this.mnuPrint.Enabled = this.cmdPrint.Enabled;
			}
		}

		// Token: 0x0600089C RID: 2204 RVA: 0x0011E92C File Offset: 0x0011CB2C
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
				if (this.m_blnCancel)
				{
					this.m_blnCancel = !flag;
				}
			}
			catch (Exception ex)
			{
			}
			finally
			{
				this.txtMa.Init(this.m_dtData, new List<string>
				{
					DmucChung.Columns.Ma,
					DmucChung.Columns.Ma,
					DmucChung.Columns.Ten
				});
				this.txtTen.Init(this.m_dtData, new List<string>
				{
					DmucChung.Columns.Ten,
					DmucChung.Columns.Ten,
					DmucChung.Columns.Ten
				});
				if (flag && !this.chkAutoNew.Checked)
				{
					this.m_enAct = action.Normal;
					this.ModifyActButtons();
				}
			}
		}

		// Token: 0x0600089D RID: 2205 RVA: 0x0011EA60 File Offset: 0x0011CC60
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

		// Token: 0x0600089E RID: 2206 RVA: 0x0011EAB0 File Offset: 0x0011CCB0
		private DmucChung GetObject()
		{
			DmucChung result;
			try
			{
				DmucChung dmucChung = new DmucChung();
				dmucChung.Ma = Utility.DoTrim(this.txtMa.Text);
				dmucChung.Ten = Utility.DoTrim(this.txtTen.Text);
				dmucChung.Loai = this.m_strListType;
				dmucChung.TrangThai = (int)Utility.Bool2byte(this.chkTrangthai.Checked);
				dmucChung.TrangthaiMacdinh = new byte?(Utility.Bool2byte(this.chkDefault.Checked));
				dmucChung.MotaThem = Utility.DoTrim(this.txtMotathem.Text);
				dmucChung.VietTat = Utility.DoTrim(this.txtViettat.Text);
				if (this.m_enAct == action.Update)
				{
					dmucChung.NguoiSua = globalVariables.UserName;
					dmucChung.NgaySua = new DateTime?(globalVariables.SysDate);
				}
				else
				{
					dmucChung.NguoiTao = globalVariables.UserName;
					dmucChung.NgayTao = new DateTime?(globalVariables.SysDate);
				}
				dmucChung.SttHthi = (int)short.Parse(this.txtSTT.Text);
				result = dmucChung;
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi xảy ra khi đóng gói dữ liệu vào DataTable để gửi lên Webservice\n" + ex.Message, "Thông báo");
				result = null;
			}
			return result;
		}

		// Token: 0x0600089F RID: 2207 RVA: 0x0011EC0C File Offset: 0x0011CE0C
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
					this.m_BusRules.InsertList(this.GetObject(), this.m_intOldOrder, ref text);
					if (text == ActionResult.Success.ToString())
					{
						this.m_blnAllowCurrentCellChanged = true;
						this.InsertDataTable();
						this.UpdateSTT(this.m_intOldOrder);
						Utility.GonewRowJanus(this.grdList, DmucChung.Columns.Ma, this.txtMa.Text.Trim());
						this.m_intCurrIdx = this.grdList.CurrentRow.Position;
						this.PerformCancelAction();
						Utility.SetMsg(this.lblMsg, "Thêm mới " + this.m_strListName + " thành công", false);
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

		// Token: 0x060008A0 RID: 2208 RVA: 0x0011EDF8 File Offset: 0x0011CFF8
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
						Utility.SetMsg(this.lblMsg, "Cập nhật " + this.m_strListName + " thành công!", false);
						this.UpdateDataTable();
						Utility.GonewRowJanus(this.grdList, DmucChung.Columns.Ma, this.txtMa.Text.Trim());
						this.PerformCancelAction();
					}
					else
					{
						if (a == ActionResult.ExistedRecord.ToString())
						{
							Utility.SetMsg(this.lblMsg, string.Concat(new string[]
							{
								"Mã ",
								this.m_strListName,
								"(",
								this.txtMa.Text,
								") đã được sử dụng. Đề nghị bạn nhập mã khác!"
							}), true);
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

		// Token: 0x060008A1 RID: 2209 RVA: 0x0011EFB0 File Offset: 0x0011D1B0
		private bool PerformDeleteAct()
		{
			bool result;
			try
			{
				string text = "";
				string str = string.Concat(new string[]
				{
					this.m_strListName,
					" (",
					this.txtMa.Text.Trim(),
					"-",
					this.txtTen.Text.Trim(),
					")"
				});
				if (!Utility.AcceptQuestion("Bạn có muốn xóa " + str + " hay không?", "Xác nhận trước khi xóa danh mục", true))
				{
					result = false;
				}
				else
				{
					this.m_BusRules.DeleteList(this.txtMa.Text.Trim(), this.loaidanhmuc, ref text);
					if (text == ActionResult.Success.ToString())
					{
						this.RemoveRowfromDataTable(this.txtMa.Text.Trim());
						Utility.SetMsg(this.lblMsg, "Đã xóa " + str + " thành công ?", false);
					}
					else if (text == ActionResult.Exception.ToString())
					{
						Utility.ShowMsg(text);
						return false;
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

		// Token: 0x060008A2 RID: 2210 RVA: 0x0011F11C File Offset: 0x0011D31C
		private void RemoveRowfromDataTable(string Ma)
		{
			try
			{
				DataRow dataRow = Utility.FetchOnebyCondition(this.m_dtData, "Ma='" + Ma + "'");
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

		// Token: 0x060008A3 RID: 2211 RVA: 0x0011F188 File Offset: 0x0011D388
		public void SearchData()
		{
			try
			{
				this.m_dtData = this.m_BusRules.dsGetList(this.m_strListType).Tables[0];
				if (this.m_dtData == null)
				{
					Utility.ShowMsg("Có lỗi khi tìm kiếm dữ liệu:\n", "Thông báo");
				}
				this.txtMa.Init(this.m_dtData, new List<string>
				{
					DmucChung.Columns.Ma,
					DmucChung.Columns.Ma,
					DmucChung.Columns.Ma
				});
				this.txtTen.Init(this.m_dtData, new List<string>
				{
					DmucChung.Columns.Ten,
					DmucChung.Columns.Ten,
					DmucChung.Columns.Ten
				});
				Utility.SetDataSourceForDataGridEx(this.grdList, this.m_dtData, true, true, "1=1", "STT_HTHI,TEN");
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

		// Token: 0x060008A4 RID: 2212 RVA: 0x0011F2FC File Offset: 0x0011D4FC
		private void EnableDataRegion(bool isEnable)
		{
			this.txtMa.Enabled = isEnable;
			this.txtTen.Enabled = isEnable;
			this.txtSTT.Enabled = isEnable;
			this.txtViettat.Enabled = isEnable;
			this.chkTrangthai.Enabled = isEnable;
			this.chkDefault.Enabled = isEnable;
			this.txtMotathem.Enabled = isEnable;
		}

		// Token: 0x060008A5 RID: 2213 RVA: 0x0011F368 File Offset: 0x0011D568
		private void ResetDataRegion()
		{
			this.txtMa.Text = "";
			this.txtTen.Text = "";
			this.txtSTT.Text = "";
			this.txtViettat.Clear();
			this.txtMotathem.Text = "";
			this.chkDefault.Checked = false;
			this.chkTrangthai.Checked = true;
		}

		// Token: 0x060008A6 RID: 2214 RVA: 0x0011F3E0 File Offset: 0x0011D5E0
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

		// Token: 0x060008A7 RID: 2215 RVA: 0x0011F468 File Offset: 0x0011D668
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

		// Token: 0x060008A8 RID: 2216 RVA: 0x0011F4F8 File Offset: 0x0011D6F8
		private void DMUC_DCHUNG_Load(object sender, EventArgs e)
		{
			try
			{
				if (!this.m_blnHasLoad)
				{
					this.BasicFlow();
					this.grdList.Focus();
					this.m_blnHasLoad = true;
					if (this.SaveAs)
					{
						this.cmdNew_Click(this.cmdNew, new EventArgs());
						this.txtTen.Text = this._name;
						this.txtMa.Focus();
					}
					this.cmdDelete.Visible = globalVariables.IsAdmin;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060008A9 RID: 2217 RVA: 0x0011F59C File Offset: 0x0011D79C
		private void DMUC_DCHUNG_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x060008AA RID: 2218 RVA: 0x0011F720 File Offset: 0x0011D920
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
								this.txtMa._Text = currentDataRow[DmucChung.Columns.Ma].ToString();
								this.txtTen._Text = currentDataRow[DmucChung.Columns.Ten].ToString();
								this.txtViettat.Text = currentDataRow[DmucChung.Columns.VietTat].ToString();
								this.txtSTT.Text = currentDataRow[DmucChung.Columns.SttHthi].ToString();
								this.chkDefault.Checked = Utility.Byte2Bool(currentDataRow[DmucChung.Columns.TrangthaiMacdinh]);
								this.chkTrangthai.Checked = (currentDataRow[DmucChung.Columns.TrangThai].ToString() == "1");
								this.txtMotathem.Text = currentDataRow[DmucChung.Columns.MotaThem].ToString();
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

		// Token: 0x060008AB RID: 2219 RVA: 0x0011F8DC File Offset: 0x0011DADC
		private void cmdSave_Click(object sender, EventArgs e)
		{
			if (this.chuakhaibaokieu)
			{
				Utility.ShowMsg("Chưa khai báo kiểu danh mục dùng chung", "Cảnh báo", MessageBoxIcon.Exclamation);
			}
			else
			{
				this.PerformAction();
			}
		}

		// Token: 0x060008AC RID: 2220 RVA: 0x0011F914 File Offset: 0x0011DB14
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

		// Token: 0x060008AD RID: 2221 RVA: 0x0011F94C File Offset: 0x0011DB4C
		private void cmdNew_Click(object sender, EventArgs e)
		{
			this.m_enAct = action.Insert;
			this.SubFlow1_StartInsertAct();
		}

		// Token: 0x060008AE RID: 2222 RVA: 0x0011F960 File Offset: 0x0011DB60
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

		// Token: 0x060008AF RID: 2223 RVA: 0x0011F9B7 File Offset: 0x0011DBB7
		private void cmdDelete_Click(object sender, EventArgs e)
		{
			this.m_enAct = action.Delete;
			this.PerformAction();
		}

		// Token: 0x060008B0 RID: 2224 RVA: 0x0011F9C8 File Offset: 0x0011DBC8
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			this.PerformCancelAction();
			this.SearchData();
		}

		// Token: 0x060008B1 RID: 2225 RVA: 0x0011F9DC File Offset: 0x0011DBDC
		private void cmdPrint_Click(object sender, EventArgs e)
		{
			try
			{
			}
			catch
			{
			}
		}

		// Token: 0x060008B2 RID: 2226 RVA: 0x0011FA04 File Offset: 0x0011DC04
		private void window_Closed(object sender, EventArgs e)
		{
		}

		// Token: 0x04000FFD RID: 4093
		private const string _CANCEL = "Hủy";

		// Token: 0x04000FFE RID: 4094
		private const string _THOAT = "Thoát";

		// Token: 0x04000FFF RID: 4095
		private DMUC_CHUNG_BUSRULE m_BusRules = new DMUC_CHUNG_BUSRULE();

		// Token: 0x04001000 RID: 4096
		private string m_strListType = "";

		// Token: 0x04001001 RID: 4097
		private string m_strListName = string.Empty;

		// Token: 0x04001002 RID: 4098
		private bool m_blnIsLoadDataAfterLoadingForm = true;

		// Token: 0x04001003 RID: 4099
		private List<string> m_lstHeaders = new List<string>();

		// Token: 0x04001004 RID: 4100
		private DataTable m_dtData = null;

		// Token: 0x04001005 RID: 4101
		private action m_enAct = action.Normal;

		// Token: 0x04001006 RID: 4102
		private string m_strOldCode = "";

		// Token: 0x04001007 RID: 4103
		private int m_intOldOrder = 0;

		// Token: 0x04001008 RID: 4104
		private CallAction _callAct = CallAction.FromMenu;

		// Token: 0x04001009 RID: 4105
		public bool m_blnCancel = true;

		// Token: 0x0400100A RID: 4106
		public bool m_blnHasLoad = false;

		// Token: 0x0400100B RID: 4107
		private bool m_blnAllowCurrentCellChanged = true;

		// Token: 0x0400100C RID: 4108
		private int m_intCurrIdx = 0;

		// Token: 0x0400100D RID: 4109
		private bool SaveAs = false;

		// Token: 0x0400100E RID: 4110
		private string _name = "";

		// Token: 0x0400100F RID: 4111
		private string loaidanhmuc = "";

		// Token: 0x04001010 RID: 4112
		private bool chuakhaibaokieu = true;
	}
}
