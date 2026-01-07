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
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.Forms.Cauhinh;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.UI.THANHTOAN
{
	// Token: 0x02000120 RID: 288
	public partial class frm_Tralaitien : Form
	{
		// Token: 0x06001E46 RID: 7750 RVA: 0x003B5D50 File Offset: 0x003B3F50
		public frm_Tralaitien()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.setProperties();
			base.KeyDown += this.frm_Tralaitien_KeyDown;
			this.chkNoview.CheckedChanged += this.chkNoview_CheckedChanged;
			this.chkNoview.Checked = PropertyLib._ThanhtoanProperties.Hienthihuythanhtoan;
			this.cmdInhoadon.Click += this.cmdInhoadon_Click;
			this.cmdInBienlai.Click += this.cmdInBienlai_Click;
			this.cmdClose1.Click += this.cmdClose1_Click;
		}

		// Token: 0x06001E47 RID: 7751 RVA: 0x003B5E6D File Offset: 0x003B406D
		private void cmdClose1_Click(object sender, EventArgs e)
		{
			this.cmdExit_Click(this.cmdExit, e);
		}

		// Token: 0x06001E48 RID: 7752 RVA: 0x003B5E7E File Offset: 0x003B407E
		private void cmdInBienlaiTonghop_Click(object sender, EventArgs e)
		{
			new INPHIEU_THANHTOAN_NGOAITRU().InBienlai(true, this.v_Payment_Id, this.objLuotkham);
		}

		// Token: 0x06001E49 RID: 7753 RVA: 0x003B5E99 File Offset: 0x003B4099
		private void cmdInBienlai_Click(object sender, EventArgs e)
		{
			new INPHIEU_THANHTOAN_NGOAITRU().InBienlai(false, this.v_Payment_Id, this.objLuotkham);
		}

		// Token: 0x06001E4A RID: 7754 RVA: 0x003B5EB4 File Offset: 0x003B40B4
		private void cmdInhoadon_Click(object sender, EventArgs e)
		{
			if (Utility.isValidGrid(this.grdPaymentDetail))
			{
				new Update(KcbPhieuthu.Schema).Set(KcbPhieuthu.Columns.TaikhoanCo).EqualTo(Utility.DoTrim(this.txtCo.Text)).Set(KcbPhieuthu.Columns.TaikhoanNo).EqualTo(Utility.DoTrim(this.txtNo.Text)).Where(KcbPhieuthu.Columns.IdPhieuthu).IsEqualTo(Utility.Int64Dbnull(this.txtIDPhieuthu.Text, -1)).Execute();
				new INPHIEU_THANHTOAN_NGOAITRU().InPhieuchi((long)this.v_Payment_Id);
			}
		}

		// Token: 0x17000043 RID: 67
		// (set) Token: 0x06001E4B RID: 7755 RVA: 0x003B5F60 File Offset: 0x003B4160
		public bool ShowCancel
		{
			set
			{
				if (value)
				{
					this.pnlHuyThanhtoan.BringToFront();
				}
				else
				{
					this.pnlHuyThanhtoan.SendToBack();
				}
			}
		}

		// Token: 0x06001E4C RID: 7756 RVA: 0x003B5F90 File Offset: 0x003B4190
		private void chkNoview_CheckedChanged(object sender, EventArgs e)
		{
			if (this.m_blnLoaded)
			{
				PropertyLib._ThanhtoanProperties.Hienthihuythanhtoan = this.chkNoview.Checked;
				PropertyLib.SaveProperty(PropertyLib._ThanhtoanProperties);
			}
		}

		// Token: 0x06001E4D RID: 7757 RVA: 0x003B5FCC File Offset: 0x003B41CC
		private void frm_Tralaitien_Load(object sender, EventArgs e)
		{
			List<Control> list = new List<Control>();
			this.txtLydohuy.Init();
			this.GetData();
			this.Modifycommands();
			this.m_blnLoaded = true;
		}

		// Token: 0x06001E4E RID: 7758 RVA: 0x003B6001 File Offset: 0x003B4201
		private void GetData()
		{
			this.m_dtPaymentDetail = this._THANHTOAN.Laychitietthanhtoan(this.v_Payment_Id, 1);
			this.m_dtPaymentDetail.AcceptChanges();
			this.grdPaymentDetail.DataSource = this.m_dtPaymentDetail;
			this.SetSumTotalProperties();
		}

		// Token: 0x06001E4F RID: 7759 RVA: 0x003B6044 File Offset: 0x003B4244
		private void SetSumTotalProperties()
		{
			try
			{
				DataTable dataTable = SPs.KcbThanhtoanLaythongtinphieuchi(new long?((long)this.v_Payment_Id)).GetDataSet().Tables[0];
				this.dtpngaythanhtoan.Text = Utility.sDbnull(dataTable.Rows[0]["sngay_thanhtoan"], DateTime.Now.ToString("dd/MM/yyyy"));
				this.txtSotien.Text = Utility.sDbnull(dataTable.Rows[0][KcbThanhtoan.Columns.TongTien], DateTime.Now.ToString("dd/MM/yyyy"));
				this.txtSoCTgoc.Text = Utility.sDbnull(dataTable.Rows[0][KcbPhieuthu.Columns.SoluongChungtugoc], "");
				this.txtNo.Text = Utility.sDbnull(dataTable.Rows[0][KcbPhieuthu.Columns.TaikhoanNo], "");
				this.txtCo.Text = Utility.sDbnull(dataTable.Rows[0][KcbPhieuthu.Columns.TaikhoanCo], "");
				this.txtMaphieu.Text = Utility.sDbnull(dataTable.Rows[0][KcbPhieuthu.Columns.MaPhieuthu], "");
				this.txtIDthanhtoan.Text = Utility.sDbnull(dataTable.Rows[0][KcbPhieuthu.Columns.IdThanhtoan], "");
				this.txtIDPhieuthu.Text = Utility.sDbnull(dataTable.Rows[0][KcbPhieuthu.Columns.IdPhieuthu], "");
				this.txtMathanhtoan.Text = Utility.sDbnull(dataTable.Rows[0][KcbThanhtoan.Columns.MaThanhtoan], "");
				this.txtNguoinop.Text = Utility.sDbnull(dataTable.Rows[0][KcbPhieuthu.Columns.NguoiNop], "");
				this.txtLydohuy._Text = Utility.sDbnull(dataTable.Rows[0][KcbPhieuthu.Columns.LydoNop], "");
				this.txtDichvutralai.Text = Utility.sDbnull(dataTable.Rows[0][KcbPhieuthu.Columns.NoiDung], "");
				this.ModifyCommands();
			}
			catch
			{
			}
		}

		// Token: 0x06001E50 RID: 7760 RVA: 0x003B62CC File Offset: 0x003B44CC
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
						editBox.TextChanged += this.txtEventTongTien_TextChanged;
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06001E51 RID: 7761 RVA: 0x003B637C File Offset: 0x003B457C
		private void txtEventTongTien_TextChanged(object sender, EventArgs e)
		{
			EditBox txtBox = (EditBox)sender;
			Utility.FormatCurrencyHIS(txtBox);
		}

		// Token: 0x06001E52 RID: 7762 RVA: 0x003B6398 File Offset: 0x003B4598
		private void ModifyCommands()
		{
			try
			{
				this.cmdInhoadon.Enabled = (this.grdPaymentDetail.GetDataRows().Length > 0 && this.grdPaymentDetail.CurrentRow != null && this.grdPaymentDetail.CurrentRow.RowType == RowType.Record && this.objLuotkham != null);
				this.cmdInBienlai.Visible = (this.grdPaymentDetail.GetDataRows().Length > 0 && this.grdPaymentDetail.CurrentRow != null && this.grdPaymentDetail.CurrentRow.RowType == RowType.Record && this.objLuotkham != null);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001E53 RID: 7763 RVA: 0x003B6458 File Offset: 0x003B4658
		private new void Visible(List<Control> lstCtrls)
		{
			bool flag = lstCtrls.Count <= 0;
			foreach (object obj in this.pnlInfor.Controls)
			{
				Control control = (Control)obj;
				control.Visible = (flag || lstCtrls.Contains(control));
			}
		}

		// Token: 0x06001E54 RID: 7764 RVA: 0x003B64E4 File Offset: 0x003B46E4
		private GridEXColumn getGridExColumn(GridEX gridEx, string colName)
		{
			return gridEx.RootTable.Columns[colName];
		}

		// Token: 0x06001E55 RID: 7765 RVA: 0x003B6507 File Offset: 0x003B4707
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001E56 RID: 7766 RVA: 0x003B6514 File Offset: 0x003B4714
		private void frm_Tralaitien_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				SendKeys.Send("{TAB}");
			}
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
			if (e.KeyCode == Keys.F5)
			{
				this.cmdPrint.PerformClick();
			}
		}

		// Token: 0x06001E57 RID: 7767 RVA: 0x003B6578 File Offset: 0x003B4778
		private void Modifycommands()
		{
			this.cmdPrint.Enabled = (this.m_dtPaymentDetail.DefaultView.Count > 0);
		}

		// Token: 0x06001E58 RID: 7768 RVA: 0x003B659C File Offset: 0x003B479C
		private void cmdPrint_Click(object sender, EventArgs e)
		{
			if ((int)this.objLuotkham.TrangthaiNoitru >= Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_CHAN_THANHTOANNGOAITRU", "2", false), 2))
			{
				Utility.ShowMsg("Bệnh nhân này đã ở trạng thái nội trú nên hệ thống không cho phép hủy phiếu chi ngoại trú nữa");
			}
			else
			{
				KcbThanhtoan kcbThanhtoan = ReadOnlyRecord<KcbThanhtoan>.FetchByID(this.v_Payment_Id);
				if (kcbThanhtoan != null)
				{
					int num = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_SONGAY_HUYPHIEUCHI", "0", true), 0);
					int num2 = (int)Math.Ceiling((globalVariables.SysDate.Date - kcbThanhtoan.NgayThanhtoan.Date).TotalDays);
					if (num2 > num)
					{
						Utility.ShowMsg(string.Format("Ngày lập phiếu chi {0} - Ngày hủy phiếu chi {1}. Hệ thống không cho phép bạn hủy phiếu chi đã quá {2} ngày. Cần liên hệ quản trị hệ thống để được trợ giúp", kcbThanhtoan.NgayThanhtoan.ToString("dd/MM/yyyy"), globalVariables.SysDate.ToString("dd/MM/yyyy"), num.ToString()));
					}
					else
					{
						if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_BATNHAPLYDO_HUYTRALAITIEN", "1", false) == "1")
						{
							frm_Chondanhmucdungchung frm_Chondanhmucdungchung = new frm_Chondanhmucdungchung("LYDOHUYTRALAITIEN", "Hủy trả lại tiền Bệnh nhân", "Nhập lý do hủy trả lại tiền trước khi thực hiện...", "Lý do hủy trả lại tiền");
							frm_Chondanhmucdungchung.ShowDialog();
							if (frm_Chondanhmucdungchung.m_blnCancel)
							{
								return;
							}
							this.lydo_huy = frm_Chondanhmucdungchung.ma;
						}
						ActionResult actionResult = this._THANHTOAN.HuyPhieuchi(kcbThanhtoan, this.objLuotkham, this.ma_lydohuy);
						ActionResult actionResult2 = actionResult;
						if (actionResult2 != ActionResult.Error)
						{
							if (actionResult2 == ActionResult.Success)
							{
								Utility.ShowMsg("Bạn xóa phiếu chi thành công", "Thông báo");
								this.m_blnCancel = false;
								this.cmdExit.PerformClick();
							}
						}
						else
						{
							Utility.ShowMsg("Lỗi trong quá trình hủy phiếu chi", "Thông báo lỗi", MessageBoxIcon.Hand);
						}
					}
				}
			}
		}

		// Token: 0x04003155 RID: 12629
		public int v_Payment_Id = -1;

		// Token: 0x04003156 RID: 12630
		public bool m_blnCancel = true;

		// Token: 0x04003157 RID: 12631
		public KcbLuotkham objLuotkham;

		// Token: 0x04003158 RID: 12632
		public KcbThanhtoan objKcbThanhtoan;

		// Token: 0x04003159 RID: 12633
		public int Id_HD_LOG = -1;

		// Token: 0x0400315A RID: 12634
		public int TotalPayment = 0;

		// Token: 0x0400315B RID: 12635
		private bool m_blnLoaded = false;

		// Token: 0x0400315C RID: 12636
		private KCB_THANHTOAN _THANHTOAN = new KCB_THANHTOAN();

		// Token: 0x0400315D RID: 12637
		private DataTable m_dtPaymentDetail = new DataTable();

		// Token: 0x0400315E RID: 12638
		public decimal Chuathanhtoan = 0m;

		// Token: 0x0400315F RID: 12639
		private string ma_lydohuy = "";

		// Token: 0x04003160 RID: 12640
		private string lydo_huy = "";

		// Token: 0x04003161 RID: 12641
		private ActionResult actionResult = ActionResult.Error;
	}
}
