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
using Janus.Windows.UI;
using Janus.Windows.UI.StatusBar;
using VNS.HIS.DAL;
using VNS.HIS.NGHIEPVU.THUOC;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.UI.THUOC
{
	// Token: 0x020000A2 RID: 162
	public partial class frm_ChotcapphatThuoc_ngoaitru : Form
	{
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000CAD RID: 3245 RVA: 0x00196A8C File Offset: 0x00194C8C
		// (set) Token: 0x06000CAE RID: 3246 RVA: 0x00196AA4 File Offset: 0x00194CA4
		private int SplitterDistance
		{
			get
			{
				return this.Distance;
			}
			set
			{
				this.Distance = value;
			}
		}

		// Token: 0x06000CAF RID: 3247 RVA: 0x00196AB0 File Offset: 0x00194CB0
		public frm_ChotcapphatThuoc_ngoaitru(string kieuthuoc_vt)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.kieuthuoc_vt = kieuthuoc_vt;
			this.dtFromdate.Value = globalVariables.SysDate;
			this.dtToDate.Value = globalVariables.SysDate;
			this.dtNgayPhatThuoc.Value = globalVariables.SysDate;
			this.cmdConfig.Visible = globalVariables.IsAdmin;
			this.InitEvents();
		}

		// Token: 0x06000CB0 RID: 3248 RVA: 0x00196BA0 File Offset: 0x00194DA0
		private void InitEvents()
		{
			this.cmdSearch.Click += this.cmdSearch_Click;
			this.chkByDate.CheckedChanged += this.chkByDate_CheckedChanged;
			this.cmdConfig.Click += this.cmdConfig_Click;
			this.chkDisplayPresdetail.CheckedChanged += this.chkDisplayPresdetail_CheckedChanged;
			this.cmdPhatThuoc.Click += this.cmdPhatThuoc_Click;
			base.Load += this.frm_ChotcapphatThuoc_ngoaitru_Load;
			this.grdPres.SelectionChanged += this.grdPres_SelectionChanged;
			this.mnuChotCurrent.Click += this.mnuChotCurrent_Click;
			this.mnuChotAll.Click += this.mnuChotAll_Click;
			this.mnuHuychotCurrent.Click += this.mnuHuychotCurrent_Click;
			this.mnuHuychotAll.Click += this.mnuHuychotAll_Click;
			this.optTatca.CheckedChanged += this.optTatca_CheckedChanged;
			this.optChuachot.CheckedChanged += this.optTatca_CheckedChanged;
			this.optDachot.CheckedChanged += this.optTatca_CheckedChanged;
		}

		// Token: 0x06000CB1 RID: 3249 RVA: 0x00196CFC File Offset: 0x00194EFC
		private void optTatca_CheckedChanged(object sender, EventArgs e)
		{
			if (PropertyLib._HisDuocProperties.TimkiemkhiChontrangthai)
			{
				this.cmdSearch_Click(this.cmdSearch, e);
			}
		}

		// Token: 0x06000CB2 RID: 3250 RVA: 0x00196D94 File Offset: 0x00194F94
		private void mnuHuychotAll_Click(object sender, EventArgs e)
		{
			try
			{
				if (Utility.isValidGrid(this.grdPres))
				{
					List<int> list = (from p in this.grdPres.GetDataRows().AsEnumerable<GridEXRow>()
					where Utility.Int32Dbnull(((DataRowView)p.DataRow)["trangthai_chot"], -1) == 1
					select Utility.Int32Dbnull(((DataRowView)p.DataRow)["id_donthuoc"], -1)).ToList<int>();
					if (list.Count > 0)
					{
						if (Utility.AcceptQuestion(string.Format("Bạn có chắc chắn hủy chốt số liệu cấp phát thuốc cho {0} đơn thuốc đã được chốt hay không?", list.Count.ToString()), "Thông báo", true))
						{
							frm_NhaplydoHuy frm_NhaplydoHuy = new frm_NhaplydoHuy();
							frm_NhaplydoHuy.ShowDialog();
							if (!frm_NhaplydoHuy.m_blnCancel)
							{
								if (new ChotThuoc().HUYCHOT_CAPPHAT(list, this.id_kho, frm_NhaplydoHuy.ngay_thuchien, frm_NhaplydoHuy.ten) == ActionResult.Success)
								{
									foreach (GridEXRow gridEXRow in this.grdPres.GetDataRows())
									{
										if (list.Contains(Utility.Int32Dbnull(gridEXRow.Cells["id_donthuoc"].Value, -1)))
										{
											gridEXRow.BeginEdit();
											gridEXRow.Cells["trangthai_chot"].Value = 0;
											gridEXRow.Cells["ngay_chot"].Value = DBNull.Value;
											gridEXRow.EndEdit();
										}
									}
									this.grdPres.Refetch();
									Utility.SetMsg(this.uiStatusBar2.Panels["1"], "Hủy chốt số liệu thành công!", false);
								}
								else
								{
									Utility.SetMsg(this.uiStatusBar2.Panels["1"], "Hủy chốt số liệu không thành công!Liên hệ VMS để được trợ giúp", true);
								}
								this.mnuHuychotAll.Enabled = (this.m_dtDataDonThuoc.Select("trangthai_chot=1").Length > 0 && PropertyLib._HisDuocProperties.ChoPhepHuyChotThuoc);
								this.mnuChotAll.Enabled = (this.m_dtDataDonThuoc.Select("trangthai_chot=0").Length > 0);
								this.mnuHuychotCurrent.Enabled = (Utility.isValidGrid(this.grdPres) && Utility.sDbnull(this.grdPres.GetValue("trangthai_chot"), "-1") == "1" && PropertyLib._HisDuocProperties.ChoPhepHuyChotThuoc);
								this.mnuChotCurrent.Enabled = (Utility.isValidGrid(this.grdPres) && Utility.sDbnull(this.grdPres.GetValue("trangthai_chot"), "-1") == "0");
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06000CB3 RID: 3251 RVA: 0x001970B0 File Offset: 0x001952B0
		private void mnuHuychotCurrent_Click(object sender, EventArgs e)
		{
			try
			{
				if (Utility.isValidGrid(this.grdPres))
				{
					List<int> lstIDDonthuoc = new List<int>
					{
						Utility.Int32Dbnull(this.grdPres.GetValue("id_donthuoc"), -1)
					};
					if (Utility.AcceptQuestion("Bạn có chắc chắn hủy chốt số liệu cấp phát thuốc cho đơn thuốc đang chọn hay không?", "Thông báo", true))
					{
						frm_NhaplydoHuy frm_NhaplydoHuy = new frm_NhaplydoHuy();
						frm_NhaplydoHuy.ShowDialog();
						if (!frm_NhaplydoHuy.m_blnCancel)
						{
							if (new ChotThuoc().HUYCHOT_CAPPHAT(lstIDDonthuoc, this.id_kho, frm_NhaplydoHuy.ngay_thuchien, frm_NhaplydoHuy.ten) == ActionResult.Success)
							{
								this.grdPres.CurrentRow.BeginEdit();
								this.grdPres.CurrentRow.Cells["trangthai_chot"].Value = 0;
								this.grdPres.CurrentRow.Cells["ngay_chot"].Value = DBNull.Value;
								this.grdPres.CurrentRow.EndEdit();
								this.grdPres.Refetch();
								Utility.SetMsg(this.uiStatusBar2.Panels["1"], "Hủy chốt số liệu thành công!", false);
							}
							else
							{
								Utility.SetMsg(this.uiStatusBar2.Panels["1"], "Hủy chốt số liệu không thành công!Liên hệ VMS để được trợ giúp", true);
							}
							this.mnuHuychotAll.Enabled = (this.m_dtDataDonThuoc.Select("trangthai_chot=1").Length > 0 && PropertyLib._HisDuocProperties.ChoPhepHuyChotThuoc);
							this.mnuChotAll.Enabled = (this.m_dtDataDonThuoc.Select("trangthai_chot=0").Length > 0);
							this.mnuHuychotCurrent.Enabled = (Utility.isValidGrid(this.grdPres) && Utility.sDbnull(this.grdPres.GetValue("trangthai_chot"), "-1") == "1" && PropertyLib._HisDuocProperties.ChoPhepHuyChotThuoc);
							this.mnuChotCurrent.Enabled = (Utility.isValidGrid(this.grdPres) && Utility.sDbnull(this.grdPres.GetValue("trangthai_chot"), "-1") == "0");
						}
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000CB4 RID: 3252 RVA: 0x00197394 File Offset: 0x00195594
		private void mnuChotAll_Click(object sender, EventArgs e)
		{
			try
			{
				if (Utility.isValidGrid(this.grdPres))
				{
					List<int> list = (from p in this.grdPres.GetDataRows().AsEnumerable<GridEXRow>()
					where Utility.Int32Dbnull(((DataRowView)p.DataRow)["trangthai_chot"], -1) == 0
					select Utility.Int32Dbnull(((DataRowView)p.DataRow)["id_donthuoc"], -1)).ToList<int>();
					if (list.Count > 0)
					{
						if (Utility.AcceptQuestion(string.Format("Bạn có chắc chắn chốt số liệu cấp phát thuốc cho {0} đơn thuốc chưa được chốt hay không?", list.Count.ToString()), "Thông báo", true))
						{
							if (new ChotThuoc().CHOT_CAPPHAT(list, this.id_kho, this.dtNgayPhatThuoc.Value.Date) == ActionResult.Success)
							{
								foreach (GridEXRow gridEXRow in this.grdPres.GetDataRows())
								{
									if (list.Contains(Utility.Int32Dbnull(gridEXRow.Cells["id_donthuoc"].Value, -1)))
									{
										gridEXRow.BeginEdit();
										gridEXRow.Cells["trangthai_chot"].Value = 1;
										gridEXRow.Cells["ngay_chot"].Value = this.dtNgayPhatThuoc.Value.Date;
										gridEXRow.EndEdit();
									}
								}
								this.grdPres.Refetch();
								Utility.SetMsg(this.uiStatusBar2.Panels["1"], "Chốt số liệu thành công!", false);
							}
							else
							{
								Utility.SetMsg(this.uiStatusBar2.Panels["1"], "Chốt số liệu không thành công!Liên hệ VMS để được trợ giúp", true);
							}
							this.mnuHuychotAll.Enabled = (this.m_dtDataDonThuoc.Select("trangthai_chot=1").Length > 0 && PropertyLib._HisDuocProperties.ChoPhepHuyChotThuoc);
							this.mnuChotAll.Enabled = (this.m_dtDataDonThuoc.Select("trangthai_chot=0").Length > 0);
							this.mnuHuychotCurrent.Enabled = (Utility.isValidGrid(this.grdPres) && Utility.sDbnull(this.grdPres.GetValue("trangthai_chot"), "-1") == "1" && PropertyLib._HisDuocProperties.ChoPhepHuyChotThuoc);
							this.mnuChotCurrent.Enabled = (Utility.isValidGrid(this.grdPres) && Utility.sDbnull(this.grdPres.GetValue("trangthai_chot"), "-1") == "0");
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06000CB5 RID: 3253 RVA: 0x001976A4 File Offset: 0x001958A4
		private void mnuChotCurrent_Click(object sender, EventArgs e)
		{
			if (Utility.isValidGrid(this.grdPres))
			{
				List<int> lstIDDonthuoc = new List<int>
				{
					Utility.Int32Dbnull(this.grdPres.GetValue("id_donthuoc"), -1)
				};
				if (Utility.AcceptQuestion("Bạn có chắc chắn chốt số liệu cấp phát thuốc cho đơn thuốc đang chọn hay không?", "Thông báo", true))
				{
					if (new ChotThuoc().CHOT_CAPPHAT(lstIDDonthuoc, this.id_kho, this.dtNgayPhatThuoc.Value.Date) == ActionResult.Success)
					{
						this.grdPres.CurrentRow.BeginEdit();
						this.grdPres.CurrentRow.Cells["trangthai_chot"].Value = 1;
						this.grdPres.CurrentRow.Cells["ngay_chot"].Value = this.dtNgayPhatThuoc.Value.Date;
						this.grdPres.CurrentRow.EndEdit();
						this.grdPres.Refetch();
						Utility.SetMsg(this.uiStatusBar2.Panels["1"], "Chốt số liệu thành công!", false);
					}
					else
					{
						Utility.SetMsg(this.uiStatusBar2.Panels["1"], "Chốt số liệu không thành công!Liên hệ VMS để được trợ giúp", true);
					}
					this.mnuHuychotAll.Enabled = (this.m_dtDataDonThuoc.Select("trangthai_chot=1").Length > 0 && PropertyLib._HisDuocProperties.ChoPhepHuyChotThuoc);
					this.mnuChotAll.Enabled = (this.m_dtDataDonThuoc.Select("trangthai_chot=0").Length > 0);
					this.mnuHuychotCurrent.Enabled = (Utility.isValidGrid(this.grdPres) && Utility.sDbnull(this.grdPres.GetValue("trangthai_chot"), "-1") == "1" && PropertyLib._HisDuocProperties.ChoPhepHuyChotThuoc);
					this.mnuChotCurrent.Enabled = (Utility.isValidGrid(this.grdPres) && Utility.sDbnull(this.grdPres.GetValue("trangthai_chot"), "-1") == "0");
				}
			}
		}

		// Token: 0x06000CB6 RID: 3254 RVA: 0x001978F0 File Offset: 0x00195AF0
		private void CauHinh()
		{
			this.chkDisplayPresdetail.Checked = PropertyLib._HisDuocProperties.Hienthichitietkhichotthuoc;
			this.splitContainer1.Panel2Collapsed = !this.chkDisplayPresdetail.Checked;
			this.dtNgayPhatThuoc.Enabled = PropertyLib._HisDuocProperties.Chophepnhapngaychot;
			this.mnuHuychotAll.Enabled = (this.m_dtDataDonThuoc.Select("trangthai_chot=1").Length > 0 && PropertyLib._HisDuocProperties.ChoPhepHuyChotThuoc);
			this.mnuHuychotCurrent.Enabled = (Utility.isValidGrid(this.grdPres) && Utility.sDbnull(this.grdPres.GetValue("trangthai_chot"), "-1") == "1" && PropertyLib._HisDuocProperties.ChoPhepHuyChotThuoc);
		}

		// Token: 0x06000CB7 RID: 3255 RVA: 0x001979C0 File Offset: 0x00195BC0
		private void chkByDate_CheckedChanged(object sender, EventArgs e)
		{
			this.dtToDate.Enabled = (this.dtFromdate.Enabled = this.chkByDate.Checked);
		}

		// Token: 0x06000CB8 RID: 3256 RVA: 0x001979F4 File Offset: 0x00195BF4
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			this.TimKiemThongTinDonThuoc();
		}

		// Token: 0x06000CB9 RID: 3257 RVA: 0x00197B88 File Offset: 0x00195D88
		private void TimKiemThongTinDonThuoc()
		{
			try
			{
				int num = -1;
				if (this.optDachot.Checked)
				{
					num = 1;
				}
				if (this.optChuachot.Checked)
				{
					num = 0;
				}
				int value = 0;
				string maKho = "-1";
				this.cmdPhatThuoc.Enabled = !this.optTatca.Checked;
				this.cmdPhatThuoc.Text = ((this.optDachot.Checked && PropertyLib._HisDuocProperties.ChoPhepHuyChotThuoc) ? "Hủy chốt" : "Chốt thuốc");
				this.cmdPhatThuoc.Tag = ((this.optDachot.Checked && PropertyLib._HisDuocProperties.ChoPhepHuyChotThuoc) ? "HUYCHOT" : "CHOT");
				string[] array = (from DataRow kho in this.m_dtKhothuoc.AsEnumerable()
				let y = Utility.sDbnull(kho[TDmucKho.Columns.IdKho])
				select y).ToArray<string>();
				if (Utility.sDbnull(this.cboKho.SelectedValue, "-1") != "-1")
				{
					maKho = Utility.sDbnull(this.cboKho.SelectedValue, "-1");
				}
				this.id_kho = Utility.Int16Dbnull(this.cboKho.SelectedValue, "-1");
				this.m_dtDataDonThuoc = SPs.ThuocTimkiemdonthuocChotcapphat(this.chkByDate.Checked ? this.dtFromdate.Value.ToString("dd/MM/yyyy") : "01/01/1900", this.chkByDate.Checked ? this.dtToDate.Value.ToString("dd/MM/yyyy") : "01/01/1900", new int?(value), this.cboObjectType.SelectedValue.ToString(), maKho, new int?(num), this.kieuthuoc_vt).GetDataSet().Tables[0];
				Utility.SetDataSourceForDataGridEx_BasicNofilter(this.grdPres, this.m_dtDataDonThuoc, true, true, (num == -1) ? "1=1" : ((num == 1) ? "NGAY_CHOT is not null" : "NGAY_CHOT is  null"), "ten_benhnhan asc");
				this.mnuHuychotAll.Enabled = (this.m_dtDataDonThuoc.Select("trangthai_chot=1").Length > 0 && PropertyLib._HisDuocProperties.ChoPhepHuyChotThuoc);
				this.mnuChotAll.Enabled = (this.m_dtDataDonThuoc.Select("trangthai_chot=0").Length > 0);
				if (this.grdPres.RowCount > 0)
				{
					this.grdPres.MoveFirst();
					this.grdPres_SelectionChanged(this.grdPres, new EventArgs());
				}
				if (this.grdPres.RowCount <= 0)
				{
					this.m_dtDataPresDetail.Rows.Clear();
				}
				this.ModifyCommand();
			}
			catch
			{
			}
			finally
			{
				this.cmdPhatThuoc.Visible = (this.optChuachot.Checked || PropertyLib._HisDuocProperties.ChoPhepHuyChotThuoc);
			}
		}

		// Token: 0x06000CBA RID: 3258 RVA: 0x00197EF4 File Offset: 0x001960F4
		private void grdPres_SelectionChanged(object sender, EventArgs e)
		{
			try
			{
				if (!this.splitContainer1.Panel2Collapsed)
				{
					if (this.grdPres.CurrentRow != null && this.grdPres.CurrentRow.RowType == RowType.Record)
					{
						this.Pres_ID = Utility.Int32Dbnull(this.grdPres.GetValue(TPhieuXuatthuocBenhnhan.Columns.IdDonthuoc));
						this.GetDataPresDetail();
					}
					else
					{
						this.grdPresDetail.DataSource = null;
					}
				}
				this.ModifyCommand();
			}
			catch
			{
			}
			finally
			{
				this.mnuHuychotAll.Enabled = (this.m_dtDataDonThuoc.Select("trangthai_chot=1").Length > 0 && PropertyLib._HisDuocProperties.ChoPhepHuyChotThuoc);
				this.mnuChotAll.Enabled = (this.m_dtDataDonThuoc.Select("trangthai_chot=0").Length > 0);
				this.mnuHuychotCurrent.Enabled = (Utility.isValidGrid(this.grdPres) && Utility.sDbnull(this.grdPres.GetValue("trangthai_chot"), "-1") == "1" && PropertyLib._HisDuocProperties.ChoPhepHuyChotThuoc);
				this.mnuChotCurrent.Enabled = (Utility.isValidGrid(this.grdPres) && Utility.sDbnull(this.grdPres.GetValue("trangthai_chot"), "-1") == "0");
			}
		}

		// Token: 0x06000CBB RID: 3259 RVA: 0x00198088 File Offset: 0x00196288
		private void ModifyCommand()
		{
			this.cmdPhatThuoc.Enabled = (Utility.isValidGrid(this.grdPres) && !this.optTatca.Checked);
		}

		// Token: 0x06000CBC RID: 3260 RVA: 0x001980B8 File Offset: 0x001962B8
		private void GetDataPresDetail()
		{
			int value = Utility.Int32Dbnull(this.grdPres.GetValue(TPhieuXuatthuocBenhnhan.Columns.IdPhieu));
			this.m_dtDataPresDetail = SPs.ThuocLaychitietcapphatNgoaitru(new int?(value)).GetDataSet().Tables[0];
			this.m_dtDataPresDetail.AcceptChanges();
			Utility.SetDataSourceForDataGridEx_Basic(this.grdPresDetail, this.m_dtDataPresDetail, true, true, "1=1", "ten_thuoc");
		}

		// Token: 0x06000CBD RID: 3261 RVA: 0x00198128 File Offset: 0x00196328
		private void frm_ChotcapphatThuoc_ngoaitru_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				base.Close();
			}
			if (e.KeyCode == Keys.F3)
			{
				this.cmdSearch.PerformClick();
			}
			if (e.KeyCode == Keys.F5)
			{
				this.grdPres_SelectionChanged(this.grdPres, new EventArgs());
			}
		}

		// Token: 0x06000CBE RID: 3262 RVA: 0x001981C4 File Offset: 0x001963C4
		private void cmdPhatThuoc_Click(object sender, EventArgs e)
		{
			string str = this.optDachot.Checked ? " hủy chốt" : " chốt thuốc";
			if (this.grdPres.GetCheckedRows().Length <= 0)
			{
				Utility.ShowMsg("Bạn cần chọn ít nhất một đơn thuốc để thực hiện thao tác " + str + "!");
			}
			else
			{
				List<int> lstIDDonthuoc = (from p in this.grdPres.GetCheckedRows().AsEnumerable<GridEXRow>()
				select Utility.Int32Dbnull(((DataRowView)p.DataRow)["id_donthuoc"], -1)).ToList<int>();
				try
				{
					Utility.SetMsg(this.uiStatusBar2.Panels["1"], "", false);
					if (Utility.AcceptQuestion("Bạn có chắc chắn " + str + " số liệu cấp phát thuốc cho các đơn thuốc được chọn hay không?", "Thông báo", true))
					{
						if (this.cmdPhatThuoc.Tag.ToString() == "CHOT")
						{
							if (new ChotThuoc().CHOT_CAPPHAT(lstIDDonthuoc, this.id_kho, this.dtNgayPhatThuoc.Value.Date) == ActionResult.Success)
							{
								foreach (GridEXRow gridEXRow in this.grdPres.GetCheckedRows())
								{
									gridEXRow.BeginEdit();
									gridEXRow.Cells["trangthai_chot"].Value = 1;
									gridEXRow.Cells["ngay_chot"].Value = this.dtNgayPhatThuoc.Value.Date;
									gridEXRow.EndEdit();
								}
								this.grdPres.Refetch();
								Utility.SetMsg(this.uiStatusBar2.Panels["1"], "Chốt số liệu thành công!", false);
							}
							else
							{
								Utility.SetMsg(this.uiStatusBar2.Panels["1"], "Chốt số liệu không thành công!Liên hệ VMS để được trợ giúp", true);
							}
						}
						else
						{
							frm_NhaplydoHuy frm_NhaplydoHuy = new frm_NhaplydoHuy();
							frm_NhaplydoHuy.ShowDialog();
							if (!frm_NhaplydoHuy.m_blnCancel)
							{
								if (new ChotThuoc().HUYCHOT_CAPPHAT(lstIDDonthuoc, this.id_kho, frm_NhaplydoHuy.ngay_thuchien, frm_NhaplydoHuy.ten) == ActionResult.Success)
								{
									foreach (GridEXRow gridEXRow in this.grdPres.GetCheckedRows())
									{
										gridEXRow.BeginEdit();
										gridEXRow.Cells["trangthai_chot"].Value = 0;
										gridEXRow.Cells["ngay_chot"].Value = DBNull.Value;
										gridEXRow.EndEdit();
									}
									this.m_dtDataDonThuoc.AcceptChanges();
									Utility.SetMsg(this.uiStatusBar2.Panels["1"], "Hủy chốt số liệu thành công!", false);
								}
								else
								{
									Utility.SetMsg(this.uiStatusBar2.Panels["1"], "Hủy chốt số liệu không thành công!Liên hệ VMS để được trợ giúp", true);
								}
							}
						}
					}
				}
				catch (Exception ex)
				{
					Utility.SetMsg(this.uiStatusBar2.Panels["1"], "Lỗi khi chốt số liệu:\n" + ex.Message, true);
				}
				finally
				{
					this.mnuHuychotAll.Enabled = (this.m_dtDataDonThuoc.Select("trangthai_chot=1").Length > 0 && PropertyLib._HisDuocProperties.ChoPhepHuyChotThuoc);
					this.mnuChotAll.Enabled = (this.m_dtDataDonThuoc.Select("trangthai_chot=0").Length > 0);
					this.mnuHuychotCurrent.Enabled = (Utility.isValidGrid(this.grdPres) && Utility.sDbnull(this.grdPres.GetValue("trangthai_chot"), "-1") == "1" && PropertyLib._HisDuocProperties.ChoPhepHuyChotThuoc);
					this.mnuChotCurrent.Enabled = (Utility.isValidGrid(this.grdPres) && Utility.sDbnull(this.grdPres.GetValue("trangthai_chot"), "-1") == "0");
				}
			}
		}

		// Token: 0x06000CBF RID: 3263 RVA: 0x00198644 File Offset: 0x00196844
		private void frm_ChotcapphatThuoc_ngoaitru_Load(object sender, EventArgs e)
		{
			DataBinding.BindDataCombobox(this.cboObjectType, THU_VIEN_CHUNG.LaydanhsachDoituongKcb(), DmucDoituongkcb.Columns.MaDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb, "---Chọn---", true);
			if (this.kieuthuoc_vt == "THUOC")
			{
				this.m_dtKhothuoc = CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_LE_NGOAITRU();
			}
			else
			{
				this.m_dtKhothuoc = CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_LE(new List<string>
				{
					"NGOAITRU"
				});
			}
			DataBinding.BindData(this.cboKho, this.m_dtKhothuoc, TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho);
			this.TimKiemThongTinDonThuoc();
			this.ModifyCommand();
			this.CauHinh();
		}

		// Token: 0x06000CC0 RID: 3264 RVA: 0x001986E6 File Offset: 0x001968E6
		private void chkDisplayPresdetail_CheckedChanged(object sender, EventArgs e)
		{
			this.splitContainer1.Panel2Collapsed = !this.chkDisplayPresdetail.Checked;
		}

		// Token: 0x06000CC1 RID: 3265 RVA: 0x00198704 File Offset: 0x00196904
		private void cmdConfig_Click(object sender, EventArgs e)
		{
			try
			{
				frm_Properties frm_Properties = new frm_Properties(PropertyLib._HisDuocProperties);
				frm_Properties.ShowDialog();
				this.CauHinh();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x04001613 RID: 5651
		private short id_kho = -1;

		// Token: 0x04001614 RID: 5652
		private int Distance = 488;

		// Token: 0x04001615 RID: 5653
		private bool b_Hasloaded = false;

		// Token: 0x04001616 RID: 5654
		private string FileName = string.Format("{0}/{1}", Application.StartupPath, string.Format("SplitterDistancefrm_PhieuXuatBN.txt", new object[0]));

		// Token: 0x04001617 RID: 5655
		private DataTable m_dtDataDonThuoc = new DataTable();

		// Token: 0x04001618 RID: 5656
		private DataTable m_dtDataPresDetail = new DataTable();

		// Token: 0x04001619 RID: 5657
		private string kieuthuoc_vt = "THUOC";

		// Token: 0x0400161A RID: 5658
		private DataTable m_dtKhothuoc = new DataTable();

		// Token: 0x0400161B RID: 5659
		private int Pres_ID = -1;
	}
}
