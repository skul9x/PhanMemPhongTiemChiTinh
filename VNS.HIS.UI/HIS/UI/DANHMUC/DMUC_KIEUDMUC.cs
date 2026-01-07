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
	// Token: 0x0200007F RID: 127
	public partial class DMUC_KIEUDMUC : Form
	{
		// Token: 0x060008B5 RID: 2229 RVA: 0x00121380 File Offset: 0x0011F580
		public DMUC_KIEUDMUC()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.InitEvents();
		}

		// Token: 0x060008B6 RID: 2230 RVA: 0x00121408 File Offset: 0x0011F608
		private void InitEvents()
		{
			try
			{
				base.Load += this.DMUC_KIEUDMUC_Load;
				base.KeyDown += this.DMUC_KIEUDMUC_KeyDown;
				this.grdList.SelectionChanged += this.grdList_SelectionChanged;
				this.grdList.KeyDown += this.grdList_KeyDown;
				this.grdList.UpdatingCell += this.grdList_UpdatingCell;
				this.cmdNew.Click += this.cmdNew_Click;
				this.cmdDelete.Click += this.cmdDelete_Click;
				this.cmdSave.Click += this.cmdSave_Click;
				this.cmdPrint.Click += this.cmdPrint_Click;
				this.cmdCancel.Click += this.cmdCancel_Click;
				this.cmdUpdate.Click += this.cmdUpdate_Click;
				this.mnuInsert.Click += this.mnuInsert_Click;
				this.mnuUpdate.Click += this.mnuUpdate_Click;
				this.mnuDelete.Click += this.mnuDelete_Click;
				this.mnuPrint.Click += this.mnuPrint_Click;
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060008B7 RID: 2231 RVA: 0x0012159C File Offset: 0x0011F79C
		private void grdList_UpdatingCell(object sender, UpdatingCellEventArgs e)
		{
			try
			{
				if (e.Column.Key == DmucKieudmuc.Columns.TenLoai)
				{
					new Update(DmucKieudmuc.Schema).Set(DmucKieudmuc.Columns.TenLoai).EqualTo(e.Value).Where(DmucKieudmuc.Columns.Id).IsEqualTo(Utility.Int32Dbnull(Utility.getValueOfGridCell(this.grdList, DmucKieudmuc.Columns.Id))).Execute();
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x060008B8 RID: 2232 RVA: 0x00121638 File Offset: 0x0011F838
		private void mnuPrint_Click(object sender, EventArgs e)
		{
			this.cmdPrint_Click(this.cmdPrint, e);
		}

		// Token: 0x060008B9 RID: 2233 RVA: 0x00121649 File Offset: 0x0011F849
		private void mnuDelete_Click(object sender, EventArgs e)
		{
			this.cmdDelete_Click(this.cmdDelete, e);
		}

		// Token: 0x060008BA RID: 2234 RVA: 0x0012165A File Offset: 0x0011F85A
		private void mnuUpdate_Click(object sender, EventArgs e)
		{
			this.cmdUpdate_Click(this.cmdUpdate, e);
		}

		// Token: 0x060008BB RID: 2235 RVA: 0x0012166B File Offset: 0x0011F86B
		private void mnuInsert_Click(object sender, EventArgs e)
		{
			this.cmdNew_Click(this.cmdNew, e);
		}

		// Token: 0x060008BC RID: 2236 RVA: 0x0012167C File Offset: 0x0011F87C
		private void txtSTT_KeyPress(object sender, KeyPressEventArgs e)
		{
			Utility.OnlyDigit(e);
		}

		// Token: 0x060008BD RID: 2237 RVA: 0x00121688 File Offset: 0x0011F888
		private void grdList_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Delete && Utility.isValidGrid(this.grdList))
			{
				this.cmdDelete_Click(this.cmdDelete, new EventArgs());
			}
		}

		// Token: 0x060008BE RID: 2238 RVA: 0x001216C8 File Offset: 0x0011F8C8
		private void InitData()
		{
			if (this.m_blnIsLoadDataAfterLoadingForm)
			{
				this.SearchData();
			}
		}

		// Token: 0x060008BF RID: 2239 RVA: 0x001216EE File Offset: 0x0011F8EE
		private void BasicFlow()
		{
			this.InitUI();
			this.InitData();
		}

		// Token: 0x060008C0 RID: 2240 RVA: 0x00121700 File Offset: 0x0011F900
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

		// Token: 0x060008C1 RID: 2241 RVA: 0x00121730 File Offset: 0x0011F930
		private bool IsValidInputData()
		{
			bool result;
			try
			{
				Utility.SetMsg(this.lblMsg, "", false);
				if (this.txtMa.Text.Trim() == string.Empty)
				{
					Utility.SetMsg(this.lblMsg, "Bạn cần nhập mã kiểu danh mục", true);
					this.txtMa.Focus();
					result = false;
				}
				else if (this.txtTen.Text.Trim() == string.Empty)
				{
					Utility.SetMsg(this.lblMsg, "Bạn cần nhập tên kiểu danh mục", true);
					this.txtTen.Focus();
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

		// Token: 0x060008C2 RID: 2242 RVA: 0x001217F8 File Offset: 0x0011F9F8
		private void InsertDataTable()
		{
			try
			{
				if (this.m_dtData != null && this.m_dtData.Columns.Count > 0)
				{
					DataRow dataRow = this.m_dtData.NewRow();
					dataRow[DmucKieudmuc.Columns.Id] = this._item.Id;
					dataRow[DmucKieudmuc.Columns.MaLoai] = Utility.DoTrim(this.txtMa.Text);
					dataRow[DmucKieudmuc.Columns.TenLoai] = Utility.DoTrim(this.txtTen.Text);
					dataRow[DmucKieudmuc.Columns.TrangThai] = (this.chkTrangthai.Checked ? 1 : 0);
					dataRow[DmucKieudmuc.Columns.DungChung] = (this.chkdungchung.Checked ? 1 : 0);
					dataRow[DmucKieudmuc.Columns.MotaThem] = Utility.DoTrim(this.txtMotathem.Text);
					dataRow[DmucKieudmuc.Columns.NguoiTao] = globalVariables.UserName;
					dataRow[DmucKieudmuc.Columns.NgayTao] = globalVariables.SysDate;
					this.m_dtData.Rows.Add(dataRow);
					this.m_dtData.AcceptChanges();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi thêm dữ liệu vào lưới: \n" + ex.Message, "Thông báo lỗi");
			}
		}

		// Token: 0x060008C3 RID: 2243 RVA: 0x00121978 File Offset: 0x0011FB78
		private void UpdateDataTable()
		{
			try
			{
				DataRow dataRow = Utility.FetchOnebyCondition(this.m_dtData, "ID='" + Utility.DoTrim(this.txtID.Text) + "'");
				if (dataRow != null)
				{
					dataRow[DmucKieudmuc.Columns.MaLoai] = Utility.DoTrim(this.txtMa.Text);
					dataRow[DmucKieudmuc.Columns.TenLoai] = Utility.DoTrim(this.txtTen.Text);
					dataRow[DmucKieudmuc.Columns.TrangThai] = (this.chkTrangthai.Checked ? 1 : 0);
					dataRow[DmucKieudmuc.Columns.DungChung] = (this.chkdungchung.Checked ? 1 : 0);
					dataRow[DmucKieudmuc.Columns.MotaThem] = Utility.DoTrim(this.txtMotathem.Text);
					dataRow[DmucKieudmuc.Columns.NguoiSua] = globalVariables.UserName;
					dataRow[DmucKieudmuc.Columns.NgaySua] = globalVariables.SysDate;
					this.m_dtData.AcceptChanges();
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060008C4 RID: 2244 RVA: 0x00121AB8 File Offset: 0x0011FCB8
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

		// Token: 0x060008C5 RID: 2245 RVA: 0x00121BD0 File Offset: 0x0011FDD0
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

		// Token: 0x060008C6 RID: 2246 RVA: 0x00121D28 File Offset: 0x0011FF28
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

		// Token: 0x060008C7 RID: 2247 RVA: 0x00121DC4 File Offset: 0x0011FFC4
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

		// Token: 0x060008C8 RID: 2248 RVA: 0x00121E14 File Offset: 0x00120014
		private DmucKieudmuc GetObject()
		{
			DmucKieudmuc result;
			try
			{
				DmucKieudmuc dmucKieudmuc = new DmucKieudmuc();
				if (this.m_enAct == action.Update)
				{
					dmucKieudmuc.Id = Utility.Int32Dbnull(this.txtID.Text, 0);
				}
				dmucKieudmuc.MaLoai = Utility.DoTrim(this.txtMa.Text);
				dmucKieudmuc.TenLoai = Utility.DoTrim(this.txtTen.Text);
				dmucKieudmuc.DungChung = new byte?(Convert.ToByte(this.chkdungchung.Checked ? 1 : 0));
				dmucKieudmuc.TrangThai = Convert.ToByte(this.chkTrangthai.Checked ? 1 : 0);
				dmucKieudmuc.MotaThem = Utility.DoTrim(this.txtMotathem.Text);
				if (this.m_enAct == action.Update)
				{
					dmucKieudmuc.NguoiSua = globalVariables.UserName;
					dmucKieudmuc.NgaySua = new DateTime?(globalVariables.SysDate);
				}
				else
				{
					dmucKieudmuc.NguoiTao = globalVariables.UserName;
					dmucKieudmuc.NgayTao = globalVariables.SysDate;
				}
				result = dmucKieudmuc;
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi xảy ra khi đóng gói dữ liệu vào DataTable để gửi lên Webservice\n" + ex.Message, "Thông báo");
				result = null;
			}
			return result;
		}

		// Token: 0x060008C9 RID: 2249 RVA: 0x00121F6C File Offset: 0x0012016C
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
					string text = "";
					this._item = this.GetObject();
					this.m_BusRules.InsertList(this._item, ref text);
					if (text == ActionResult.Success.ToString())
					{
						this.m_blnAllowCurrentCellChanged = true;
						this.InsertDataTable();
						this.txtID.Text = this._item.Id.ToString();
						Utility.GonewRowJanus(this.grdList, DmucKieudmuc.Columns.Id, this.txtID.Text.Trim());
						this.m_intCurrIdx = this.grdList.CurrentRow.Position;
						this.PerformCancelAction();
						Utility.SetMsg(this.lblMsg, "Thêm mới kiểu danh mục thành công", false);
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
							Utility.SetMsg(this.lblMsg, "Mã kiểu danh mục đã được sử dụng. Đề nghị bạn nhập mã khác!", true);
							this.txtMa.Focus();
							return false;
						}
						if (text == ActionResult.Exception.ToString())
						{
							Utility.ShowMsg("Lỗi khi thực hiện thêm mới kiểu danh mục\n" + text, "Thông báo");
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

		// Token: 0x060008CA RID: 2250 RVA: 0x0012211C File Offset: 0x0012031C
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
					this.m_BusRules.UpdateList(this.GetObject(), this.m_strOldCode, ref a);
					if (a == ActionResult.Success.ToString())
					{
						this.m_blnAllowCurrentCellChanged = true;
						Utility.SetMsg(this.lblMsg, "Cập nhật kiểu danh mục thành công!", false);
						this.UpdateDataTable();
						Utility.GonewRowJanus(this.grdList, DmucKieudmuc.Columns.Id, this.txtID.Text.Trim());
						this.PerformCancelAction();
					}
					else
					{
						if (a == ActionResult.ExistedRecord.ToString())
						{
							Utility.SetMsg(this.lblMsg, "Mã kiểu danh mục đã được sử dụng. Đề nghị bạn nhập mã khác!", true);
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

		// Token: 0x060008CB RID: 2251 RVA: 0x00122280 File Offset: 0x00120480
		private bool PerformDeleteAct()
		{
			bool result;
			try
			{
				string str = string.Concat(new string[]
				{
					"kiểu danh mục (",
					this.txtMa.Text.Trim(),
					"-",
					this.txtTen.Text.Trim(),
					")"
				});
				int id = Utility.Int32Dbnull(Utility.getValueOfGridCell(this.grdList, DmucKieudmuc.IdColumn.ColumnName), 0);
				if (!Utility.AcceptQuestion("Bạn có muốn xóa " + str + " hay không?", "Xác nhận trước khi xóa danh mục", true))
				{
					result = false;
				}
				else
				{
					ActionResult actionResult = this.m_BusRules.DeleteList(id, this.txtMa.Text.Trim());
					if (actionResult == ActionResult.Success)
					{
						this.RemoveRowfromDataTable(id);
						Utility.SetMsg(this.lblMsg, "Đã xóa " + str + " thành công ?", false);
					}
					else
					{
						if (actionResult == ActionResult.DataHasUsedinAnotherTable)
						{
							Utility.ShowMsg("Đã có dữ liệu của danh mục này trong bảng Danh mục dùng chung nên bạn không thể xóa.\n Chú ý: Muốn xóa bạn cần vào xóa hết dữ liệu danh mục liên quan đến kiểu danh mục này trước.");
							return false;
						}
						if (actionResult == ActionResult.Exception)
						{
							Utility.ShowMsg("Lỗi khi xóa kiểu danh mục");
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

		// Token: 0x060008CC RID: 2252 RVA: 0x001223F4 File Offset: 0x001205F4
		private void RemoveRowfromDataTable(int ID)
		{
			try
			{
				DataRow dataRow = Utility.FetchOnebyCondition(this.m_dtData, "ID=" + ID);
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

		// Token: 0x060008CD RID: 2253 RVA: 0x00122460 File Offset: 0x00120660
		public void SearchData()
		{
			try
			{
				this.m_dtData = this.m_BusRules.dsGetList().Tables[0];
				if (this.m_dtData == null)
				{
					Utility.ShowMsg("Có lỗi khi tìm kiếm dữ liệu:\n", "Thông báo");
				}
				Utility.SetDataSourceForDataGridEx(this.grdList, this.m_dtData, true, true, "1=1", "MA_LOAI");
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

		// Token: 0x060008CE RID: 2254 RVA: 0x0012253C File Offset: 0x0012073C
		private void EnableDataRegion(bool isEnable)
		{
			this.txtMa.Enabled = isEnable;
			this.txtTen.Enabled = isEnable;
			this.chkTrangthai.Enabled = isEnable;
			this.txtMotathem.Enabled = isEnable;
			this.chkdungchung.Enabled = isEnable;
		}

		// Token: 0x060008CF RID: 2255 RVA: 0x0012258C File Offset: 0x0012078C
		private void ResetDataRegion()
		{
			this.txtMa.Text = "Tự sinh";
			this.txtMa.Text = "";
			this.txtTen.Text = "";
			this.txtMotathem.Text = "";
			this.chkTrangthai.Checked = true;
			this.chkdungchung.Checked = true;
		}

		// Token: 0x060008D0 RID: 2256 RVA: 0x001225F8 File Offset: 0x001207F8
		private void SubFlow1_StartInsertAct()
		{
			try
			{
				Utility.SetMsg(this.lblMsg, "", false);
				this.m_blnAllowCurrentCellChanged = false;
				this.EnableDataRegion(true);
				this.ResetDataRegion();
				this.ModifyActButtons_Insert_Update();
				this.txtMa.Focus();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060008D1 RID: 2257 RVA: 0x0012265C File Offset: 0x0012085C
		private void SubFlow2_StartUpdateAct()
		{
			try
			{
				Utility.SetMsg(this.lblMsg, "", false);
				this.m_blnAllowCurrentCellChanged = false;
				this.m_enAct = action.Update;
				this.EnableDataRegion(true);
				this.m_strOldCode = this.txtMa.Text.Trim();
				this.ModifyActButtons_Insert_Update();
				this.txtTen.Focus();
			}
			catch
			{
			}
		}

		// Token: 0x060008D2 RID: 2258 RVA: 0x001226D8 File Offset: 0x001208D8
		private void DMUC_KIEUDMUC_Load(object sender, EventArgs e)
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

		// Token: 0x060008D3 RID: 2259 RVA: 0x0012272C File Offset: 0x0012092C
		private void DMUC_KIEUDMUC_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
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

		// Token: 0x060008D4 RID: 2260 RVA: 0x00122898 File Offset: 0x00120A98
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
								this.txtID.Text = currentDataRow[DmucKieudmuc.Columns.Id].ToString();
								this.txtMa.Text = currentDataRow[DmucKieudmuc.Columns.MaLoai].ToString();
								this.txtTen.Text = currentDataRow[DmucKieudmuc.Columns.TenLoai].ToString();
								this.chkTrangthai.Checked = (currentDataRow[DmucKieudmuc.Columns.TrangThai].ToString() == "1");
								this.chkdungchung.Checked = (currentDataRow[DmucKieudmuc.Columns.DungChung].ToString() == "1");
								this.txtMotathem.Text = currentDataRow[DmucKieudmuc.Columns.MotaThem].ToString();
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

		// Token: 0x060008D5 RID: 2261 RVA: 0x00122A48 File Offset: 0x00120C48
		private void cmdSave_Click(object sender, EventArgs e)
		{
			this.PerformAction();
		}

		// Token: 0x060008D6 RID: 2262 RVA: 0x00122A54 File Offset: 0x00120C54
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

		// Token: 0x060008D7 RID: 2263 RVA: 0x00122A8C File Offset: 0x00120C8C
		private void cmdNew_Click(object sender, EventArgs e)
		{
			this.m_enAct = action.Insert;
			this.SubFlow1_StartInsertAct();
		}

		// Token: 0x060008D8 RID: 2264 RVA: 0x00122AA0 File Offset: 0x00120CA0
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

		// Token: 0x060008D9 RID: 2265 RVA: 0x00122AF7 File Offset: 0x00120CF7
		private void cmdDelete_Click(object sender, EventArgs e)
		{
			this.m_enAct = action.Delete;
			this.PerformAction();
		}

		// Token: 0x060008DA RID: 2266 RVA: 0x00122B08 File Offset: 0x00120D08
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			this.PerformCancelAction();
			this.SearchData();
		}

		// Token: 0x060008DB RID: 2267 RVA: 0x00122B1C File Offset: 0x00120D1C
		private void cmdPrint_Click(object sender, EventArgs e)
		{
			try
			{
				if (Utility.isValidGrid(this.grdList))
				{
					DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(Utility.sDbnull(Utility.getValueOfGridCell(this.grdList, DmucKieudmuc.Columns.MaLoai), ""));
					dmuc_DCHUNG.ShowDialog();
				}
			}
			catch
			{
			}
		}

		// Token: 0x0400103A RID: 4154
		private const string _CANCEL = "Hủy";

		// Token: 0x0400103B RID: 4155
		private const string _THOAT = "Thoát";

		// Token: 0x0400103C RID: 4156
		private DMUC_KIEUDMUC_BUSRULE m_BusRules = new DMUC_KIEUDMUC_BUSRULE();

		// Token: 0x0400103D RID: 4157
		private bool m_blnIsLoadDataAfterLoadingForm = true;

		// Token: 0x0400103E RID: 4158
		private List<string> m_lstHeaders = new List<string>();

		// Token: 0x0400103F RID: 4159
		private DataTable m_dtData = null;

		// Token: 0x04001040 RID: 4160
		private action m_enAct = action.Normal;

		// Token: 0x04001041 RID: 4161
		private string m_strOldCode = "";

		// Token: 0x04001042 RID: 4162
		public bool m_blnHasLoad = false;

		// Token: 0x04001043 RID: 4163
		private bool m_blnAllowCurrentCellChanged = true;

		// Token: 0x04001044 RID: 4164
		private int m_intCurrIdx = 0;

		// Token: 0x04001045 RID: 4165
		private DmucKieudmuc _item = new DmucKieudmuc();
	}
}
