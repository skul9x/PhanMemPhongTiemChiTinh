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
using Janus.Windows.UI.Dock;
using MaskedTextBox;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.Libs;

namespace VNS.HIS.UI.THANHTOAN
{
	// Token: 0x0200011F RID: 287
	public partial class frm_PhanbotientheoPTTT : Form
	{
		// Token: 0x06001E37 RID: 7735 RVA: 0x003B3FE0 File Offset: 0x003B21E0
		public frm_PhanbotientheoPTTT(int v_Payment_Id)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.v_Payment_Id = v_Payment_Id;
			this.InitEvents();
			this.setProperties();
		}

		// Token: 0x06001E38 RID: 7736 RVA: 0x003B405C File Offset: 0x003B225C
		private void InitEvents()
		{
			this.cmdExit.Click += this.cmdExit_Click;
			base.Load += this.frm_PhanbotientheoPTTT_Load;
			base.KeyDown += this.frm_PhanbotientheoPTTT_KeyDown;
			this.cmdAccept.Click += this.cmdAccept_Click;
			this.grdList.KeyDown += this.grdList_KeyDown;
			this.grdList.UpdatingCell += this.grdList_UpdatingCell;
			this.txtSotien.KeyDown += this.txtSotien_KeyDown;
		}

		// Token: 0x06001E39 RID: 7737 RVA: 0x003B4108 File Offset: 0x003B2308
		private void txtSotien_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				if (e.KeyCode == Keys.Return || (e.Control && e.KeyCode == Keys.A) || (e.Control && e.KeyCode == Keys.C))
				{
					if (this.txtPttt.myCode == "-1")
					{
						this.txtPttt.Focus();
						this.txtPttt.SelectAll();
					}
					else if (e.KeyCode == Keys.Return)
					{
						string myCode = this.txtPttt.myCode;
						decimal num = Utility.DecimaltoDbnull(this.txtSotien.Text, 0);
						if (num > 0m)
						{
							DataRow[] array = this.m_dtData.Select("ma_pttt='" + myCode + "'");
							if (array.Length > 0)
							{
								array[0]["so_tien"] = num;
							}
							this.m_dtData.AcceptChanges();
							this.txtSotien.Text = "";
							this.txtPttt.SetCode("-1");
							this.txtPttt.Focus();
							this.txtPttt.SelectAll();
						}
					}
					else if (e.Control && e.KeyCode == Keys.C)
					{
						string myCode = this.txtPttt.myCode;
						decimal num = Utility.DecimaltoDbnull(this.txtTongtien.Text);
						decimal d = 0m;
						DataRow[] array = this.m_dtData.Select("ma_pttt<>'" + myCode + "'");
						if (array.Length > 0)
						{
							d = Utility.DecimaltoDbnull(array.CopyToDataTable<DataRow>().Compute("SUM(so_tien)", "1=1"), 0);
						}
						decimal num2 = Utility.DecimaltoDbnull(num, 0) - d;
						array = this.m_dtData.Select("ma_pttt='" + myCode + "'");
						if (array.Length > 0)
						{
							array[0]["so_tien"] = num2;
						}
						this.m_dtData.AcceptChanges();
						this.txtPttt.SetCode("-1");
					}
					else if (e.Control && e.KeyCode == Keys.A)
					{
						string myCode = this.txtPttt.myCode;
						decimal num = Utility.DecimaltoDbnull(this.txtTongtien.Text);
						foreach (object obj in this.m_dtData.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							if (Utility.sDbnull(dataRow["ma_pttt"], "") != myCode)
							{
								dataRow["so_tien"] = 0;
							}
							else
							{
								dataRow["so_tien"] = num;
							}
						}
						this.m_dtData.AcceptChanges();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
			finally
			{
				this.CheckSum();
			}
		}

		// Token: 0x06001E3A RID: 7738 RVA: 0x003B44F0 File Offset: 0x003B26F0
		private void grdList_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				if (Utility.isValidGrid(this.grdList))
				{
					if (e.Control && e.KeyCode == Keys.C)
					{
						string valueFromGridColumn = Utility.GetValueFromGridColumn(this.grdList, "ma_pttt");
						decimal num = Utility.DecimaltoDbnull(this.txtTongtien.Text);
						decimal d = 0m;
						DataRow[] array = this.m_dtData.Select("ma_pttt<>'" + valueFromGridColumn + "'");
						if (array.Length > 0)
						{
							d = Utility.DecimaltoDbnull(array.CopyToDataTable<DataRow>().Compute("SUM(so_tien)", "1=1"), 0);
						}
						decimal num2 = Utility.DecimaltoDbnull(num, 0) - d;
						array = this.m_dtData.Select("ma_pttt='" + valueFromGridColumn + "'");
						if (array.Length > 0)
						{
							array[0]["so_tien"] = num2;
						}
						this.m_dtData.AcceptChanges();
					}
					else if (e.Control && e.KeyCode == Keys.A)
					{
						string valueFromGridColumn = Utility.GetValueFromGridColumn(this.grdList, "ma_pttt");
						decimal num = Utility.DecimaltoDbnull(this.txtTongtien.Text);
						foreach (object obj in this.m_dtData.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							if (Utility.sDbnull(dataRow["ma_pttt"], "") != valueFromGridColumn)
							{
								dataRow["so_tien"] = 0;
							}
							else
							{
								dataRow["so_tien"] = num;
							}
						}
						this.m_dtData.AcceptChanges();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
			finally
			{
				this.CheckSum();
			}
		}

		// Token: 0x06001E3B RID: 7739 RVA: 0x003B4790 File Offset: 0x003B2990
		private void grdList_UpdatingCell(object sender, UpdatingCellEventArgs e)
		{
			try
			{
				if (Utility.isValidGrid(this.grdList))
				{
					if (e.Column.Key == "so_tien")
					{
						this.errorProvider1.SetError(this.txtTongtien, "");
						string valueFromGridColumn = Utility.GetValueFromGridColumn(this.grdList, "ma_pttt");
						decimal num = Utility.DecimaltoDbnull(this.txtTongtien.Text);
						decimal d = 0m;
						DataRow[] array = this.m_dtData.Select("ma_pttt<>'" + valueFromGridColumn + "'");
						if (array.Length > 0)
						{
							d = Utility.DecimaltoDbnull(array.CopyToDataTable<DataRow>().Compute("SUM(so_tien)", "1=1"), 0);
						}
						if (d + Utility.DecimaltoDbnull(e.Value) > Utility.DecimaltoDbnull(num, 0))
						{
							this.errorProvider1.SetError(this.txtTongtien, "Tổng tiền phân bổ theo các phương thức thanh toán cần phải bằng tổng tiền thanh toán. Mời bạn kiểm tra lại");
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06001E3C RID: 7740 RVA: 0x003B48E0 File Offset: 0x003B2AE0
		private void CheckSum()
		{
			this.errorProvider1.SetError(this.txtTongtien, "");
			if (Utility.DecimaltoDbnull(this.m_dtData.Compute("SUM(so_tien)", "1=1"), 0) != Utility.DecimaltoDbnull(this.txtTongtien.Text, 0))
			{
				this.errorProvider1.SetError(this.txtTongtien, "Tổng tiền phân bổ theo các phương thức thanh toán cần phải bằng tổng tiền thanh toán. Mời bạn kiểm tra lại");
			}
		}

		// Token: 0x06001E3D RID: 7741 RVA: 0x003B4960 File Offset: 0x003B2B60
		private void cmdAccept_Click(object sender, EventArgs e)
		{
			if (this.m_dtData.Select("so_tien<0").Length > 0 || Utility.DecimaltoDbnull(this.m_dtData.Compute("SUM(so_tien)", "1=1"), 0) != Utility.DecimaltoDbnull(this.txtTongtien.Text, 0))
			{
				this.errorProvider1.SetError(this.txtTongtien, "Tổng tiền phân bổ theo các phương thức thanh toán cần phải bằng tổng tiền thanh toán và tiền PTTT không được phép chứa giá trị nhỏ hơn không. Mời bạn kiểm tra lại");
			}
			else
			{
				string message = "";
				if (this._THANHTOAN.UpdateTienphanbotheoPttt(this.m_dtData, ref message) != ActionResult.Success)
				{
					Utility.ShowMsg(message);
				}
				else
				{
					base.Close();
				}
			}
		}

		// Token: 0x06001E3E RID: 7742 RVA: 0x003B4A17 File Offset: 0x003B2C17
		private void frm_PhanbotientheoPTTT_Load(object sender, EventArgs e)
		{
			this.txtPttt.Init();
			this.GetData();
			Utility.focusCell(this.grdList, "so_tien");
			this.m_blnLoaded = true;
		}

		// Token: 0x06001E3F RID: 7743 RVA: 0x003B4A48 File Offset: 0x003B2C48
		private void GetData()
		{
			try
			{
				this.m_dtData = this._THANHTOAN.KcbThanhtoanLaydulieuphanbothanhtoanTheoPttt(this.v_Payment_Id);
				this.m_dtData.AcceptChanges();
				this.grdList.DataSource = this.m_dtData;
				if (this.m_dtData != null && this.m_dtData.Rows.Count > 0)
				{
					if (this.m_dtData.Select("Tong_tien>0").Length > 0)
					{
						this.txtTongtien.Text = Utility.sDbnull(this.m_dtData.Select("Tong_tien>0")[0]["Tong_tien"], "0");
					}
					else
					{
						KcbThanhtoan kcbThanhtoan = ReadOnlyRecord<KcbThanhtoan>.FetchByID(this.v_Payment_Id);
						if (kcbThanhtoan != null)
						{
							this.txtTongtien.Text = Utility.sDbnull(kcbThanhtoan.BnhanChitra, "0");
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06001E40 RID: 7744 RVA: 0x003B4B60 File Offset: 0x003B2D60
		private void setProperties()
		{
			try
			{
				foreach (object obj in this.pnlInfor.Controls)
				{
					Control control = (Control)obj;
					if (control is EditBox)
					{
						EditBox editBox = new EditBox();
						editBox = (EditBox)control;
						editBox.Clear();
						editBox.ReadOnly = true;
						editBox.TextAlignment = Janus.Windows.GridEX.TextAlignment.Far;
						editBox.TextChanged += this.txtEventTongTien_TextChanged;
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06001E41 RID: 7745 RVA: 0x003B4C2C File Offset: 0x003B2E2C
		private void txtEventTongTien_TextChanged(object sender, EventArgs e)
		{
			EditBox txtBox = (EditBox)sender;
			Utility.FormatCurrencyHIS(txtBox);
		}

		// Token: 0x06001E42 RID: 7746 RVA: 0x003B4C48 File Offset: 0x003B2E48
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001E43 RID: 7747 RVA: 0x003B4C54 File Offset: 0x003B2E54
		private void frm_PhanbotientheoPTTT_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.ProcessTabKey(true);
			}
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit_Click(this.cmdExit, new EventArgs());
			}
			if (e.Control && e.KeyCode == Keys.S)
			{
				this.cmdAccept_Click(this.cmdAccept, new EventArgs());
			}
		}

		// Token: 0x0400313B RID: 12603
		public int v_Payment_Id = -1;

		// Token: 0x0400313C RID: 12604
		public bool m_blnCancel = true;

		// Token: 0x0400313D RID: 12605
		public KcbLuotkham objLuotkham;

		// Token: 0x0400313E RID: 12606
		public int Id_HD_LOG = -1;

		// Token: 0x0400313F RID: 12607
		public int TotalPayment = 0;

		// Token: 0x04003140 RID: 12608
		private bool m_blnLoaded = false;

		// Token: 0x04003141 RID: 12609
		private DataTable m_dtData = new DataTable();

		// Token: 0x04003142 RID: 12610
		private KCB_THANHTOAN _THANHTOAN = new KCB_THANHTOAN();
	}
}
