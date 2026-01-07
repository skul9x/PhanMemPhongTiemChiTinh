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
using VNS.HIS.BusRule.Classes;
using VNS.HIS.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UI.Forms.Cauhinh;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.UI.THANHTOAN
{
	// Token: 0x02000122 RID: 290
	public partial class frm_HuyThanhtoan_Quaythuoc : Form
	{
		// Token: 0x06001F08 RID: 7944 RVA: 0x003CD120 File Offset: 0x003CB320
		public frm_HuyThanhtoan_Quaythuoc()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.setProperties();
			base.KeyDown += this.frm_HuyThanhtoan_Quaythuoc_KeyDown;
			this.chkNoview.CheckedChanged += this.chkNoview_CheckedChanged;
			this.chkNoview.Checked = PropertyLib._ThanhtoanProperties.Hienthihuythanhtoan;
			this.cmdInhoadon.Click += this.cmdInhoadon_Click;
			this.cmdInBienlai.Click += this.cmdInBienlai_Click;
			this.cmdInBienlaiTonghop.Click += this.cmdInBienlaiTonghop_Click;
			this.cmdClose1.Click += this.cmdClose1_Click;
		}

		// Token: 0x06001F09 RID: 7945 RVA: 0x003CD251 File Offset: 0x003CB451
		private void cmdClose1_Click(object sender, EventArgs e)
		{
			this.cmdExit_Click(this.cmdExit, e);
		}

		// Token: 0x06001F0A RID: 7946 RVA: 0x003CD262 File Offset: 0x003CB462
		private void cmdInBienlaiTonghop_Click(object sender, EventArgs e)
		{
			new INPHIEU_THANHTOAN_NGOAITRU().InBienlaiQuaythuoc(true, this.v_Payment_Id);
		}

		// Token: 0x06001F0B RID: 7947 RVA: 0x003CD277 File Offset: 0x003CB477
		private void cmdInBienlai_Click(object sender, EventArgs e)
		{
			new INPHIEU_THANHTOAN_NGOAITRU().InBienlaiQuaythuoc(false, this.v_Payment_Id);
		}

		// Token: 0x06001F0C RID: 7948 RVA: 0x003CD28C File Offset: 0x003CB48C
		private void cmdInhoadon_Click(object sender, EventArgs e)
		{
			if (Utility.isValidGrid(this.grdPaymentDetail))
			{
				new INPHIEU_THANHTOAN_NGOAITRU().IN_HOADON(this.v_Payment_Id);
			}
		}

		// Token: 0x17000048 RID: 72
		// (set) Token: 0x06001F0D RID: 7949 RVA: 0x003CD2BC File Offset: 0x003CB4BC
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

		// Token: 0x06001F0E RID: 7950 RVA: 0x003CD2EC File Offset: 0x003CB4EC
		private void chkNoview_CheckedChanged(object sender, EventArgs e)
		{
			if (this.m_blnLoaded)
			{
				PropertyLib._ThanhtoanProperties.Hienthihuythanhtoan = this.chkNoview.Checked;
				PropertyLib.SaveProperty(PropertyLib._ThanhtoanProperties);
			}
		}

		// Token: 0x06001F0F RID: 7951 RVA: 0x003CD328 File Offset: 0x003CB528
		private void frm_HuyThanhtoan_Quaythuoc_Load(object sender, EventArgs e)
		{
			List<Control> list = new List<Control>();
			this.GetData();
			this.pnlInfor.Height = 209;
			this.pnlInfor.Height = 91;
			list.AddRange(new Control[]
			{
				this.pnlActions,
				this.lblNgaythanhtoan,
				this.dtPaymentDate,
				this.lblTongtien,
				this.txtTongChiPhi
			});
			this.Visible(list);
			this.ModifyComamd();
			this.m_blnLoaded = true;
		}

		// Token: 0x06001F10 RID: 7952 RVA: 0x003CD3B8 File Offset: 0x003CB5B8
		private void GetData()
		{
			this.m_dtPaymentDetail = this._THANHTOAN.Laychitietthanhtoan(this.v_Payment_Id, 0);
			this.m_dtPaymentDetail.AcceptChanges();
			this.grdPaymentDetail.DataSource = this.m_dtPaymentDetail;
			this.SetSumTotalProperties();
		}

		// Token: 0x06001F11 RID: 7953 RVA: 0x003CD3F8 File Offset: 0x003CB5F8
		private void SetSumTotalProperties()
		{
			try
			{
				GridEXColumn gridExColumn = this.getGridExColumn(this.grdPaymentDetail, "trangthai_thanhtoan");
				GridEXColumn gridExColumn2 = this.getGridExColumn(this.grdPaymentDetail, "TT_KHONG_PHUTHU");
				GridEXColumn gridExColumn3 = this.getGridExColumn(this.grdPaymentDetail, "TT_BN_KHONG_TUTUC");
				GridEXColumn gridExColumn4 = this.getGridExColumn(this.grdPaymentDetail, "TT");
				GridEXColumn gridExColumn5 = this.getGridExColumn(this.grdPaymentDetail, KcbThanhtoanChitiet.Columns.TienChietkhau);
				GridEXColumn gridExColumn6 = this.getGridExColumn(this.grdPaymentDetail, "TT_BHYT");
				GridEXColumn gridExColumn7 = this.getGridExColumn(this.grdPaymentDetail, "TT_BN");
				GridEXColumn gridExColumn8 = this.getGridExColumn(this.grdPaymentDetail, "tu_tuc");
				GridEXColumn gridExColumn9 = this.getGridExColumn(this.grdPaymentDetail, "trangthai_huy");
				GridEXColumn gridExColumn10 = this.getGridExColumn(this.grdPaymentDetail, "TT_PHUTHU");
				GridEXFilterCondition defaultVal = new GridEXFilterCondition(gridExColumn8, ConditionOperator.Equal, 0);
				GridEXFilterCondition filterCondition = new GridEXFilterCondition(gridExColumn8, ConditionOperator.Equal, 1);
				GridEXFilterCondition filterCondition2 = new GridEXFilterCondition(gridExColumn, ConditionOperator.Equal, 0);
				GridEXFilterCondition gridEXFilterCondition = new GridEXFilterCondition(gridExColumn, ConditionOperator.Equal, 1);
				GridEXFilterCondition gridEXFilterCondition2 = new GridEXFilterCondition(gridExColumn8, ConditionOperator.Equal, 1);
				GridEXFilterCondition condition = new GridEXFilterCondition(gridExColumn8, ConditionOperator.Equal, 0);
				GridEXFilterCondition gridEXFilterCondition3 = new GridEXFilterCondition(gridExColumn9, ConditionOperator.Equal, 0);
				GridEXFilterCondition gridEXFilterCondition4 = new GridEXFilterCondition(gridExColumn9, ConditionOperator.Equal, 0);
				gridEXFilterCondition4.AddCondition(condition);
				GridEXColumn gridExColumn11 = this.getGridExColumn(this.grdPaymentDetail, "bnhan_chitra");
				decimal num = Utility.DecimaltoDbnull(this.grdPaymentDetail.GetTotal(gridExColumn3, AggregateFunction.Sum), defaultVal);
				decimal num2 = Utility.DecimaltoDbnull(this.grdPaymentDetail.GetTotal(gridExColumn4, AggregateFunction.Sum), gridEXFilterCondition3);
				decimal num3 = Utility.DecimaltoDbnull(this.grdPaymentDetail.GetTotal(gridExColumn5, AggregateFunction.Sum), gridEXFilterCondition3);
				decimal d = Utility.DecimaltoDbnull(this.grdPaymentDetail.GetTotal(gridExColumn2, AggregateFunction.Sum), gridEXFilterCondition3);
				decimal num4 = Utility.DecimaltoDbnull(this.grdPaymentDetail.GetTotal(gridExColumn6, AggregateFunction.Sum, gridEXFilterCondition3));
				decimal num5 = Utility.DecimaltoDbnull(this.grdPaymentDetail.GetTotal(gridExColumn7, AggregateFunction.Sum, gridEXFilterCondition3));
				this.Chuathanhtoan = Utility.DecimaltoDbnull(this.grdPaymentDetail.GetTotal(gridExColumn7, AggregateFunction.Sum, filterCondition2));
				decimal num6 = Utility.DecimaltoDbnull(this.grdPaymentDetail.GetTotal(gridExColumn10, AggregateFunction.Sum));
				decimal num7 = Utility.DecimaltoDbnull(this.grdPaymentDetail.GetTotal(gridExColumn11, AggregateFunction.Sum, filterCondition));
				this.txtTongChiPhi.Text = Utility.sDbnull(num2);
				d -= num7;
				this.txtTongtienDCT.Text = "0";
				this.txtPhuThu.Text = Utility.sDbnull(num6);
				this.txtTuTuc.Text = Utility.sDbnull(num7);
				this.txtBHCT.Text = Utility.sDbnull(num4, "0");
				decimal num8 = num;
				this.txtBNCT.Text = Utility.sDbnull(num8);
				decimal num9 = num8 + Utility.DecimaltoDbnull(this.txtTuTuc.Text, 0) + Utility.DecimaltoDbnull(this.txtPhuThu.Text);
				this.txtBNPhaiTra.Text = Utility.sDbnull(num5);
				KcbThanhtoanCollection source = new KcbThanhtoanController().FetchByID(this.v_Payment_Id);
				if (!source.Any<KcbThanhtoan>())
				{
					this.txtsotiendathu.Text = "0";
					this.txtDachietkhau.Text = "0";
				}
				else
				{
					this.txtDachietkhau.Text = source.FirstOrDefault<KcbThanhtoan>().TongtienChietkhau.ToString();
					this.txtsotiendathu.Text = (Utility.DecimaltoDbnull(source.FirstOrDefault<KcbThanhtoan>().BnhanChitra, 0) + Utility.DecimaltoDbnull(source.FirstOrDefault<KcbThanhtoan>().PhuThu, 0) + Utility.DecimaltoDbnull(source.FirstOrDefault<KcbThanhtoan>().TuTuc, 0) - Utility.DecimaltoDbnull(this.txtDachietkhau.Text, 0)).ToString();
				}
				this.ModifyCommand();
			}
			catch
			{
			}
		}

		// Token: 0x06001F12 RID: 7954 RVA: 0x003CD840 File Offset: 0x003CBA40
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

		// Token: 0x06001F13 RID: 7955 RVA: 0x003CD90C File Offset: 0x003CBB0C
		private void txtEventTongTien_TextChanged(object sender, EventArgs e)
		{
			EditBox txtBox = (EditBox)sender;
			Utility.FormatCurrencyHIS(txtBox);
		}

		// Token: 0x06001F14 RID: 7956 RVA: 0x003CD928 File Offset: 0x003CBB28
		private void ModifyCommand()
		{
			try
			{
				this.cmdInhoadon.Enabled = (this.grdPaymentDetail.GetDataRows().Length > 0 && this.grdPaymentDetail.CurrentRow != null && this.grdPaymentDetail.CurrentRow.RowType == RowType.Record && this.objBenhnhan != null);
				this.cmdInBienlai.Visible = (this.grdPaymentDetail.GetDataRows().Length > 0 && this.grdPaymentDetail.CurrentRow != null && this.grdPaymentDetail.CurrentRow.RowType == RowType.Record && this.objBenhnhan != null);
				this.cmdInBienlaiTonghop.Visible = (this.TotalPayment > 1 && this.objBenhnhan != null);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001F15 RID: 7957 RVA: 0x003CDA0C File Offset: 0x003CBC0C
		private new void Visible(List<Control> lstCtrls)
		{
			bool flag = lstCtrls.Count <= 0;
			foreach (object obj in this.pnlInfor.Controls)
			{
				Control control = (Control)obj;
				control.Visible = (flag || lstCtrls.Contains(control));
			}
		}

		// Token: 0x06001F16 RID: 7958 RVA: 0x003CDA98 File Offset: 0x003CBC98
		private GridEXColumn getGridExColumn(GridEX gridEx, string colName)
		{
			return gridEx.RootTable.Columns[colName];
		}

		// Token: 0x06001F17 RID: 7959 RVA: 0x003CDABB File Offset: 0x003CBCBB
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001F18 RID: 7960 RVA: 0x003CDAC8 File Offset: 0x003CBCC8
		private void frm_HuyThanhtoan_Quaythuoc_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x06001F19 RID: 7961 RVA: 0x003CDB2C File Offset: 0x003CBD2C
		private void ModifyComamd()
		{
			this.cmdPrint.Enabled = (this.m_dtPaymentDetail.DefaultView.Count > 0);
		}

		// Token: 0x06001F1A RID: 7962 RVA: 0x003CDB50 File Offset: 0x003CBD50
		private void cmdPrint_Click(object sender, EventArgs e)
		{
			if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_BATNHAPLYDO_HUYTHANHTOAN", "1", false) == "1")
			{
				frm_Chondanhmucdungchung frm_Chondanhmucdungchung = new frm_Chondanhmucdungchung("LYDOHUYTHANHTOAN", "Hủy thanh toán tiền Bệnh nhân", "Nhập lý do hủy thanh toán trước khi thực hiện...", "Lý do hủy thanh toán");
				frm_Chondanhmucdungchung.ShowDialog();
				this.m_blnCancel = frm_Chondanhmucdungchung.m_blnCancel;
				if (this.m_blnCancel)
				{
					return;
				}
				this.ma_lydohuy = frm_Chondanhmucdungchung.ma;
			}
			bool huyBienlai = THU_VIEN_CHUNG.Laygiatrithamsohethong("HUYTHANHTOAN_HUYBIENLAI", "1", true) == "1";
			this.actionResult = this._THANHTOAN.HuyThanhtoanDonthuoctaiquay(this.v_Payment_Id, null, this.ma_lydohuy, Utility.Int32Dbnull(this.grdPaymentDetail.CurrentRow.Cells[KcbThanhtoan.Columns.IdHdonLog], -1), huyBienlai);
			switch (this.actionResult)
			{
			case ActionResult.Error:
				Utility.ShowMsg("Lỗi trong quá trình hủy thông tin thanh toán", "Thông báo", MessageBoxIcon.Hand);
				break;
			case ActionResult.ExistedRecord:
				Utility.ShowMsg("Thuốc đã cấp phát cho Bệnh nhân nên cần trả lại thuốc bên Dược mới có thể thực hiện hủy thanh toán", "Thông báo", MessageBoxIcon.Exclamation);
				break;
			case ActionResult.Success:
				this.ModifyComamd();
				Utility.ShowMsg("Bạn hủy thông tin thanh toán thành công", "Thông báo");
				this.m_blnCancel = false;
				this.cmdExit.PerformClick();
				break;
			}
		}

		// Token: 0x04003273 RID: 12915
		public int v_Payment_Id = -1;

		// Token: 0x04003274 RID: 12916
		public bool m_blnCancel = true;

		// Token: 0x04003275 RID: 12917
		public int Id_HD_LOG = -1;

		// Token: 0x04003276 RID: 12918
		public int TotalPayment = 0;

		// Token: 0x04003277 RID: 12919
		private bool m_blnLoaded = false;

		// Token: 0x04003278 RID: 12920
		private KcbDanhsachBenhnhan objBenhnhan = null;

		// Token: 0x04003279 RID: 12921
		private KCB_THANHTOAN _THANHTOAN = new KCB_THANHTOAN();

		// Token: 0x0400327A RID: 12922
		private DataTable m_dtPaymentDetail = new DataTable();

		// Token: 0x0400327B RID: 12923
		public decimal Chuathanhtoan = 0m;

		// Token: 0x0400327C RID: 12924
		private string ma_lydohuy = "";

		// Token: 0x0400327D RID: 12925
		private ActionResult actionResult = ActionResult.Error;
	}
}
