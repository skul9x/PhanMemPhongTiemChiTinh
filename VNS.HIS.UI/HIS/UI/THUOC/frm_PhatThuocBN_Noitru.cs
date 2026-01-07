using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using Janus.Windows.UI.StatusBar;
using SubSonic;
using VNS.HIS.DAL;
using VNS.HIS.NGHIEPVU.THUOC;
using VNS.HIS.UCs;
using VNS.Libs;

namespace VNS.HIS.UI.THUOC
{
	// Token: 0x020000B8 RID: 184
	public partial class frm_PhatThuocBN_Noitru : Form
	{
		// Token: 0x06000F53 RID: 3923 RVA: 0x001DDC30 File Offset: 0x001DBE30
		public frm_PhatThuocBN_Noitru(string kieu_thuoc_vt)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.kieu_thuoc_vt = kieu_thuoc_vt;
			this.InitEvents();
		}

		// Token: 0x06000F54 RID: 3924 RVA: 0x001DDC9F File Offset: 0x001DBE9F
		public void Startup(string idcapphat)
		{
			this.txtIDCapPhat.Text = idcapphat;
			this.txtIDCapPhat_KeyDown(this.txtIDCapPhat, new KeyEventArgs(Keys.Return));
		}

		// Token: 0x06000F55 RID: 3925 RVA: 0x001DDCC4 File Offset: 0x001DBEC4
		private void InitEvents()
		{
			base.Load += this.frm_PhatThuocBN_Noitru_Load;
			base.KeyDown += this.frm_PhatThuocBN_Noitru_KeyDown;
			this.txtIDCapPhat.KeyDown += this.txtIDCapPhat_KeyDown;
			this.grdPres.SelectionChanged += this.grdPres_SelectionChanged;
			this.grdPres.MouseDoubleClick += this.grdPres_MouseDoubleClick;
			this.cmdHuyXacNhan.Click += this.cmdHuyXacNhan_Click;
			this.cmdXacNhan.Click += this.cmdXacNhan_Click;
			this.optAll.CheckedChanged += this._CheckedChanged;
			this.optDalinh.CheckedChanged += this._CheckedChanged;
			this.optChualinh.CheckedChanged += this._CheckedChanged;
			this.txtBenhnhan._OnSelectionChanged += this.txtBenhnhan__OnSelectionChanged;
			this.txtBenhnhan._OnEnterMe += this.txtBenhnhan__OnEnterMe;
			this.grdChitiet.RootTable.Columns[TPhieuCapphatChitiet.Columns.ThucLinh].Visible = (THU_VIEN_CHUNG.Laygiatrithamsohethong("NOITRU_HIENTHI_THUCLINH_PHATTHUOC_BENHNHAN", "0", false) == "1");
			this.grdChitiet.RootTable.Columns[TPhieuCapphatChitiet.Columns.SoLuongtralai].Visible = !this.grdChitiet.RootTable.Columns[TPhieuCapphatChitiet.Columns.ThucLinh].Visible;
			this.grdChitiet.UpdatingCell += this.grdChitiet_UpdatingCell;
			this.mnuLinhthuocCurrent.Click += this.mnuLinhthuocCurrent_Click;
			this.mnuLinhthuocAll.Click += this.mnuLinhthuocAll_Click;
			this.mnuHuyLinhthuocCurrent.Click += this.mnuHuyLinhthuocCurrent_Click;
			this.mnuHuyLinhthuocAll.Click += this.mnuHuyLinhthuocAll_Click;
		}

		// Token: 0x06000F56 RID: 3926 RVA: 0x001DDEDC File Offset: 0x001DC0DC
		private void grdPres_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			this.grdPres_SelectionChanged(sender, new EventArgs());
		}

		// Token: 0x06000F57 RID: 3927 RVA: 0x001DDEEC File Offset: 0x001DC0EC
		private void txtBenhnhan__OnEnterMe()
		{
			this.cmdXacNhan.Focus();
		}

		// Token: 0x06000F58 RID: 3928 RVA: 0x001DDF64 File Offset: 0x001DC164
		private void mnuHuyLinhthuocAll_Click(object sender, EventArgs e)
		{
			try
			{
				if (Utility.isValidGrid(this.grdPres))
				{
					List<int> list = new List<int>();
					List<int> list2 = (from p in this.grdPres.GetDataRows().AsEnumerable<GridEXRow>()
					where Utility.Int32Dbnull(((DataRowView)p.DataRow)[TPhieuCapphatChitiet.Columns.DaLinh], -1) == 1
					select Utility.Int32Dbnull(((DataRowView)p.DataRow)["id_donthuoc"], -1)).ToList<int>();
					if (list2.Count > 0)
					{
						if (Utility.AcceptQuestion(string.Format("Bạn có chắc chắn hủy bệnh nhân lĩnh thuốc cho {0} đơn thuốc đang chọn hay không?", list2.Count.ToString()), "Thông báo", true))
						{
							frm_NhaplydoHuy frm_NhaplydoHuy = new frm_NhaplydoHuy();
							frm_NhaplydoHuy.ShowDialog();
							if (!frm_NhaplydoHuy.m_blnCancel)
							{
								if (CapphatThuocKhoa.BenhNhanLinhThuoc(this.idPhieucapphat, list2, 0, ref list) == ActionResult.Success)
								{
									foreach (GridEXRow gridEXRow in this.grdPres.GetDataRows())
									{
										if (list2.Contains(Utility.Int32Dbnull(gridEXRow.Cells["id_donthuoc"].Value, -1)))
										{
											gridEXRow.BeginEdit();
											gridEXRow.Cells["da_linh"].Value = 0;
											if (list.Count > 0 && list.Contains(Utility.Int32Dbnull(gridEXRow.Cells["id_donthuoc"].Value, -1)))
											{
												gridEXRow.Cells["not_valid"].Value = 1;
											}
											gridEXRow.EndEdit();
										}
									}
									this.grdPres.Refetch();
									Utility.SetMsg(this.uiStatusBar2.Panels["Msg"], "Hủy lĩnh thuốc thành công!", false);
								}
								else
								{
									Utility.SetMsg(this.uiStatusBar2.Panels["Msg"], "Hủy lĩnh thuóc không thành công!Liên hệ VMS để được trợ giúp", true);
								}
								this.mnuHuyLinhthuocAll.Enabled = (this.m_Donthuoc.Select("da_linh=1").Length > 0);
								this.mnuLinhthuocAll.Enabled = (this.m_Donthuoc.Select("da_linh=0").Length > 0);
								this.mnuHuyLinhthuocCurrent.Enabled = (Utility.isValidGrid(this.grdPres) && Utility.sDbnull(this.grdPres.GetValue("da_linh"), "-1") == "1");
								this.mnuLinhthuocCurrent.Enabled = (Utility.isValidGrid(this.grdPres) && Utility.sDbnull(this.grdPres.GetValue("da_linh"), "-1") == "0");
								if (list.Count > 0)
								{
									Utility.ShowMsg("Chú ý: Một số đơn thuốc bạn chọn chứa thuốc trả lại đã được tổng hợp trong phiếu trả thuốc thừa nên hệ thống bỏ qua không thực hiện và đánh dấu màu đỏ. Đề nghị bạn kiểm tra lại");
								}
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

		// Token: 0x06000F59 RID: 3929 RVA: 0x001DE2C0 File Offset: 0x001DC4C0
		private void mnuHuyLinhthuocCurrent_Click(object sender, EventArgs e)
		{
			try
			{
				if (Utility.isValidGrid(this.grdPres))
				{
					List<int> list = new List<int>();
					List<int> lstIdDonthuoc = new List<int>
					{
						Utility.Int32Dbnull(this.grdPres.GetValue("id_donthuoc"), -1)
					};
					if (Utility.AcceptQuestion("Bạn có chắc chắn hủy lĩnh thuốc cho Bệnh nhân đang chọn hay không?", "Thông báo", true))
					{
						if (Trathuocthua.ThuocNoitruKiemtraThuoctralai((long)this.idPhieucapphat, Utility.Int64Dbnull(this.grdPres.GetValue("id_donthuoc"))))
						{
							Utility.ShowMsg("Đơn thuốc của bệnh nhân bạn đang chọn đã có chi tiết được tổng hợp trả thuốc thừa nên không thể đánh dấu hủy lĩnh thuốc được.\nĐề nghị bạn kiểm tra lại!");
						}
						else
						{
							if (CapphatThuocKhoa.BenhNhanLinhThuoc(this.idPhieucapphat, lstIdDonthuoc, 0, ref list) == ActionResult.Success)
							{
								this.grdPres.CurrentRow.BeginEdit();
								this.grdPres.CurrentRow.Cells["da_linh"].Value = 0;
								if (list.Count > 0 && list.Contains(Utility.Int32Dbnull(this.grdPres.CurrentRow.Cells["id_donthuoc"].Value, -1)))
								{
									this.grdPres.CurrentRow.Cells["not_valid"].Value = 1;
								}
								this.grdPres.CurrentRow.EndEdit();
								this.grdPres.Refetch();
								Utility.SetMsg(this.uiStatusBar2.Panels["Msg"], "Hủy lĩnh thuốc thành công!", false);
							}
							else
							{
								Utility.SetMsg(this.uiStatusBar2.Panels["Msg"], "Hủy lĩnh thuốc không thành công!Liên hệ VMS để được trợ giúp", true);
							}
							this.mnuHuyLinhthuocAll.Enabled = (this.m_Donthuoc.Select("da_linh=1").Length > 0);
							this.mnuLinhthuocAll.Enabled = (this.m_Donthuoc.Select("da_linh=0").Length > 0);
							this.mnuHuyLinhthuocCurrent.Enabled = (Utility.isValidGrid(this.grdPres) && Utility.sDbnull(this.grdPres.GetValue("da_linh"), "-1") == "1");
							this.mnuLinhthuocCurrent.Enabled = (Utility.isValidGrid(this.grdPres) && Utility.sDbnull(this.grdPres.GetValue("da_linh"), "-1") == "0");
							if (list.Count > 0)
							{
								Utility.ShowMsg("Chú ý: Một số đơn thuốc bạn chọn chứa thuốc trả lại đã được tổng hợp trong phiếu trả thuốc thừa nên hệ thống bỏ qua không thực hiện và đánh dấu màu đỏ. Đề nghị bạn kiểm tra lại");
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000F5A RID: 3930 RVA: 0x001DE604 File Offset: 0x001DC804
		private void mnuLinhthuocAll_Click(object sender, EventArgs e)
		{
			try
			{
				if (Utility.isValidGrid(this.grdPres))
				{
					List<int> list = new List<int>();
					List<int> list2 = (from p in this.grdPres.GetDataRows().AsEnumerable<GridEXRow>()
					where Utility.Int32Dbnull(((DataRowView)p.DataRow)["da_linh"], -1) == 0
					select Utility.Int32Dbnull(((DataRowView)p.DataRow)["id_donthuoc"], -1)).ToList<int>();
					if (list2.Count > 0)
					{
						if (Utility.AcceptQuestion(string.Format("Bạn có chắc chắn xác nhận cho các Bệnh nhân đang chọn đã lĩnh thuốc hay không?", list2.Count.ToString()), "Thông báo", true))
						{
							if (CapphatThuocKhoa.BenhNhanLinhThuoc(this.idPhieucapphat, list2, 1, ref list) == ActionResult.Success)
							{
								foreach (GridEXRow gridEXRow in this.grdPres.GetDataRows())
								{
									if (list2.Contains(Utility.Int32Dbnull(gridEXRow.Cells["id_donthuoc"].Value, -1)))
									{
										gridEXRow.BeginEdit();
										gridEXRow.Cells["da_linh"].Value = 1;
										if (list.Count > 0 && list.Contains(Utility.Int32Dbnull(gridEXRow.Cells["id_donthuoc"].Value, -1)))
										{
											gridEXRow.Cells["not_valid"].Value = 1;
										}
										gridEXRow.EndEdit();
									}
								}
								this.grdPres.Refetch();
								Utility.SetMsg(this.uiStatusBar2.Panels["Msg"], "Xác nhận Bệnh nhân lĩnh thuốc thành công!", false);
							}
							else
							{
								Utility.SetMsg(this.uiStatusBar2.Panels["Msg"], "Xác nhận Bệnh nhân lĩnh thuốc không thành công!Liên hệ VMS để được trợ giúp", true);
							}
							this.mnuHuyLinhthuocAll.Enabled = (this.m_Donthuoc.Select("da_linh=1").Length > 0);
							this.mnuLinhthuocAll.Enabled = (this.m_Donthuoc.Select("da_linh=0").Length > 0);
							this.mnuHuyLinhthuocCurrent.Enabled = (Utility.isValidGrid(this.grdPres) && Utility.sDbnull(this.grdPres.GetValue("da_linh"), "-1") == "1");
							this.mnuLinhthuocCurrent.Enabled = (Utility.isValidGrid(this.grdPres) && Utility.sDbnull(this.grdPres.GetValue("da_linh"), "-1") == "0");
							if (list.Count > 0)
							{
								Utility.ShowMsg("Chú ý: Một số đơn thuốc bạn chọn chứa thuốc trả lại đã được tổng hợp trong phiếu trả thuốc thừa nên hệ thống bỏ qua không thực hiện và đánh dấu màu đỏ. Đề nghị bạn kiểm tra lại");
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

		// Token: 0x06000F5B RID: 3931 RVA: 0x001DE940 File Offset: 0x001DCB40
		private void mnuLinhthuocCurrent_Click(object sender, EventArgs e)
		{
			if (Utility.isValidGrid(this.grdPres))
			{
				List<int> list = new List<int>();
				List<int> lstIdDonthuoc = new List<int>
				{
					Utility.Int32Dbnull(this.grdPres.GetValue("id_donthuoc"), -1)
				};
				if (Utility.AcceptQuestion("Bạn có chắc chắn xác nhận Bệnh nhân đang chọn lĩnh thuốc hay không?", "Thông báo", true))
				{
					if (Trathuocthua.ThuocNoitruKiemtraThuoctralai((long)this.idPhieucapphat, Utility.Int64Dbnull(this.grdPres.GetValue("id_donthuoc"))))
					{
						Utility.ShowMsg("Đơn thuốc của bệnh nhân bạn đang chọn đã có chi tiết được tổng hợp trả thuốc thừa nên không thể đánh dấu lĩnh thuốc được.\nĐề nghị bạn kiểm tra lại!");
					}
					else
					{
						if (CapphatThuocKhoa.BenhNhanLinhThuoc(this.idPhieucapphat, lstIdDonthuoc, 1, ref list) == ActionResult.Success)
						{
							this.grdPres.CurrentRow.BeginEdit();
							this.grdPres.CurrentRow.Cells["da_linh"].Value = 1;
							if (list.Count > 0 && list.Contains(Utility.Int32Dbnull(this.grdPres.CurrentRow.Cells["id_donthuoc"].Value, -1)))
							{
								this.grdPres.CurrentRow.Cells["not_valid"].Value = 1;
							}
							this.grdPres.CurrentRow.EndEdit();
							this.grdPres.Refetch();
							Utility.SetMsg(this.uiStatusBar2.Panels["Msg"], "Xác nhận Bệnh nhân lĩnh thuốc thành công!", false);
						}
						else
						{
							Utility.SetMsg(this.uiStatusBar2.Panels["Msg"], "Xác nhận Bệnh nhân lĩnh thuốc không thành công!Liên hệ VMS để được trợ giúp", true);
						}
						this.mnuHuyLinhthuocAll.Enabled = (this.m_Donthuoc.Select("da_linh=1").Length > 0);
						this.mnuLinhthuocAll.Enabled = (this.m_Donthuoc.Select("da_linh=0").Length > 0);
						this.mnuHuyLinhthuocCurrent.Enabled = (Utility.isValidGrid(this.grdPres) && Utility.sDbnull(this.grdPres.GetValue("da_linh"), "-1") == "1");
						this.mnuLinhthuocCurrent.Enabled = (Utility.isValidGrid(this.grdPres) && Utility.sDbnull(this.grdPres.GetValue("da_linh"), "-1") == "0");
						if (list.Count > 0)
						{
							Utility.ShowMsg("Chú ý: Một số đơn thuốc bạn chọn chứa thuốc trả lại đã được tổng hợp trong phiếu trả thuốc thừa nên hệ thống bỏ qua không thực hiện và đánh dấu màu đỏ. Đề nghị bạn kiểm tra lại");
						}
					}
				}
			}
		}

		// Token: 0x06000F5C RID: 3932 RVA: 0x001DEBE8 File Offset: 0x001DCDE8
		private void grdChitiet_UpdatingCell(object sender, UpdatingCellEventArgs e)
		{
			try
			{
				if (Utility.isValidGrid(this.grdChitiet))
				{
					int num = Utility.Int32Dbnull(Utility.getValueOfGridCell(this.grdChitiet, TPhieuCapphatChitiet.Columns.TrangthaiTralai), 0);
					int num2 = Utility.Int32Dbnull(Utility.getValueOfGridCell(this.grdChitiet, TPhieuCapphatChitiet.Columns.IdPhieutralai), 0);
					long id_chitiet = Utility.Int64Dbnull(Utility.getValueOfGridCell(this.grdChitiet, TPhieuCapphatChitiet.Columns.IdChitiet), 0);
					int num3 = Utility.Int32Dbnull(this.grdChitiet.CurrentRow.Cells[TPhieuCapphatChitiet.Columns.SoLuong].Value, -1);
					if (num == 1)
					{
						Utility.ShowMsg("Chi tiết này đã được tổng hợp thành phiếu trả thuốc thừa nên bạn không thể thay đổi lại thông tin số lượng thực lĩnh(hoặc số lượng trả lại) nữa\nMời bạn kiểm tra lại");
						e.Cancel = true;
					}
					else if (num == 2)
					{
						Utility.ShowMsg("Chi tiết này đã được tổng hợp thành phiếu trả thuốc thừa và đã trả lại kho thuốc nên bạn không thể thay đổi lại thông tin số lượng thực lĩnh(hoặc số lượng trả lại) nữa\nMời bạn kiểm tra lại");
						e.Cancel = true;
					}
					else if (num2 > 0)
					{
						Utility.ShowMsg("Chi tiết này đã được tổng hợp thành phiếu trả thuốc thừa nên bạn không thể thay đổi lại thông tin số lượng thực lĩnh(hoặc số lượng trả lại) nữa\nMời bạn kiểm tra lại");
						e.Cancel = true;
					}
					else
					{
						int num4 = Utility.Int32Dbnull(e.Value, 0);
						if (num4 > num3)
						{
							Utility.ShowMsg(string.Format("Số lượng thực lĩnh (hoặc trả lại) phải nhỏ hơn hoặc bằng số lượng kê {0}", num3.ToString()));
							e.Cancel = true;
						}
						else
						{
							this.grdChitiet.CurrentRow.BeginEdit();
							int value;
							int value2;
							if (e.Column.Key == TPhieuCapphatChitiet.Columns.SoLuongtralai)
							{
								value = num4;
								value2 = num3 - num4;
								this.grdChitiet.CurrentRow.Cells[TPhieuCapphatChitiet.Columns.ThucLinh].Value = num3 - num4;
							}
							else
							{
								value2 = num4;
								value = num3 - num4;
								this.grdChitiet.CurrentRow.Cells[TPhieuCapphatChitiet.Columns.SoLuongtralai].Value = num3 - num4;
							}
							this.grdChitiet.CurrentRow.EndEdit();
							this.grdChitiet.Refetch();
							CapphatThuocKhoa.CapnhatThuclinh(id_chitiet, value2, value);
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06000F5D RID: 3933 RVA: 0x001DEEB8 File Offset: 0x001DD0B8
		private void txtBenhnhan__OnSelectionChanged()
		{
			try
			{
				int _idBn = Utility.Int32Dbnull(this.txtBenhnhan.MyID, -1);
				string _maluotkham = Utility.sDbnull(this.txtBenhnhan.MyCode, "-1");
				if (_idBn > 0)
				{
					IEnumerable<GridEXRow> source = from p in this.grdPres.GetDataRows()
					where Utility.Int32Dbnull(p.Cells[TPhieuCapphatChitiet.Columns.IdBenhnhan].Value, 0) == _idBn && Utility.sDbnull(p.Cells[TPhieuCapphatChitiet.Columns.MaLuotkham].Value, 0) == _maluotkham
					select p;
					if (source.Count<GridEXRow>() > 0)
					{
						this.grdPres.MoveTo(source.First<GridEXRow>());
					}
				}
				else
				{
					this.grdPres.MoveFirst();
				}
			}
			catch
			{
			}
			finally
			{
			}
		}

		// Token: 0x06000F5E RID: 3934 RVA: 0x001DEF9C File Offset: 0x001DD19C
		private void _CheckedChanged(object sender, EventArgs e)
		{
			if (this.hasLoaded)
			{
				this.FilterMe();
			}
		}

		// Token: 0x06000F5F RID: 3935 RVA: 0x001DEFC0 File Offset: 0x001DD1C0
		private void FilterMe()
		{
			try
			{
				string rowFilter = "1=1";
				if (this.optDalinh.Checked)
				{
					rowFilter = "da_linh=1";
				}
				else if (this.optChualinh.Checked)
				{
					rowFilter = "da_linh=0";
				}
				this.m_Donthuoc.DefaultView.RowFilter = rowFilter;
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
			this.ModifyCommands();
		}

		// Token: 0x06000F60 RID: 3936 RVA: 0x001DF040 File Offset: 0x001DD240
		private void frm_PhatThuocBN_Noitru_Load(object sender, EventArgs e)
		{
			this.ModifyCommands();
			this.txtIDCapPhat.Focus();
			this.txtIDCapPhat.SelectAll();
		}

		// Token: 0x06000F61 RID: 3937 RVA: 0x001DF064 File Offset: 0x001DD264
		private void SearchData()
		{
			try
			{
				this.hasLoaded = false;
				this.txtBenhnhan.ClearMe();
				this.idPhieucapphat = -1;
				if (this.m_Donthuoc != null)
				{
					this.m_Donthuoc.Rows.Clear();
				}
				if (this.dtChitietcapphattheodon != null)
				{
					this.dtChitietcapphattheodon.Rows.Clear();
				}
				if (!this.CheckIDCapPhat())
				{
					Utility.ShowMsg("Phiếu lĩnh thuốc không tồn tại hoặc chưa được xác nhận tại khoa Dược. Đề nghị bạn kiểm tra hoặc liên hệ lại khoa Dược");
				}
				else
				{
					this.GetData();
				}
			}
			catch (Exception ex)
			{
			}
			finally
			{
				this.hasLoaded = true;
				this.grdPres_SelectionChanged(this.grdPres, new EventArgs());
				this.ModifyCommands();
			}
		}

		// Token: 0x06000F62 RID: 3938 RVA: 0x001DF138 File Offset: 0x001DD338
		private bool CheckIDCapPhat()
		{
			TPhieuCapphatNoitru tphieuCapphatNoitru = ReadOnlyRecord<TPhieuCapphatNoitru>.FetchByID(Utility.Int32Dbnull(this.txtIDCapPhat.Text));
			return tphieuCapphatNoitru != null && Utility.Int32Dbnull(tphieuCapphatNoitru.TrangThai) == 1;
		}

		// Token: 0x06000F63 RID: 3939 RVA: 0x001DF190 File Offset: 0x001DD390
		private void GetData()
		{
			this.idPhieucapphat = Utility.Int32Dbnull(this.txtIDCapPhat.Text);
			this.m_Donthuoc = SPs.ThuocNoitruTimkiemDonthuocTheophieutonghopthuocnoitru(new int?(this.idPhieucapphat), this.kieu_thuoc_vt, new short?(-1)).GetDataSet().Tables[0];
			Utility.SetDataSourceForDataGridEx_Basic(this.grdPres, this.m_Donthuoc, true, true, "1=1", "ten_benhnhan,tuoi,gioi_tinh");
			this.txtBenhnhan.Init(this.m_Donthuoc, new List<string>
			{
				TPhieuCapphatChitiet.Columns.IdBenhnhan,
				TPhieuCapphatChitiet.Columns.MaLuotkham,
				KcbDanhsachBenhnhan.Columns.TenBenhnhan
			});
			this.txtBenhnhan.Focus();
		}

		// Token: 0x06000F64 RID: 3940 RVA: 0x001DF250 File Offset: 0x001DD450
		private void ModifyCommands()
		{
			try
			{
				this.pnlFilter.Enabled = (this.m_Donthuoc != null && this.m_Donthuoc.Rows.Count > 0);
				this.pnlAct.Enabled = (Utility.isValidGrid(this.grdPres) && Utility.isValidGrid(this.grdChitiet));
				this.cmdXacNhan.Enabled = (Utility.sDbnull(Utility.GetValueFromGridColumn(this.grdPres, "Da_linh"), "0") == "0");
				this.cmdHuyXacNhan.Enabled = !this.cmdXacNhan.Enabled;
				this.mnuHuyLinhthuocAll.Enabled = (this.m_Donthuoc != null && this.m_Donthuoc.Select("da_linh=1").Length > 0);
				this.mnuLinhthuocAll.Enabled = (this.m_Donthuoc != null && this.m_Donthuoc.Select("da_linh=0").Length > 0);
				this.mnuHuyLinhthuocCurrent.Enabled = (this.m_Donthuoc != null && Utility.isValidGrid(this.grdPres) && Utility.sDbnull(this.grdPres.GetValue("da_linh"), "-1") == "1");
				this.mnuLinhthuocCurrent.Enabled = (this.m_Donthuoc != null && Utility.isValidGrid(this.grdPres) && Utility.sDbnull(this.grdPres.GetValue("da_linh"), "-1") == "0");
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000F65 RID: 3941 RVA: 0x001DF410 File Offset: 0x001DD610
		private void grdPres_SelectionChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.hasLoaded && Utility.isValidGrid(this.grdPres))
				{
					int value = Utility.Int32Dbnull(this.grdPres.CurrentRow.Cells[TPhieuCapphatChitiet.Columns.IdDonthuoc].Value);
					string text = Utility.sDbnull(this.grdPres.CurrentRow.Cells[TPhieuCapphatNoitru.Columns.KieuThuocVt].Value);
					this.dtChitietcapphattheodon = SPs.ThuocNoitruLaychitietdonthuocTheophieulinhthuocnoitru(new int?(this.idPhieucapphat), new int?(value)).GetDataSet().Tables[0];
					Utility.SetDataSourceForDataGridEx_Basic(this.grdChitiet, this.dtChitietcapphattheodon, true, true, "1=1", "");
				}
			}
			catch (Exception ex)
			{
			}
			finally
			{
				this.ModifyCommands();
			}
		}

		// Token: 0x06000F66 RID: 3942 RVA: 0x001DF508 File Offset: 0x001DD708
		private void cmdXacNhan_Click(object sender, EventArgs e)
		{
			ActionResult actionResult = CapphatThuocKhoa.BenhNhanLinhThuoc(this.dtChitietcapphattheodon, 1);
			ActionResult actionResult2 = actionResult;
			if (actionResult2 != ActionResult.Error)
			{
				if (actionResult2 == ActionResult.Success)
				{
					this.UpdateGird(1);
					this.ModifyCommands();
				}
			}
			else
			{
				Utility.ShowMsg("Lỗi khi xác nhận Bệnh nhân lĩnh thuốc nội trú");
			}
		}

		// Token: 0x06000F67 RID: 3943 RVA: 0x001DF550 File Offset: 0x001DD750
		private void cmdHuyXacNhan_Click(object sender, EventArgs e)
		{
			ActionResult actionResult = CapphatThuocKhoa.BenhNhanLinhThuoc(this.dtChitietcapphattheodon, 0);
			ActionResult actionResult2 = actionResult;
			if (actionResult2 != ActionResult.Error)
			{
				if (actionResult2 == ActionResult.Success)
				{
					this.UpdateGird(0);
					this.ModifyCommands();
				}
			}
			else
			{
				Utility.ShowMsg("Lỗi khi hủy xác nhận Bệnh nhân lĩnh thuốc nội trú");
			}
		}

		// Token: 0x06000F68 RID: 3944 RVA: 0x001DF598 File Offset: 0x001DD798
		private void UpdateGird(int isdalinh)
		{
			this.grdPres.CurrentRow.BeginEdit();
			this.grdPres.CurrentRow.Cells["DA_LINH"].Value = isdalinh;
			this.grdPres.CurrentRow.EndEdit();
			this.grdPres.UpdateData();
			this.m_Donthuoc.AcceptChanges();
		}

		// Token: 0x06000F69 RID: 3945 RVA: 0x001DF608 File Offset: 0x001DD808
		private void frm_PhatThuocBN_Noitru_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.S && e.Control)
			{
				this.cmdXacNhan.PerformClick();
			}
			if (e.KeyCode == Keys.D && e.Control)
			{
				this.cmdHuyXacNhan.PerformClick();
			}
			if (e.KeyCode == Keys.F3 || (e.Control && e.KeyCode == Keys.F))
			{
				this.txtIDCapPhat.Focus();
				this.txtIDCapPhat.SelectAll();
			}
			else if (e.KeyCode == Keys.F2)
			{
				this.txtBenhnhan.Focus();
				this.txtBenhnhan.SelectAll();
			}
			else if (e.KeyCode == Keys.Escape)
			{
				base.Close();
			}
		}

		// Token: 0x06000F6A RID: 3946 RVA: 0x001DF6F0 File Offset: 0x001DD8F0
		private void txtIDCapPhat_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				if (Utility.IsNumeric(this.txtIDCapPhat.Text))
				{
					this.SearchData();
				}
				else
				{
					this.txtIDCapPhat.Focus();
					this.txtIDCapPhat.SelectAll();
				}
			}
		}

		// Token: 0x040019D2 RID: 6610
		private DataTable m_Donthuoc = new DataTable();

		// Token: 0x040019D3 RID: 6611
		private bool hasLoaded = false;

		// Token: 0x040019D4 RID: 6612
		private int idPhieucapphat = -1;

		// Token: 0x040019D5 RID: 6613
		private DataTable m_Thuoc = new DataTable();

		// Token: 0x040019D6 RID: 6614
		private string kieu_thuoc_vt = "THUOC";

		// Token: 0x040019D7 RID: 6615
		private DataTable dtChitietcapphattheodon = null;
	}
}
