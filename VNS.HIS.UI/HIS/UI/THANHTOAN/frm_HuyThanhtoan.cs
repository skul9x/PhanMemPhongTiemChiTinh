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
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UI.Forms.Cauhinh;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.UI.THANHTOAN
{
	// Token: 0x02000128 RID: 296
	public partial class frm_HuyThanhtoan : Form
	{
		// Token: 0x06001F61 RID: 8033 RVA: 0x003D5FC4 File Offset: 0x003D41C4
		public frm_HuyThanhtoan()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.setProperties();
			base.KeyDown += this.frm_HuyThanhtoan_KeyDown;
			this.chkNoview.CheckedChanged += this.chkNoview_CheckedChanged;
			this.chkNoview.Checked = PropertyLib._ThanhtoanProperties.Hienthihuythanhtoan;
			this.cmdInhoadon.Click += this.cmdInhoadon_Click;
			this.cmdInBienlai.Click += this.cmdInBienlai_Click;
			this.cmdInBienlaiTonghop.Click += this.cmdInBienlaiTonghop_Click;
			this.cmdInphieuDCT.Click += this.cmdInphieuDCT_Click;
			this.cmdInphoiBHYT.Click += this.cmdInphoiBHYT_Click;
			this.cmdClose1.Click += this.cmdClose1_Click;
		}

		// Token: 0x06001F62 RID: 8034 RVA: 0x003D6129 File Offset: 0x003D4329
		private void cmdClose1_Click(object sender, EventArgs e)
		{
			this.cmdExit_Click(this.cmdExit, e);
		}

		// Token: 0x06001F63 RID: 8035 RVA: 0x003D613C File Offset: 0x003D433C
		private void cmdInphoiBHYT_Click(object sender, EventArgs e)
		{
			DataTable dtPayment = new KCB_THANHTOAN().LaythongtinCacLanthanhtoan(this.objLuotkham.MaLuotkham, new int?(Utility.Int32Dbnull(this.objLuotkham.IdBenhnhan)), new int?(0), new byte?(this.objLuotkham.TrangthaiNoitru), 0, globalVariables.MA_KHOA_THIEN);
			if (this.objLuotkham.MabenhChinh != null)
			{
				new INPHIEU_THANHTOAN_NGOAITRU().InPhoiBHYT(this.objLuotkham, dtPayment, this.dtPaymentDate.Value);
			}
			else
			{
				Utility.ShowMsg("Bệnh nhân chưa có mã ICD10 để in phôi BHYT.\n Quay lại phòng bác sỹ để nhập mã ICD10");
			}
		}

		// Token: 0x06001F64 RID: 8036 RVA: 0x003D61D7 File Offset: 0x003D43D7
		private void cmdInphieuDCT_Click(object sender, EventArgs e)
		{
			new INPHIEU_THANHTOAN_NGOAITRU().InphieuDCT_Benhnhan(this.objLuotkham, this.m_dtPaymentDetail);
		}

		// Token: 0x06001F65 RID: 8037 RVA: 0x003D61F1 File Offset: 0x003D43F1
		private void cmdInBienlaiTonghop_Click(object sender, EventArgs e)
		{
			new INPHIEU_THANHTOAN_NGOAITRU().InBienlai(true, this.v_Payment_Id, this.objLuotkham);
		}

		// Token: 0x06001F66 RID: 8038 RVA: 0x003D620C File Offset: 0x003D440C
		private void cmdInBienlai_Click(object sender, EventArgs e)
		{
			new INPHIEU_THANHTOAN_NGOAITRU().InBienlai(false, this.v_Payment_Id, this.objLuotkham);
		}

		// Token: 0x06001F67 RID: 8039 RVA: 0x003D6228 File Offset: 0x003D4428
		private void cmdInhoadon_Click(object sender, EventArgs e)
		{
			if (Utility.isValidGrid(this.grdPaymentDetail))
			{
				new INPHIEU_THANHTOAN_NGOAITRU().IN_HOADON(this.v_Payment_Id);
			}
		}

		// Token: 0x1700004A RID: 74
		// (set) Token: 0x06001F68 RID: 8040 RVA: 0x003D6258 File Offset: 0x003D4458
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

		// Token: 0x06001F69 RID: 8041 RVA: 0x003D6288 File Offset: 0x003D4488
		private void chkNoview_CheckedChanged(object sender, EventArgs e)
		{
			if (this.m_blnLoaded)
			{
				PropertyLib._ThanhtoanProperties.Hienthihuythanhtoan = this.chkNoview.Checked;
				PropertyLib.SaveProperty(PropertyLib._ThanhtoanProperties);
			}
		}

		// Token: 0x06001F6A RID: 8042 RVA: 0x003D62C4 File Offset: 0x003D44C4
		private void frm_HuyThanhtoan_Load(object sender, EventArgs e)
		{
			List<Control> list = new List<Control>();
			this.GetData();
			this.pnlInfor.Height = 209;
			if (this.objLuotkham.IdLoaidoituongKcb == 1)
			{
				this.pnlInfor.Height = 91;
				list.AddRange(new Control[]
				{
					this.pnlActions,
					this.lblNgaythanhtoan,
					this.dtPaymentDate,
					this.lblTongtien,
					this.txtTongChiPhi
				});
			}
			this.Visible(list);
			this.ModifyComamd();
			this.m_blnLoaded = true;
		}

		// Token: 0x06001F6B RID: 8043 RVA: 0x003D637A File Offset: 0x003D457A
		private void GetData()
		{
			this.m_dtPaymentDetail = this._THANHTOAN.Laychitietthanhtoan(this.v_Payment_Id, 0);
			this.m_dtPaymentDetail.AcceptChanges();
			this.grdPaymentDetail.DataSource = this.m_dtPaymentDetail;
			this.SetSumTotalProperties();
		}

		// Token: 0x06001F6C RID: 8044 RVA: 0x003D63BC File Offset: 0x003D45BC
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
				decimal num = Utility.DecimaltoDbnull(this.grdPaymentDetail.GetTotal(gridExColumn3, Janus.Windows.GridEX.AggregateFunction.Sum), defaultVal);
				decimal num2 = Utility.DecimaltoDbnull(this.grdPaymentDetail.GetTotal(gridExColumn4, Janus.Windows.GridEX.AggregateFunction.Sum), gridEXFilterCondition3);
				decimal num3 = Utility.DecimaltoDbnull(this.grdPaymentDetail.GetTotal(gridExColumn5, Janus.Windows.GridEX.AggregateFunction.Sum), gridEXFilterCondition3);
				decimal d = Utility.DecimaltoDbnull(this.grdPaymentDetail.GetTotal(gridExColumn2, Janus.Windows.GridEX.AggregateFunction.Sum), gridEXFilterCondition3);
				decimal num4 = Utility.DecimaltoDbnull(this.grdPaymentDetail.GetTotal(gridExColumn6, Janus.Windows.GridEX.AggregateFunction.Sum, gridEXFilterCondition3));
				decimal num5 = Utility.DecimaltoDbnull(this.grdPaymentDetail.GetTotal(gridExColumn7, Janus.Windows.GridEX.AggregateFunction.Sum, gridEXFilterCondition3));
				this.Chuathanhtoan = Utility.DecimaltoDbnull(this.grdPaymentDetail.GetTotal(gridExColumn7, Janus.Windows.GridEX.AggregateFunction.Sum, filterCondition2));
				decimal num6 = Utility.DecimaltoDbnull(this.grdPaymentDetail.GetTotal(gridExColumn10, Janus.Windows.GridEX.AggregateFunction.Sum));
				decimal num7 = Utility.DecimaltoDbnull(this.grdPaymentDetail.GetTotal(gridExColumn11, Janus.Windows.GridEX.AggregateFunction.Sum, filterCondition));
				this.txtTongChiPhi.Text = Utility.sDbnull(num2);
				d -= num7;
				this.txtTongtienDCT.Text = ((this.objLuotkham.MaDoituongKcb == "DV") ? "0" : Utility.sDbnull(num4 + num));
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

		// Token: 0x06001F6D RID: 8045 RVA: 0x003D6830 File Offset: 0x003D4A30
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

		// Token: 0x06001F6E RID: 8046 RVA: 0x003D68FC File Offset: 0x003D4AFC
		private void txtEventTongTien_TextChanged(object sender, EventArgs e)
		{
			EditBox txtBox = (EditBox)sender;
			Utility.FormatCurrencyHIS(txtBox);
		}

		// Token: 0x06001F6F RID: 8047 RVA: 0x003D6918 File Offset: 0x003D4B18
		private void ModifyCommand()
		{
			try
			{
				this.cmdInhoadon.Enabled = (this.grdPaymentDetail.GetDataRows().Length > 0 && this.grdPaymentDetail.CurrentRow != null && this.grdPaymentDetail.CurrentRow.RowType == RowType.Record && this.objLuotkham != null);
				this.cmdInBienlai.Visible = (this.grdPaymentDetail.GetDataRows().Length > 0 && this.grdPaymentDetail.CurrentRow != null && this.grdPaymentDetail.CurrentRow.RowType == RowType.Record && this.objLuotkham != null);
				this.cmdInphoiBHYT.Visible = (this.Chuathanhtoan <= 0m && Utility.DecimaltoDbnull(this.txtsotiendathu.Text) > 0m && this.objLuotkham.MaDoituongKcb == "BHYT" && this.grdPaymentDetail.GetDataRows().Length > 0 && this.objLuotkham != null);
				this.cmdInphieuDCT.Visible = (this.objLuotkham.MaDoituongKcb == "BHYT" && this.grdPaymentDetail.GetDataRows().Length > 0 && this.objLuotkham != null);
				this.cmdInBienlaiTonghop.Visible = (this.TotalPayment > 1 && this.objLuotkham != null);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001F70 RID: 8048 RVA: 0x003D6AC0 File Offset: 0x003D4CC0
		private new void Visible(List<Control> lstCtrls)
		{
			bool flag = lstCtrls.Count <= 0;
			foreach (object obj in this.pnlInfor.Controls)
			{
				Control control = (Control)obj;
				control.Visible = (flag || lstCtrls.Contains(control));
			}
		}

		// Token: 0x06001F71 RID: 8049 RVA: 0x003D6B4C File Offset: 0x003D4D4C
		private GridEXColumn getGridExColumn(GridEX gridEx, string colName)
		{
			return gridEx.RootTable.Columns[colName];
		}

		// Token: 0x06001F72 RID: 8050 RVA: 0x003D6B6F File Offset: 0x003D4D6F
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001F73 RID: 8051 RVA: 0x003D6B7C File Offset: 0x003D4D7C
		private void frm_HuyThanhtoan_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x06001F74 RID: 8052 RVA: 0x003D6BE0 File Offset: 0x003D4DE0
		private void ModifyComamd()
		{
			this.cmdPrint.Enabled = (this.m_dtPaymentDetail.DefaultView.Count > 0);
		}

		// Token: 0x06001F75 RID: 8053 RVA: 0x003D6C04 File Offset: 0x003D4E04
		private void cmdPrint_Click(object sender, EventArgs e)
		{
			if ((int)this.objLuotkham.TrangthaiNoitru >= Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_CHAN_THANHTOANNGOAITRU", "2", false), 2))
			{
				Utility.ShowMsg("Bệnh nhân này đã ở trạng thái nội trú nên hệ thống không cho phép hủy phiếu chi ngoại trú nữa");
			}
			else
			{
				KcbThanhtoan kcbThanhtoan = ReadOnlyRecord<KcbThanhtoan>.FetchByID(this.v_Payment_Id);
				int num = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_SONGAY_HUYTHANHTOAN", "0", true), 0);
				int num2 = (int)Math.Ceiling((globalVariables.SysDate.Date - kcbThanhtoan.NgayThanhtoan.Date).TotalDays);
				if (num2 > num)
				{
					Utility.ShowMsg(string.Format("Ngày thanh toán {0} - Ngày hủy thanh toán {1}. Hệ thống không cho phép bạn hủy thanh toán đã quá {2} ngày. Cần liên hệ quản trị hệ thống để được trợ giúp", kcbThanhtoan.NgayThanhtoan.ToString("dd/MM/yyyy"), globalVariables.SysDate.ToString("dd/MM/yyyy"), num.ToString()));
				}
				else if (!PropertyLib._ThanhtoanProperties.Hoitruockhihuythanhtoan || Utility.AcceptQuestion(string.Format("Bạn có muốn hủy lần thanh toán với Mã thanh toán {0}", this.v_Payment_Id.ToString()), "Thông báo", true))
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
					this.actionResult = this._THANHTOAN.HuyThanhtoan(kcbThanhtoan, this.objLuotkham, this.ma_lydohuy, Utility.Int32Dbnull(this.grdPaymentDetail.CurrentRow.Cells[KcbThanhtoan.Columns.IdHdonLog], -1), huyBienlai);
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
			}
		}

		// Token: 0x04003319 RID: 13081
		public int v_Payment_Id = -1;

		// Token: 0x0400331A RID: 13082
		public bool m_blnCancel = true;

		// Token: 0x0400331B RID: 13083
		public KcbLuotkham objLuotkham;

		// Token: 0x0400331C RID: 13084
		public int Id_HD_LOG = -1;

		// Token: 0x0400331D RID: 13085
		public int TotalPayment = 0;

		// Token: 0x0400331E RID: 13086
		private bool m_blnLoaded = false;

		// Token: 0x0400331F RID: 13087
		private KCB_THANHTOAN _THANHTOAN = new KCB_THANHTOAN();

		// Token: 0x04003320 RID: 13088
		private DataTable m_dtPaymentDetail = new DataTable();

		// Token: 0x04003321 RID: 13089
		public decimal Chuathanhtoan = 0m;

		// Token: 0x04003322 RID: 13090
		private string ma_lydohuy = "";

		// Token: 0x04003323 RID: 13091
		private string lydo_huy = "";

		// Token: 0x04003324 RID: 13092
		private ActionResult actionResult = ActionResult.Error;
	}
}
