using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using Janus.Windows.CalendarCombo;
using Janus.Windows.Common.Layouts;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using Janus.Windows.UI.Dock;
using Janus.Windows.UI.Tab;
using NLog;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.Forms.Cauhinh;
using VNS.HIS.UI.Forms.NGOAITRU;
using VNS.HIS.UI.NGOAITRU;
using VNS.Libs;
using VNS.Libs.AppUI;
using VNS.Properties;
using VNS.UCs;
using VNS.UI.QMS;

namespace VNS.HIS.UI.NOITRU
{
	// Token: 0x020000D7 RID: 215
	public partial class frm_TonghopRavien : Form
	{
		// Token: 0x060013BF RID: 5055 RVA: 0x00277524 File Offset: 0x00275724
		public frm_TonghopRavien(string khoanoitrutonghop)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this._khoanoitrutonghop = (khoanoitrutonghop == "1");
			base.KeyPreview = true;
			this.log = LogManager.GetCurrentClassLogger();
			this.dtInput_Date.Value = globalVariables.SysDate;
			this.Cauhinh();
			this.InitEvents();
		}

		// Token: 0x060013C0 RID: 5056 RVA: 0x00277800 File Offset: 0x00275A00
		private void InitEvents()
		{
			base.FormClosing += this.frm_LAOKHOA_Add_TIEPDON_BN_FormClosing;
			base.Load += this.frm_TonghopRavien_Load;
			base.KeyDown += this.frm_TonghopRavien_KeyDown;
			this.txtPatient_Code.KeyDown += this.txtPatient_Code_KeyDown;
			this.grdGoidichvu.SelectionChanged += this.grdGoidichvu_SelectionChanged;
			this.grdGoidichvu.DoubleClick += this.grdGoidichvu_DoubleClick;
			this.grdAssignDetail.CellUpdated += this.grdAssignDetail_CellUpdated;
			this.grdAssignDetail.SelectionChanged += this.grdAssignDetail_SelectionChanged;
			this.grdPhieudieutri.ColumnButtonClick += this.grdPhieudieutri_ColumnButtonClick;
			this.grdPhieudieutri.SelectionChanged += this.grdPhieudieutri_SelectionChanged;
			this.cmdThemgoiDV.Click += this.cmdThemgoiDV_Click;
			this.cmdSuagoiDV.Click += this.cmdSuagoiDV_Click;
			this.cmdXoagoiDV.Click += this.cmdXoagoiDV_Click;
			this.grdPresDetail.SelectionChanged += this.grdPresDetail_SelectionChanged;
			this.grdVTTH.SelectionChanged += this.grdVTTH_SelectionChanged;
			this.grdChiphithem.SelectionChanged += this.grdChiphithem_SelectionChanged;
			this.cmdChuyengoi.Click += this.cmdChuyengoi_Click;
			this.grdBuongGiuong.UpdatingCell += this.grdBuongGiuong_UpdatingCell;
			this.lnkSize.Click += this.lnkSize_Click;
			this.cmdXacnhan.Click += this.cmdXacnhan_Click;
			this.cmdTonghop.Click += this.cmdTonghop_Click;
			this.cmdInphoiBHYT.Click += this.cmdInphoiBHYT_Click;
			this.cmdRavien.Click += this.cmdRavien_Click;
			this.cmdThemchiphithem.Click += this.cmdThemchiphithem_Click;
			this.cmdSuachiphithem.Click += this.cmdSuachiphithem_Click;
			this.cmdXoachiphithem.Click += this.cmdXoachiphithem_Click;
			this.lnkViewAll.Click += this.lnkViewAll_Click;
			this.mnuTronggoi.Click += this.mnuTronggoi_Click;
			this.mnuTutuc.Click += this.mnuTutuc_Click;
			this.mnuCancel.Click += this.mnuCancel_Click;
		}

		// Token: 0x060013C1 RID: 5057 RVA: 0x00277AD0 File Offset: 0x00275CD0
		private void grdBuongGiuong_UpdatingCell(object sender, UpdatingCellEventArgs e)
		{
			try
			{
				long num = Utility.Int64Dbnull(Utility.getValueOfGridCell(this.grdBuongGiuong, NoitruPhanbuonggiuong.Columns.Id));
				if (e.Column.Key == "don_gia")
				{
					noitru_nhapvien.Capnhatgia(num, Utility.DecimaltoDbnull(e.Value, 0), 1);
					DataRow[] array = this.m_dtBuongGiuong.Select(NoitruPhanbuonggiuong.Columns.Id + "=" + num);
					if (array.Length > 0)
					{
						array[0][NoitruPhanbuonggiuong.Columns.DonGia] = e.Value;
						array[0]["thanh_tien"] = Utility.DecimaltoDbnull(array[0][NoitruPhanbuonggiuong.Columns.DonGia], 0) * Utility.DecimaltoDbnull(array[0][NoitruPhanbuonggiuong.Columns.SoLuong], 0);
					}
					this.m_dtBuongGiuong.AcceptChanges();
				}
				else if (e.Column.Key == "so_luong")
				{
					noitru_nhapvien.CapnhatSoluong(num, Utility.DecimaltoDbnull(e.Value, 0), 1);
					DataRow[] array = this.m_dtBuongGiuong.Select(NoitruPhanbuonggiuong.Columns.Id + "=" + num);
					if (array.Length > 0)
					{
						array[0][NoitruPhanbuonggiuong.Columns.SoLuong] = e.Value;
						array[0]["thanh_tien"] = Utility.DecimaltoDbnull(array[0][NoitruPhanbuonggiuong.Columns.DonGia], 0) * Utility.DecimaltoDbnull(array[0][NoitruPhanbuonggiuong.Columns.SoLuong], 0);
					}
					this.m_dtBuongGiuong.AcceptChanges();
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x060013C2 RID: 5058 RVA: 0x00277CCC File Offset: 0x00275ECC
		private void mnuCancel_Click(object sender, EventArgs e)
		{
			GridEX gridEX = this.grdAssignDetail;
			try
			{
				if (this.objLuotkham.TrangthaiNoitru == 5)
				{
					Utility.ShowMsg("Bệnh nhân đã được duyệt thanh toán nội trú nên bạn không thể sửa lại trạng thái tổng hợp nội trú");
				}
				else if (Utility.Byte2Bool(this.objLuotkham.TthaiThanhtoannoitru) || this.objLuotkham.TrangthaiNoitru == 6)
				{
					Utility.ShowMsg("Bệnh nhân đã được thanh toán nội trú nên bạn không thể hủy các dịch vụ của Bệnh nhân");
				}
				else
				{
					string name = ((ContextMenuStrip)((ToolStripMenuItem)sender).Owner).SourceControl.Name;
					if (this.mnuCancel.Tag.ToString() == "0")
					{
						if (name == this.grdAssignDetail.Name)
						{
							long num = Utility.Int64Dbnull(Utility.GetValueFromGridColumn(this.grdAssignDetail, KcbChidinhclsChitiet.Columns.IdChitietchidinh), -1);
							int num2 = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdAssignDetail, KcbChidinhclsChitiet.Columns.TrangThai, "0"), 0);
							int num3 = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdAssignDetail, KcbChidinhclsChitiet.Columns.TrangthaiThanhtoan, "0"), 0);
							if (num2 >= 3)
							{
								Utility.ShowMsg("Chỉ định bạn đang chọn đã có kết quả nên không cho phép hủy. Đề nghị bạn kiểm tra lại");
							}
							else if (num3 > 0)
							{
								Utility.ShowMsg("Chỉ định bạn đang chọn đã thanh toán nên không cho phép hủy. Đề nghị bạn kiểm tra lại");
							}
							else
							{
								new Update(KcbChidinhclsChitiet.Schema).Set(KcbChidinhclsChitiet.Columns.TrangthaiHuy).EqualTo(1).Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(num).Execute();
								this.grdAssignDetail.CurrentRow.BeginEdit();
								this.grdAssignDetail.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.TrangthaiHuy].Value = 1;
								this.grdAssignDetail.CurrentRow.EndEdit();
								gridEX = this.grdAssignDetail;
							}
						}
						else if (name == this.grdPresDetail.Name)
						{
							long num = Utility.Int64Dbnull(Utility.GetValueFromGridColumn(this.grdPresDetail, KcbDonthuocChitiet.Columns.IdChitietdonthuoc), -1);
							int num4 = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdPresDetail, KcbDonthuocChitiet.Columns.TrangThai, "0"), 0);
							int num3 = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdPresDetail, KcbDonthuocChitiet.Columns.TrangthaiThanhtoan, "0"), 0);
							if (num4 >= 1)
							{
								Utility.ShowMsg("Thuốc bạn đang chọn đã được cấp phát nên không cho phép hủy. Đề nghị bạn kiểm tra lại");
							}
							else if (num3 > 0)
							{
								Utility.ShowMsg("Thuốc bạn đang chọn đã thanh toán nên không cho phép hủy. Đề nghị bạn kiểm tra lại");
							}
							else
							{
								new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.TrangthaiHuy).EqualTo(1).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(num).Execute();
								this.grdPresDetail.CurrentRow.BeginEdit();
								this.grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.TrangthaiHuy].Value = 1;
								this.grdPresDetail.CurrentRow.EndEdit();
								gridEX = this.grdPresDetail;
							}
						}
						else
						{
							long num = Utility.Int64Dbnull(Utility.GetValueFromGridColumn(this.grdPresDetail, KcbDonthuocChitiet.Columns.IdChitietdonthuoc), -1);
							int num4 = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdPresDetail, KcbDonthuocChitiet.Columns.TrangThai, "0"), 0);
							int num3 = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdPresDetail, KcbDonthuocChitiet.Columns.TrangthaiThanhtoan, "0"), 0);
							if (num4 >= 1)
							{
								Utility.ShowMsg("Vật tư bạn đang chọn đã được cấp phát nên không cho phép hủy. Đề nghị bạn kiểm tra lại");
							}
							else if (num3 > 0)
							{
								Utility.ShowMsg("Vật tư bạn đang chọn đã thanh toán nên không cho phép hủy. Đề nghị bạn kiểm tra lại");
							}
							else
							{
								new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.TrangthaiHuy).EqualTo(1).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(num).Execute();
								this.grdPresDetail.CurrentRow.BeginEdit();
								this.grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.TrangthaiHuy].Value = 1;
								this.grdPresDetail.CurrentRow.EndEdit();
								gridEX = this.grdPresDetail;
							}
						}
					}
					else if (name == this.grdAssignDetail.Name)
					{
						long num = Utility.Int64Dbnull(Utility.GetValueFromGridColumn(this.grdAssignDetail, KcbChidinhclsChitiet.Columns.IdChitietchidinh), -1);
						int num2 = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdAssignDetail, KcbChidinhclsChitiet.Columns.TrangThai, "0"), 0);
						int num3 = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdAssignDetail, KcbChidinhclsChitiet.Columns.TrangthaiThanhtoan, "0"), 0);
						if (num3 > 0)
						{
							Utility.ShowMsg("Chỉ định bạn đang chọn đã thanh toán nên không cho phép sử dụng lại. Đề nghị bạn kiểm tra lại");
						}
						else
						{
							new Update(KcbChidinhclsChitiet.Schema).Set(KcbChidinhclsChitiet.Columns.TrangthaiHuy).EqualTo(0).Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(num).Execute();
							this.grdAssignDetail.CurrentRow.BeginEdit();
							this.grdAssignDetail.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.TrangthaiHuy].Value = 0;
							this.grdAssignDetail.CurrentRow.EndEdit();
							gridEX = this.grdAssignDetail;
						}
					}
					else if (name == this.grdPresDetail.Name)
					{
						long num = Utility.Int64Dbnull(Utility.GetValueFromGridColumn(this.grdPresDetail, KcbDonthuocChitiet.Columns.IdChitietdonthuoc), -1);
						int num4 = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdPresDetail, KcbDonthuocChitiet.Columns.TrangThai, "0"), 0);
						int num3 = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdPresDetail, KcbDonthuocChitiet.Columns.TrangthaiThanhtoan, "0"), 0);
						if (num3 > 0)
						{
							Utility.ShowMsg("Thuốc bạn đang chọn đã thanh toán nên không cho phép sử dụng lại. Đề nghị bạn kiểm tra lại");
						}
						else
						{
							new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.TrangthaiHuy).EqualTo(0).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(num).Execute();
							this.grdPresDetail.CurrentRow.BeginEdit();
							this.grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.TrangthaiHuy].Value = 0;
							this.grdPresDetail.CurrentRow.EndEdit();
							gridEX = this.grdPresDetail;
						}
					}
					else
					{
						long num = Utility.Int64Dbnull(Utility.GetValueFromGridColumn(this.grdVTTH, KcbDonthuocChitiet.Columns.IdChitietdonthuoc), -1);
						int num4 = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdVTTH, KcbDonthuocChitiet.Columns.TrangThai, "0"), 0);
						int num3 = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdVTTH, KcbDonthuocChitiet.Columns.TrangthaiThanhtoan, "0"), 0);
						if (num3 > 0)
						{
							Utility.ShowMsg("Vật tư bạn đang chọn đã thanh toán nên không cho phép sử dụng lại. Đề nghị bạn kiểm tra lại");
						}
						else
						{
							new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.TrangthaiHuy).EqualTo(0).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(num).Execute();
							this.grdVTTH.CurrentRow.BeginEdit();
							this.grdVTTH.CurrentRow.Cells[KcbDonthuocChitiet.Columns.TrangthaiHuy].Value = 0;
							this.grdVTTH.CurrentRow.EndEdit();
							gridEX = this.grdVTTH;
						}
					}
				}
			}
			catch (Exception ex)
			{
			}
			finally
			{
				this.ChangeMenu(gridEX.CurrentRow);
			}
		}

		// Token: 0x060013C3 RID: 5059 RVA: 0x002784FC File Offset: 0x002766FC
		private void grdChiphithem_SelectionChanged(object sender, EventArgs e)
		{
			this.ChangeMenu(this.grdChiphithem.CurrentRow);
		}

		// Token: 0x060013C4 RID: 5060 RVA: 0x00278511 File Offset: 0x00276711
		private void grdVTTH_SelectionChanged(object sender, EventArgs e)
		{
			this.ChangeMenu(this.grdVTTH.CurrentRow);
		}

		// Token: 0x060013C5 RID: 5061 RVA: 0x00278528 File Offset: 0x00276728
		private void ChangeMenu(GridEXRow _row)
		{
			this.mnuTutuc.Text = ((Utility.GetValueFromGridColumn(_row, KcbThanhtoanChitiet.Columns.TuTuc) == "1") ? "Giá đối tượng" : "Tự túc");
			this.mnuTutuc.Tag = Utility.GetValueFromGridColumn(_row, KcbThanhtoanChitiet.Columns.TuTuc);
			this.mnuTronggoi.Text = ((Utility.GetValueFromGridColumn(_row, KcbThanhtoanChitiet.Columns.TrongGoi) == "1") ? "Ngoài gói" : "Trong gói");
			this.mnuTronggoi.Tag = Utility.GetValueFromGridColumn(_row, KcbThanhtoanChitiet.Columns.TrongGoi);
			this.mnuCancel.Text = ((Utility.GetValueFromGridColumn(_row, KcbThanhtoanChitiet.Columns.TrangthaiHuy) == "1") ? "Sử dụng dịch vụ" : "Hủy dịch vụ");
			this.mnuCancel.Tag = Utility.GetValueFromGridColumn(_row, KcbThanhtoanChitiet.Columns.TrangthaiHuy);
		}

		// Token: 0x060013C6 RID: 5062 RVA: 0x0027860C File Offset: 0x0027680C
		private void mnuTutuc_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.objLuotkham.TrangthaiNoitru == 5)
				{
					Utility.ShowMsg("Bệnh nhân đã được duyệt thanh toán nội trú nên bạn không thể thay đổi trạng thái tự túc");
				}
				else if (Utility.Byte2Bool(this.objLuotkham.TthaiThanhtoannoitru) || this.objLuotkham.TrangthaiNoitru == 6)
				{
					Utility.ShowMsg("Bệnh nhân đã được thanh toán nội trú nên bạn không thể thay đổi trạng thái tự túc");
				}
				else
				{
					string name = ((ContextMenuStrip)((ToolStripMenuItem)sender).Owner).SourceControl.Name;
					if (this.mnuTutuc.Tag.ToString() == "0")
					{
						if (name == this.grdAssignDetail.Name)
						{
							long num = Utility.Int64Dbnull(Utility.GetValueFromGridColumn(this.grdAssignDetail, KcbChidinhclsChitiet.Columns.IdChitietchidinh), -1);
							int num2 = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdAssignDetail, KcbChidinhclsChitiet.Columns.TrangthaiThanhtoan, "0"), 0);
							if (num2 > 0)
							{
								Utility.ShowMsg("Chỉ định bạn đang chọn đã thanh toán nên không cho phép thay đổi trạng thái tự túc. Đề nghị bạn kiểm tra lại");
							}
							else
							{
								new Update(KcbChidinhclsChitiet.Schema).Set(KcbChidinhclsChitiet.Columns.TuTuc).EqualTo(1).Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(num).Execute();
								this.grdAssignDetail.CurrentRow.BeginEdit();
								this.grdAssignDetail.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.TuTuc].Value = 1;
								this.grdAssignDetail.CurrentRow.EndEdit();
								this.ChangeMenu(this.grdAssignDetail.CurrentRow);
							}
						}
						else if (name == this.grdPresDetail.Name)
						{
							long num = Utility.Int64Dbnull(Utility.GetValueFromGridColumn(this.grdPresDetail, KcbDonthuocChitiet.Columns.IdChitietdonthuoc), -1);
							int num2 = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdPresDetail, KcbDonthuocChitiet.Columns.TrangthaiThanhtoan, "0"), 0);
							if (num2 > 0)
							{
								Utility.ShowMsg("Thuốc bạn đang chọn đã thanh toán nên không cho phép thay đổi trạng thái tự túc. Đề nghị bạn kiểm tra lại");
							}
							else
							{
								new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.TuTuc).EqualTo(1).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(num).Execute();
								this.grdPresDetail.CurrentRow.BeginEdit();
								this.grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.TuTuc].Value = 1;
								this.grdPresDetail.CurrentRow.EndEdit();
								this.ChangeMenu(this.grdPresDetail.CurrentRow);
							}
						}
						else
						{
							long num = Utility.Int64Dbnull(Utility.GetValueFromGridColumn(this.grdVTTH, KcbDonthuocChitiet.Columns.IdChitietdonthuoc), -1);
							int num2 = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdVTTH, KcbDonthuocChitiet.Columns.TrangthaiThanhtoan, "0"), 0);
							if (num2 > 0)
							{
								Utility.ShowMsg("Vật tư bạn đang chọn đã thanh toán nên không cho phép thay đổi trạng thái tự túc. Đề nghị bạn kiểm tra lại");
							}
							else
							{
								new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.TuTuc).EqualTo(1).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(num).Execute();
								this.grdVTTH.CurrentRow.BeginEdit();
								this.grdVTTH.CurrentRow.Cells[KcbDonthuocChitiet.Columns.TuTuc].Value = 1;
								this.grdVTTH.CurrentRow.EndEdit();
								this.ChangeMenu(this.grdVTTH.CurrentRow);
							}
						}
					}
					else if (name == this.grdAssignDetail.Name)
					{
						long num = Utility.Int64Dbnull(Utility.GetValueFromGridColumn(this.grdAssignDetail, KcbChidinhclsChitiet.Columns.IdChitietchidinh), -1);
						int num2 = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdAssignDetail, KcbChidinhclsChitiet.Columns.TrangthaiThanhtoan, "0"), 0);
						if (num2 > 0)
						{
							Utility.ShowMsg("Chỉ định bạn đang chọn đã thanh toán nên không cho phép thay đổi trạng thái tự túc. Đề nghị bạn kiểm tra lại");
						}
						else
						{
							new Update(KcbChidinhclsChitiet.Schema).Set(KcbChidinhclsChitiet.Columns.TuTuc).EqualTo(0).Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(num).Execute();
							this.grdAssignDetail.CurrentRow.BeginEdit();
							this.grdAssignDetail.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.TuTuc].Value = 0;
							this.grdAssignDetail.CurrentRow.EndEdit();
							this.ChangeMenu(this.grdAssignDetail.CurrentRow);
						}
					}
					else if (name == this.grdPresDetail.Name)
					{
						long num = Utility.Int64Dbnull(Utility.GetValueFromGridColumn(this.grdPresDetail, KcbDonthuocChitiet.Columns.IdChitietdonthuoc), -1);
						int num2 = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdPresDetail, KcbDonthuocChitiet.Columns.TrangthaiThanhtoan, "0"), 0);
						if (num2 > 0)
						{
							Utility.ShowMsg("Thuốc bạn đang chọn đã thanh toán nên không cho phép thay đổi trạng thái tự túc. Đề nghị bạn kiểm tra lại");
						}
						else
						{
							new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.TuTuc).EqualTo(0).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(num).Execute();
							this.grdPresDetail.CurrentRow.BeginEdit();
							this.grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.TuTuc].Value = 0;
							this.grdPresDetail.CurrentRow.EndEdit();
							this.ChangeMenu(this.grdPresDetail.CurrentRow);
						}
					}
					else
					{
						long num = Utility.Int64Dbnull(Utility.GetValueFromGridColumn(this.grdVTTH, KcbDonthuocChitiet.Columns.IdChitietdonthuoc), -1);
						int num2 = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdVTTH, KcbDonthuocChitiet.Columns.TrangthaiThanhtoan, "0"), 0);
						if (num2 > 0)
						{
							Utility.ShowMsg("Vật tư bạn đang chọn đã thanh toán nên không cho phép thay đổi trạng thái tự túc. Đề nghị bạn kiểm tra lại");
						}
						else
						{
							new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.TuTuc).EqualTo(0).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(num).Execute();
							this.grdVTTH.CurrentRow.BeginEdit();
							this.grdVTTH.CurrentRow.Cells[KcbDonthuocChitiet.Columns.TuTuc].Value = 0;
							this.grdVTTH.CurrentRow.EndEdit();
							this.ChangeMenu(this.grdVTTH.CurrentRow);
						}
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060013C7 RID: 5063 RVA: 0x00278D20 File Offset: 0x00276F20
		private void mnuTronggoi_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.objLuotkham.TrangthaiNoitru == 5)
				{
					Utility.ShowMsg("Bệnh nhân đã được duyệt thanh toán nội trú nên bạn không thể thay đổi trạng thái trong gói/ngoài gói");
				}
				else if (Utility.Byte2Bool(this.objLuotkham.TthaiThanhtoannoitru) || this.objLuotkham.TrangthaiNoitru == 6)
				{
					Utility.ShowMsg("Bệnh nhân đã được thanh toán nội trú nên bạn không thể thay đổi trạng thái trong gói/ngoài gói");
				}
				else
				{
					string name = ((ContextMenuStrip)((ToolStripMenuItem)sender).Owner).SourceControl.Name;
					if (this.mnuTronggoi.Tag.ToString() == "0")
					{
						if (name == this.grdAssignDetail.Name)
						{
							long num = Utility.Int64Dbnull(Utility.GetValueFromGridColumn(this.grdAssignDetail, KcbChidinhclsChitiet.Columns.IdChitietchidinh), -1);
							int num2 = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdAssignDetail, KcbChidinhclsChitiet.Columns.TrangthaiThanhtoan, "0"), 0);
							if (num2 > 0)
							{
								Utility.ShowMsg("Chỉ định bạn đang chọn đã thanh toán nên không cho phép thay đổi trạng thái trong gói/ngoài gói. Đề nghị bạn kiểm tra lại");
							}
							else
							{
								new Update(KcbChidinhclsChitiet.Schema).Set(KcbChidinhclsChitiet.Columns.TrongGoi).EqualTo(1).Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(num).Execute();
								this.grdAssignDetail.CurrentRow.BeginEdit();
								this.grdAssignDetail.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.TrongGoi].Value = 1;
								this.grdAssignDetail.CurrentRow.EndEdit();
								this.grdAssignDetail.Refresh();
								this.ChangeMenu(this.grdAssignDetail.CurrentRow);
							}
						}
						else if (name == this.grdPresDetail.Name)
						{
							long num = Utility.Int64Dbnull(Utility.GetValueFromGridColumn(this.grdPresDetail, KcbDonthuocChitiet.Columns.IdChitietdonthuoc), -1);
							int num3 = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdPresDetail, KcbDonthuocChitiet.Columns.TrangthaiThanhtoan, "0"), 0);
							if (num3 > 0)
							{
								Utility.ShowMsg("Thuốc bạn đang chọn đã thanh toán nên không cho phép thay đổi trạng thái trong gói/ngoài gói. Đề nghị bạn kiểm tra lại");
							}
							else
							{
								new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.TrongGoi).EqualTo(1).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(num).Execute();
								this.grdPresDetail.CurrentRow.BeginEdit();
								this.grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.TrongGoi].Value = 1;
								this.grdPresDetail.CurrentRow.EndEdit();
								this.grdPresDetail.Refresh();
								this.ChangeMenu(this.grdPresDetail.CurrentRow);
							}
						}
						else
						{
							long num = Utility.Int64Dbnull(Utility.GetValueFromGridColumn(this.grdVTTH, KcbDonthuocChitiet.Columns.IdChitietdonthuoc), -1);
							int num3 = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdVTTH, KcbDonthuocChitiet.Columns.TrangthaiThanhtoan, "0"), 0);
							if (num3 > 0)
							{
								Utility.ShowMsg("Vật tư bạn đang chọn đã thanh toán nên không cho phép thay đổi trạng thái trong gói/ngoài gói. Đề nghị bạn kiểm tra lại");
							}
							else
							{
								new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.TrongGoi).EqualTo(1).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(num).Execute();
								this.grdVTTH.CurrentRow.BeginEdit();
								this.grdVTTH.CurrentRow.Cells[KcbDonthuocChitiet.Columns.TrongGoi].Value = 1;
								this.grdVTTH.CurrentRow.EndEdit();
								this.grdVTTH.Refresh();
								this.ChangeMenu(this.grdVTTH.CurrentRow);
							}
						}
					}
					else if (name == this.grdAssignDetail.Name)
					{
						long num = Utility.Int64Dbnull(Utility.GetValueFromGridColumn(this.grdAssignDetail, KcbChidinhclsChitiet.Columns.IdChitietchidinh), -1);
						int num3 = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdAssignDetail, KcbChidinhclsChitiet.Columns.TrangthaiThanhtoan, "0"), 0);
						if (num3 > 0)
						{
							Utility.ShowMsg("Chỉ định bạn đang chọn đã thanh toán nên không cho phép thay đổi trạng thái trong gói/ngoài gói. Đề nghị bạn kiểm tra lại");
						}
						else
						{
							new Update(KcbChidinhclsChitiet.Schema).Set(KcbChidinhclsChitiet.Columns.TrongGoi).EqualTo(0).Set(KcbChidinhclsChitiet.Columns.IdGoi).EqualTo(-1).Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(num).Execute();
							this.grdAssignDetail.CurrentRow.BeginEdit();
							this.grdAssignDetail.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.TrongGoi].Value = 0;
							this.grdAssignDetail.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.IdGoi].Value = -1;
							this.grdAssignDetail.CurrentRow.EndEdit();
							this.grdAssignDetail.Refresh();
							this.ChangeMenu(this.grdAssignDetail.CurrentRow);
						}
					}
					else if (name == this.grdPresDetail.Name)
					{
						long num = Utility.Int64Dbnull(Utility.GetValueFromGridColumn(this.grdPresDetail, KcbDonthuocChitiet.Columns.IdChitietdonthuoc), -1);
						int num3 = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdPresDetail, KcbDonthuocChitiet.Columns.TrangthaiThanhtoan, "0"), 0);
						if (num3 > 0)
						{
							Utility.ShowMsg("Thuốc bạn đang chọn đã thanh toán nên không cho phép thay đổi trạng thái trong gói/ngoài gói. Đề nghị bạn kiểm tra lại");
						}
						else
						{
							new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.TrongGoi).EqualTo(0).Set(KcbDonthuocChitiet.Columns.IdGoi).EqualTo(-1).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(num).Execute();
							this.grdPresDetail.CurrentRow.BeginEdit();
							this.grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.TrongGoi].Value = 0;
							this.grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.IdGoi].Value = -1;
							this.grdPresDetail.CurrentRow.EndEdit();
							this.grdPresDetail.Refresh();
							this.ChangeMenu(this.grdPresDetail.CurrentRow);
						}
					}
					else
					{
						long num = Utility.Int64Dbnull(Utility.GetValueFromGridColumn(this.grdVTTH, KcbDonthuocChitiet.Columns.IdChitietdonthuoc), -1);
						int num3 = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdVTTH, KcbDonthuocChitiet.Columns.TrangthaiThanhtoan, "0"), 0);
						if (num3 > 0)
						{
							Utility.ShowMsg("Vật tư bạn đang chọn đã thanh toán nên không cho phép thay đổi trạng thái trong gói/ngoài gói. Đề nghị bạn kiểm tra lại");
						}
						else
						{
							new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.TrongGoi).EqualTo(0).Set(KcbDonthuocChitiet.Columns.IdGoi).EqualTo(-1).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(num).Execute();
							this.grdVTTH.CurrentRow.BeginEdit();
							this.grdVTTH.CurrentRow.Cells[KcbDonthuocChitiet.Columns.TrongGoi].Value = 0;
							this.grdVTTH.CurrentRow.Cells[KcbDonthuocChitiet.Columns.IdGoi].Value = -1;
							this.grdVTTH.CurrentRow.EndEdit();
							this.grdVTTH.Refresh();
							this.ChangeMenu(this.grdVTTH.CurrentRow);
						}
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060013C8 RID: 5064 RVA: 0x00279530 File Offset: 0x00277730
		private void lnkViewAll_Click(object sender, EventArgs e)
		{
			this.viewAll = true;
			this.LaythongtinPhieudieutri();
		}

		// Token: 0x060013C9 RID: 5065 RVA: 0x00279544 File Offset: 0x00277744
		private void cmdXoachiphithem_Click(object sender, EventArgs e)
		{
			if (this.IsValidChiphithem())
			{
				this.XoaChiphithem();
				this.ModifyCommmands();
			}
		}

		// Token: 0x060013CA RID: 5066 RVA: 0x0027956C File Offset: 0x0027776C
		private void cmdSuachiphithem_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.CheckPatientSelected())
				{
					frm_KCB_CHIDINH_CLS frm_KCB_CHIDINH_CLS = new frm_KCB_CHIDINH_CLS("CHIPHITHEM", 2);
					frm_KCB_CHIDINH_CLS.HosStatus = 1;
					frm_KCB_CHIDINH_CLS.objPhieudieutriNoitru = null;
					frm_KCB_CHIDINH_CLS.Exam_ID = -1;
					frm_KCB_CHIDINH_CLS.objLuotkham = this.objLuotkham;
					frm_KCB_CHIDINH_CLS.objBenhnhan = this.objBenhnhan;
					frm_KCB_CHIDINH_CLS.m_eAction = action.Update;
					frm_KCB_CHIDINH_CLS.txtAssign_ID.Text = Utility.sDbnull(this.grdChiphithem.GetValue(KcbChidinhclsChitiet.Columns.IdChidinh), "-1");
					frm_KCB_CHIDINH_CLS.ShowDialog();
					if (!frm_KCB_CHIDINH_CLS.m_blnCancel)
					{
						this.LaythongtinPhieudieutri();
						this.TinhtoanTongchiphi();
						this.ModifyCommmands();
					}
				}
			}
			catch (Exception ex)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg("Lỗi trong quá trình sửa phiếu :" + e);
				}
			}
		}

		// Token: 0x060013CB RID: 5067 RVA: 0x00279654 File Offset: 0x00277854
		private void cmdThemchiphithem_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.CheckPatientSelected())
				{
					if (this.grdChiphithem.GetDataRows().Length > 0)
					{
						this.cmdSuachiphithem_Click(this.cmdSuachiphithem, e);
					}
					else
					{
						frm_KCB_CHIDINH_CLS frm_KCB_CHIDINH_CLS = new frm_KCB_CHIDINH_CLS("CHIPHITHEM", 2);
						frm_KCB_CHIDINH_CLS.txtAssign_ID.Text = "-100";
						frm_KCB_CHIDINH_CLS.Exam_ID = -1;
						frm_KCB_CHIDINH_CLS.objLuotkham = this.objLuotkham;
						frm_KCB_CHIDINH_CLS.objBenhnhan = this.objBenhnhan;
						frm_KCB_CHIDINH_CLS.objPhieudieutriNoitru = null;
						frm_KCB_CHIDINH_CLS.m_eAction = action.Insert;
						frm_KCB_CHIDINH_CLS.txtAssign_ID.Text = "-1";
						frm_KCB_CHIDINH_CLS.HosStatus = 1;
						frm_KCB_CHIDINH_CLS.ShowDialog();
						if (!frm_KCB_CHIDINH_CLS.m_blnCancel)
						{
							this.LaythongtinPhieudieutri();
							this.TinhtoanTongchiphi();
							if (PropertyLib._ThamKhamProperties.TudongthugonCLS)
							{
								this.grdChiphithem.GroupMode = GroupMode.Collapsed;
							}
							Utility.GotoNewRowJanus(this.grdChiphithem, KcbChidinhclsChitiet.Columns.IdChidinh, frm_KCB_CHIDINH_CLS.txtAssign_ID.Text);
							this.ModifyCommmands();
						}
					}
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				this.txtPatient_Code.Focus();
				this.txtPatient_Code.SelectAll();
			}
		}

		// Token: 0x060013CC RID: 5068 RVA: 0x002797C0 File Offset: 0x002779C0
		private void cmdRavien_Click(object sender, EventArgs e)
		{
			if (this.objLuotkham == null)
			{
				Utility.ShowMsg("Bạn cần chọn bệnh nhân trước khi thực hiện hủy chuyển viện");
			}
			else if (this.objLuotkham.TrangthaiNoitru == 4)
			{
				Utility.ShowMsg("Bệnh nhân đã được xác nhận dữ liệu nội trú để ra viện nên bạn không thể điều chỉnh phiếu ra viện");
			}
			else if (this.objLuotkham.TrangthaiNoitru == 5)
			{
				Utility.ShowMsg("Bệnh nhân đã được duyệt thanh toán nội trú để ra viện nên bạn không thể điều chỉnh phiếu ra viện");
			}
			else if (this.objLuotkham.TrangthaiNoitru == 6)
			{
				Utility.ShowMsg("Bệnh nhân đã kết thúc điều trị nội trú(Đã thanh toán xong) nên bạn không thể điều chỉnh phiếu ra viện");
			}
			else
			{
				frm_Phieuravien frm_Phieuravien = new frm_Phieuravien();
				frm_Phieuravien.objLuotkham = this.objLuotkham;
				frm_Phieuravien.AutoLoad = true;
				frm_Phieuravien.ShowDialog();
				if (!frm_Phieuravien.mv_blnCancel && frm_Phieuravien.objLuotkham != null)
				{
					this.objLuotkham = Utility.getKcbLuotkham(this.objLuotkham);
					this.cmdXacnhan.Enabled = (this._khoanoitrutonghop || (frm_Phieuravien.objLuotkham.TrangthaiNoitru >= 3 && frm_Phieuravien.objLuotkham.TrangthaiNoitru <= 4));
				}
				this.LayLichsuBuongGiuong();
			}
		}

		// Token: 0x060013CD RID: 5069 RVA: 0x002798F0 File Offset: 0x00277AF0
		private void TudongtinhtoansongaynamvienCuoicung()
		{
			try
			{
				NoitruPhanbuonggiuong noitruPhanbuonggiuong = ReadOnlyRecord<NoitruPhanbuonggiuong>.FetchByID(this.objLuotkham.IdRavien);
				DataRow[] array = this.m_dtBuongGiuong.Select(NoitruPhanbuonggiuong.Columns.Id + "=" + this.objLuotkham.IdRavien);
				if (array.Length > 0 && noitruPhanbuonggiuong != null)
				{
					noitruPhanbuonggiuong.NgayKetthuc = this.objLuotkham.NgayRavien;
					noitruPhanbuonggiuong.TrangThai = 1;
					noitruPhanbuonggiuong.TrangthaiChuyen = new short?(0);
					noitruPhanbuonggiuong.SoLuong = new decimal?(THU_VIEN_CHUNG.Songay(noitruPhanbuonggiuong.NgayPhangiuong.Value, noitruPhanbuonggiuong.NgayKetthuc.Value));
					noitruPhanbuonggiuong.SoluongGio = new int?((int)Math.Ceiling((noitruPhanbuonggiuong.NgayKetthuc.Value - noitruPhanbuonggiuong.NgayPhangiuong.Value).TotalHours));
					noitruPhanbuonggiuong.MarkOld();
					noitruPhanbuonggiuong.IsNew = true;
					noitruPhanbuonggiuong.Save();
					array[0][NoitruPhanbuonggiuong.Columns.NgayKetthuc] = noitruPhanbuonggiuong.NgayKetthuc;
					array[0][NoitruPhanbuonggiuong.Columns.TrangThai] = noitruPhanbuonggiuong.TrangThai;
					array[0][NoitruPhanbuonggiuong.Columns.TrangthaiChuyen] = noitruPhanbuonggiuong.TrangthaiChuyen;
					array[0][NoitruPhanbuonggiuong.Columns.SoLuong] = noitruPhanbuonggiuong.SoLuong;
					array[0][NoitruPhanbuonggiuong.Columns.SoluongGio] = noitruPhanbuonggiuong.SoluongGio;
				}
				else
				{
					Utility.ShowMsg("Không xác định được buồng giường hiện tại bệnh nhân đang nằm. Đề nghị liên hệ IT để được trợ giúp");
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060013CE RID: 5070 RVA: 0x00279AB4 File Offset: 0x00277CB4
		private void cmdInphoiBHYT_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060013CF RID: 5071 RVA: 0x00279AB8 File Offset: 0x00277CB8
		private void cmdTonghop_Click(object sender, EventArgs e)
		{
			if (this.objLuotkham == null)
			{
				Utility.ShowMsg("Bạn cần phải chọn bệnh nhân trước khi xem tổng hợp chi phí nội trú");
			}
			else
			{
				short num = Utility.Int16Dbnull(this.cboKhoanoitru.SelectedValue, 0);
				if (!this._khoanoitrutonghop)
				{
					num = -1;
				}
				new frm_Xemtonghopchiphi(this._khoanoitrutonghop, num.ToString())
				{
					objLuotkham = this.objLuotkham
				}.ShowDialog();
			}
		}

		// Token: 0x060013D0 RID: 5072 RVA: 0x00279B30 File Offset: 0x00277D30
		private void cmdXacnhan_Click(object sender, EventArgs e)
		{
			if (this.IsValidData())
			{
				short idKhoanoitru = Utility.Int16Dbnull(this.cboKhoanoitru.SelectedValue, 0);
				if (!this._khoanoitrutonghop)
				{
					idKhoanoitru = -1;
					this.objLuotkham.TthaiThopNoitru = new byte?(Utility.Bool2byte(this.chkXacnhan.Checked));
					this.objLuotkham.TrangthaiNoitru = (this.chkXacnhan.Checked ? 4 : 3);
				}
				if (noitru_tonghopchiphi.TongHopChiPhi(this.objLuotkham, idKhoanoitru, this._khoanoitrutonghop) == ActionResult.Success)
				{
					this.cmdRavien.Enabled = (this.objLuotkham != null && this.objLuotkham.TrangthaiNoitru <= 3);
				}
			}
		}

		// Token: 0x060013D1 RID: 5073 RVA: 0x00279BFC File Offset: 0x00277DFC
		private bool IsValidData()
		{
			bool result;
			if (this.objLuotkham == null)
			{
				Utility.ShowMsg("Bạn cần chọn bệnh nhân trước khi thực hiện xác nhận dữ liệu nội trú");
				result = false;
			}
			else if (this.objLuotkham.TrangthaiNoitru == 0)
			{
				Utility.ShowMsg("Bệnh nhân chưa nhập viện nội trú nên bạn không thể xác nhận dữ liệu nội trú. Đề nghị bạn kiểm tra lại");
				result = false;
			}
			else if (this.chkXacnhan.Checked && !this._khoanoitrutonghop && this.objLuotkham.TrangthaiNoitru < 3)
			{
				Utility.ShowMsg("Bệnh nhân chưa lập phiếu ra viện nên bạn không thể xác nhận dữ liệu nội trú. Đề nghị bạn lập phiếu ra viện trước");
				this.cmdRavien.Focus();
				result = false;
			}
			else if (this.objLuotkham.TrangthaiNoitru == 5)
			{
				Utility.ShowMsg("Bệnh nhân đã được duyệt thanh toán nội trú nên bạn không thể sửa lại trạng thái xác nhận dữ liệu nội trú");
				result = false;
			}
			else if (Utility.Byte2Bool(this.objLuotkham.TthaiThanhtoannoitru) || this.objLuotkham.TrangthaiNoitru == 6)
			{
				Utility.ShowMsg("Bệnh nhân đã được thanh toán nội trú nên bạn không thể sửa lại trạng thái xác nhận dữ liệu nội trú");
				result = false;
			}
			else
			{
				if (THU_VIEN_CHUNG.Laygiatrithamsohethong("NOITRU_KT_TONGHOPTHUOC_KHIRAVIEN", "0", false) == "1")
				{
					int num = -1;
					StoredProcedure storedProcedure = SPs.NoitruKiemtratrangthaiDonthuocTruockhitonghop(this.objLuotkham.MaLuotkham, new long?(this.objLuotkham.IdBenhnhan), new int?(num));
					storedProcedure.Execute();
					num = Utility.Int32Dbnull(storedProcedure.OutputValues[0], -1);
					if (num == 1)
					{
						Utility.ShowMsg("Bệnh nhân này còn một số đơn thuốc nội trú chưa được tổng hợp và lĩnh thuốc. Đề nghị bạn kiểm tra lại");
						return false;
					}
				}
				string text = "Bạn có chắc chắc muốn xác nhận dữ liệu nội trú cho Bệnh nhân " + this.txtPatient_Name.Text;
				if (!this._khoanoitrutonghop)
				{
					text += "\nSau khi xác nhận xong, dữ liệu nội trú sẽ được phép thanh toán tại quầy thu ngân";
				}
				else
				{
					text += "\nSau khi xác nhận xong, bạn sẽ không được phép chỉnh sửa thông tin điều trị tại khoa nội trú này nữa";
				}
				result = Utility.AcceptQuestion(text, "Xác nhận dữ liệu", true);
			}
			return result;
		}

		// Token: 0x060013D2 RID: 5074 RVA: 0x00279DFC File Offset: 0x00277FFC
		private void lnkSize_Click(object sender, EventArgs e)
		{
			frm_Properties frm_Properties = new frm_Properties(PropertyLib._DynamicInputProperties);
			if (frm_Properties.ShowDialog() == DialogResult.OK)
			{
				this.ShowResult();
			}
		}

		// Token: 0x060013D3 RID: 5075 RVA: 0x00279E2E File Offset: 0x0027802E
		private void mnuShowResult_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060013D4 RID: 5076 RVA: 0x00279E34 File Offset: 0x00278034
		private void cmdChuyengoi_Click(object sender, EventArgs e)
		{
			frm_chuyenVTTHvaotronggoiDV frm_chuyenVTTHvaotronggoiDV = new frm_chuyenVTTHvaotronggoiDV();
			frm_chuyenVTTHvaotronggoiDV.objLuotkham = this.objLuotkham;
			frm_chuyenVTTHvaotronggoiDV.ShowDialog();
			if (!frm_chuyenVTTHvaotronggoiDV.m_blnCancel)
			{
				this.LaythongtinPhieudieutri();
			}
		}

		// Token: 0x060013D5 RID: 5077 RVA: 0x00279E6E File Offset: 0x0027806E
		private void grdGoidichvu_DoubleClick(object sender, EventArgs e)
		{
			this.grdGoidichvu_SelectionChanged(this.grdGoidichvu, e);
		}

		// Token: 0x060013D6 RID: 5078 RVA: 0x00279EAC File Offset: 0x002780AC
		private bool CanUpdateVTTH()
		{
			EnumerableRowCollection<DataRow> source = from p in this.m_dtVTTH_tronggoi.AsEnumerable()
			where Utility.Int32Dbnull(p[KcbDonthuocChitiet.Columns.TrangThai], 0) == 0
			select p;
			return source.Count<DataRow>() > 0;
		}

		// Token: 0x060013D7 RID: 5079 RVA: 0x00279EF7 File Offset: 0x002780F7
		private void grdGoidichvu_SelectionChanged(object sender, EventArgs e)
		{
			this.ChangeMenu(this.grdGoidichvu.CurrentRow);
		}

		// Token: 0x060013D8 RID: 5080 RVA: 0x00279F0C File Offset: 0x0027810C
		private void cmdNoitruConfig_Click(object sender, EventArgs e)
		{
			frm_Properties frm_Properties = new frm_Properties(PropertyLib._NoitruProperties);
			frm_Properties.ShowDialog();
		}

		// Token: 0x060013D9 RID: 5081 RVA: 0x00279F2C File Offset: 0x0027812C
		private void grdPresDetail_SelectionChanged(object sender, EventArgs e)
		{
			this.ChangeMenu(this.grdPresDetail.CurrentRow);
		}

		// Token: 0x060013DA RID: 5082 RVA: 0x00279F44 File Offset: 0x00278144
		private void cmdXoagoiDV_Click(object sender, EventArgs e)
		{
			if (this.IsValidGoidichvu())
			{
				this.XoaGoidichvu();
				this.ModifyCommmands();
			}
		}

		// Token: 0x060013DB RID: 5083 RVA: 0x00279F6C File Offset: 0x0027816C
		private void cmdSuagoiDV_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.CheckPatientSelected())
				{
					frm_KCB_CHIDINH_CLS frm_KCB_CHIDINH_CLS = new frm_KCB_CHIDINH_CLS("GOI", 1);
					frm_KCB_CHIDINH_CLS.HosStatus = 1;
					frm_KCB_CHIDINH_CLS.objPhieudieutriNoitru = ReadOnlyRecord<NoitruPhieudieutri>.FetchByID(Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdPhieudieutri, NoitruPhieudieutri.Columns.IdPhieudieutri)));
					frm_KCB_CHIDINH_CLS.Exam_ID = -1;
					frm_KCB_CHIDINH_CLS.objLuotkham = this.objLuotkham;
					frm_KCB_CHIDINH_CLS.objBenhnhan = this.objBenhnhan;
					frm_KCB_CHIDINH_CLS.m_eAction = action.Update;
					frm_KCB_CHIDINH_CLS.txtAssign_ID.Text = Utility.sDbnull(this.grdGoidichvu.GetValue(KcbChidinhclsChitiet.Columns.IdChidinh), "-1");
					frm_KCB_CHIDINH_CLS.ShowDialog();
					if (!frm_KCB_CHIDINH_CLS.m_blnCancel)
					{
						this.LaythongtinPhieudieutri();
						this.TinhtoanTongchiphi();
						this.ModifyCommmands();
					}
				}
			}
			catch (Exception ex)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg("Lỗi trong quá trình sửa phiếu :" + e);
				}
			}
		}

		// Token: 0x060013DC RID: 5084 RVA: 0x0027A06C File Offset: 0x0027826C
		private void cmdThemgoiDV_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.CheckPatientSelected())
				{
					frm_KCB_CHIDINH_CLS frm_KCB_CHIDINH_CLS = new frm_KCB_CHIDINH_CLS("GOI", 1);
					frm_KCB_CHIDINH_CLS.txtAssign_ID.Text = "-100";
					frm_KCB_CHIDINH_CLS.Exam_ID = -1;
					frm_KCB_CHIDINH_CLS.objLuotkham = this.objLuotkham;
					frm_KCB_CHIDINH_CLS.objBenhnhan = this.objBenhnhan;
					frm_KCB_CHIDINH_CLS.objPhieudieutriNoitru = ReadOnlyRecord<NoitruPhieudieutri>.FetchByID(Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdPhieudieutri, NoitruPhieudieutri.Columns.IdPhieudieutri)));
					frm_KCB_CHIDINH_CLS.m_eAction = action.Insert;
					frm_KCB_CHIDINH_CLS.txtAssign_ID.Text = "-1";
					frm_KCB_CHIDINH_CLS.HosStatus = 1;
					frm_KCB_CHIDINH_CLS.ShowDialog();
					if (!frm_KCB_CHIDINH_CLS.m_blnCancel)
					{
						this.LaythongtinPhieudieutri();
						this.TinhtoanTongchiphi();
						if (PropertyLib._ThamKhamProperties.TudongthugonCLS)
						{
							this.grdGoidichvu.GroupMode = GroupMode.Collapsed;
						}
						Utility.GotoNewRowJanus(this.grdGoidichvu, KcbChidinhclsChitiet.Columns.IdChidinh, frm_KCB_CHIDINH_CLS.txtAssign_ID.Text);
						this.ModifyCommmands();
					}
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				this.txtPatient_Code.Focus();
				this.txtPatient_Code.SelectAll();
			}
		}

		// Token: 0x060013DD RID: 5085 RVA: 0x0027A1B0 File Offset: 0x002783B0
		private void cmdCauHinh_Click(object sender, EventArgs e)
		{
			frm_Properties frm_Properties = new frm_Properties(PropertyLib._NoitruProperties);
			frm_Properties.ShowDialog();
			this.Cauhinh();
		}

		// Token: 0x060013DE RID: 5086 RVA: 0x0027A1D7 File Offset: 0x002783D7
		private void Cauhinh()
		{
		}

		// Token: 0x060013DF RID: 5087 RVA: 0x0027A1DC File Offset: 0x002783DC
		private void grdPhieudieutri_SelectionChanged(object sender, EventArgs e)
		{
			if (this.m_blnHasLoaded)
			{
				this.viewAll = false;
				if (PropertyLib._NoitruProperties.ViewOnClick && !this._buttonClick)
				{
					this.Selectionchanged();
				}
				this._buttonClick = false;
			}
		}

		// Token: 0x060013E0 RID: 5088 RVA: 0x0027A228 File Offset: 0x00278428
		private void Selectionchanged()
		{
			try
			{
				if (Utility.isValidGrid(this.grdPhieudieutri))
				{
					this._CurIdPhieudieutri = Utility.Int32Dbnull(Utility.sDbnull(this.grdPhieudieutri.GetValue(NoitruPhieudieutri.Columns.IdPhieudieutri), -1), -1);
					this.txtIdPhieudieutri.Text = this._CurIdPhieudieutri.ToString();
					this.objPhieudieutri = ReadOnlyRecord<NoitruPhieudieutri>.FetchByID(this._CurIdPhieudieutri);
					if (this.objPhieudieutri != null)
					{
						this.LaythongtinPhieudieutri();
					}
					else
					{
						this.txtIdPhieudieutri.Text = "-1";
						this.grdPresDetail.DataSource = null;
						this.grdAssignDetail.DataSource = null;
						this.grdVTTH.DataSource = null;
					}
				}
				else
				{
					this.txtIdPhieudieutri.Text = "-1";
					this.grdPresDetail.DataSource = null;
					this.grdAssignDetail.DataSource = null;
					this.grdVTTH.DataSource = null;
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
			finally
			{
				this.ModifyCommmands();
			}
		}

		// Token: 0x060013E1 RID: 5089 RVA: 0x0027A384 File Offset: 0x00278584
		private int date2Int(string date)
		{
			string[] array = date.Split(new char[]
			{
				'/'
			});
			return Utility.Int32Dbnull(array[2] + array[1] + array[0], 0);
		}

		// Token: 0x060013E2 RID: 5090 RVA: 0x0027A3C4 File Offset: 0x002785C4
		private void grdPhieudieutri_ColumnButtonClick(object sender, ColumnActionEventArgs e)
		{
			if (e.Column.Key == "colView")
			{
				this._buttonClick = true;
				this.Selectionchanged();
			}
		}

		// Token: 0x060013E3 RID: 5091 RVA: 0x0027A400 File Offset: 0x00278600
		private NoitruPhanbuonggiuong getNoitruBuonggiuong()
		{
			return ReadOnlyRecord<NoitruPhanbuonggiuong>.FetchByID(Utility.Int32Dbnull(this.objLuotkham.IdRavien, -1));
		}

		// Token: 0x060013E4 RID: 5092 RVA: 0x0027A434 File Offset: 0x00278634
		private void UpdateDatatable()
		{
		}

		// Token: 0x060013E5 RID: 5093 RVA: 0x0027A437 File Offset: 0x00278637
		private void frm_LAOKHOA_Add_TIEPDON_BN_FormClosing(object sender, FormClosingEventArgs e)
		{
		}

		// Token: 0x060013E6 RID: 5094 RVA: 0x0027A43A File Offset: 0x0027863A
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			this.txtPatient_Code_KeyDown(this.txtPatient_Code, new KeyEventArgs(Keys.Return));
		}

		// Token: 0x060013E7 RID: 5095 RVA: 0x0027A454 File Offset: 0x00278654
		private void ModifyCommmands()
		{
			string text = THU_VIEN_CHUNG.Laygiatrithamsohethong("NOITRU_HIENTHI_CHANDOANKCB_THEOPHIEUDIEUTRI", "1", false);
			string a = THU_VIEN_CHUNG.Laygiatrithamsohethong("NOITRU_HIENTHI_GOIDICHVU_THEOPHIEUDIEUTRI", "1", false);
			string text2 = THU_VIEN_CHUNG.Laygiatrithamsohethong("NOITRU_HIENTHI_PHIEUVTTH_THEOPHIEUDIEUTRI", "1", false);
			try
			{
				this.cmdXacnhan.Enabled = (this.objLuotkham != null && (this._khoanoitrutonghop || this.objLuotkham.TrangthaiNoitru == 3 || this.objLuotkham.TrangthaiNoitru == 4));
				this.cmdRavien.Enabled = (this.objLuotkham != null && this.objLuotkham.TrangthaiNoitru <= 3);
				this.cmdIngoiDV.Enabled = (this.objLuotkham != null && this.grdGoidichvu.RowCount > 0 && this.objPhieudieutri != null);
				this.chkintachgoidichvu.Enabled = (this.objLuotkham != null && this.cmdIngoiDV.Enabled);
				this.tabDiagInfo.Enabled = (this.objLuotkham != null && this.objPhieudieutri != null);
				this.cmdSuagoiDV.Enabled = (this.cmdXoagoiDV.Enabled = (this.objLuotkham != null && Utility.isValidGrid(this.grdGoidichvu) && (a == "0" || (a == "1" && this.objPhieudieutri != null))));
				this.cmdSuachiphithem.Enabled = (this.cmdXoachiphithem.Enabled = (this.objLuotkham != null && Utility.isValidGrid(this.grdGoidichvu)));
				if (this.objLuotkham.TrangthaiNoitru >= 4)
				{
					this.grdBuongGiuong.RootTable.Columns["so_luong"].EditType = EditType.NoEdit;
				}
				else
				{
					this.grdBuongGiuong.RootTable.Columns["so_luong"].EditType = EditType.TextBox;
				}
				if (this.objLuotkham.TrangthaiNoitru > 2)
				{
					this.cmdThemgoiDV.Enabled = (this.cmdSuagoiDV.Enabled = (this.cmdXoagoiDV.Enabled = false));
					this.cmdThemchiphithem.Enabled = (this.cmdSuachiphithem.Enabled = (this.cmdXoachiphithem.Enabled = false));
				}
				else
				{
					this.cmdThemchiphithem.Enabled = (this.objLuotkham != null);
					this.cmdThemgoiDV.Enabled = (this.objLuotkham != null && (a == "0" || (a == "1" && this.objPhieudieutri != null)));
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060013E8 RID: 5096 RVA: 0x0027A76C File Offset: 0x0027896C
		private void LaythongtinPhieudieutri()
		{
			bool flag = Utility.Coquyen("quyen_xemphieudieutricuabacsinoitrukhac") || THU_VIEN_CHUNG.Laygiatrithamsohethong("NOITRU_CHOPHEPXEM_PHIEUDIEUTRI_CUABACSIKHAC", "0", false) == "1" || !this._khoanoitrutonghop;
			this.ds = this._KCB_THAMKHAM.NoitruLaythongtinclsThuocTheophieudieutri(Utility.Int32Dbnull(this.txtPatient_ID.Text, -1), Utility.sDbnull(this.malankham, ""), this.viewAll ? -1 : Utility.Int32Dbnull(this.txtIdPhieudieutri.Text), Utility.Bool2byte(!this._khoanoitrutonghop), flag ? "-1" : Utility.sDbnull(this.cboKhoanoitru.SelectedValue, "0"));
			this.viewAll = false;
			this.m_dtAssignDetail = this.ds.Tables[0];
			this.m_dtDonthuoc = this.ds.Tables[1];
			this.m_dtVTTH = this.ds.Tables[2];
			this.m_dtGoidichvu = this.ds.Tables[3];
			this.m_dtChandoanKCB = this.ds.Tables[4];
			this.m_dtChedoDinhduong = this.ds.Tables[5];
			this.m_dtChiphithem = this.ds.Tables[6];
			Utility.SetDataSourceForDataGridEx_Basic(this.grdAssignDetail, this.m_dtAssignDetail, false, true, "", "stt_hthi_dichvu,stt_hthi_chitiet,ten_chitietdichvu");
			Utility.SetDataSourceForDataGridEx_Basic(this.grdGoidichvu, this.m_dtGoidichvu, false, true, "", "stt_hthi_dichvu,stt_hthi_chitiet,ten_chitietdichvu");
			Utility.SetDataSourceForDataGridEx_Basic(this.grdChiphithem, this.m_dtChiphithem, false, true, "", "stt_hthi_dichvu,stt_hthi_chitiet,ten_chitietdichvu");
			this.m_dtDonthuocChitiet_View = this.m_dtDonthuoc.Clone();
			foreach (object obj in this.m_dtDonthuoc.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataRow["CHON"] = 0;
				DataRow[] array = this.m_dtDonthuocChitiet_View.Select(string.Concat(new string[]
				{
					KcbDonthuocChitiet.Columns.IdThuoc,
					"=",
					Utility.sDbnull(dataRow[KcbDonthuocChitiet.Columns.IdThuoc], "-1"),
					"AND ",
					KcbDonthuocChitiet.Columns.DonGia,
					"=",
					Utility.sDbnull(dataRow[KcbDonthuocChitiet.Columns.DonGia], "-1"),
					"AND ",
					KcbDonthuocChitiet.Columns.BnhanChitra,
					"=",
					Utility.sDbnull(dataRow[KcbDonthuocChitiet.Columns.BnhanChitra], "-1"),
					"AND ",
					KcbDonthuocChitiet.Columns.BhytChitra,
					"=",
					Utility.sDbnull(dataRow[KcbDonthuocChitiet.Columns.BhytChitra], "-1"),
					"AND ",
					KcbDonthuocChitiet.Columns.PhuThu,
					"=",
					Utility.sDbnull(dataRow[KcbDonthuocChitiet.Columns.PhuThu], "-1"),
					"AND ",
					KcbDonthuocChitiet.Columns.TuTuc,
					"=",
					Utility.sDbnull(dataRow[KcbDonthuocChitiet.Columns.TuTuc], "-1"),
					"AND ",
					KcbDonthuocChitiet.Columns.IdDonthuoc,
					"=",
					Utility.sDbnull(dataRow[KcbDonthuocChitiet.Columns.IdDonthuoc], "-1")
				}));
				if (array.Length <= 0)
				{
					this.m_dtDonthuocChitiet_View.ImportRow(dataRow);
				}
				else
				{
					array[0][KcbDonthuocChitiet.Columns.SoLuong] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong], 0) + Utility.Int32Dbnull(dataRow[KcbDonthuocChitiet.Columns.SoLuong], 0);
					array[0]["TT_KHONG_PHUTHU"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.DonGia]);
					array[0]["TT"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.DonGia]) + Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu]));
					array[0]["TT_BHYT"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BhytChitra]);
					array[0]["TT_BN"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BnhanChitra], 0) + Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu], 0));
					array[0]["TT_PHUTHU"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu], 0);
					array[0]["TT_BN_KHONG_PHUTHU"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BnhanChitra], 0);
					array[0][KcbDonthuocChitiet.Columns.SttIn] = Math.Min(Utility.Int32Dbnull(dataRow[KcbDonthuocChitiet.Columns.SttIn], 0), Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SttIn], 0));
					this.m_dtDonthuocChitiet_View.AcceptChanges();
				}
			}
			Utility.SetDataSourceForDataGridEx_Basic(this.grdPresDetail, this.m_dtDonthuocChitiet_View, false, true, "", KcbDonthuocChitiet.Columns.SttIn);
			this.m_dtVTTHChitiet_View = this.m_dtVTTH.Clone();
			foreach (object obj2 in this.m_dtVTTH.Rows)
			{
				DataRow dataRow = (DataRow)obj2;
				dataRow["CHON"] = 0;
				DataRow[] array = this.m_dtVTTHChitiet_View.Select(string.Concat(new string[]
				{
					KcbDonthuocChitiet.Columns.IdThuoc,
					"=",
					Utility.sDbnull(dataRow[KcbDonthuocChitiet.Columns.IdThuoc], "-1"),
					"AND ",
					KcbDonthuocChitiet.Columns.DonGia,
					"=",
					Utility.sDbnull(dataRow[KcbDonthuocChitiet.Columns.DonGia], "-1")
				}));
				if (array.Length <= 0)
				{
					this.m_dtVTTHChitiet_View.ImportRow(dataRow);
				}
				else
				{
					array[0][KcbDonthuocChitiet.Columns.SoLuong] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong], 0) + Utility.Int32Dbnull(dataRow[KcbDonthuocChitiet.Columns.SoLuong], 0);
					array[0]["TT_KHONG_PHUTHU"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.DonGia]);
					array[0]["TT"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.DonGia]) + Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu]));
					array[0]["TT_BHYT"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BhytChitra]);
					array[0]["TT_BN"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BnhanChitra], 0) + Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu], 0));
					array[0]["TT_PHUTHU"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu], 0);
					array[0]["TT_BN_KHONG_PHUTHU"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BnhanChitra], 0);
					array[0][KcbDonthuocChitiet.Columns.SttIn] = Math.Min(Utility.Int32Dbnull(dataRow[KcbDonthuocChitiet.Columns.SttIn], 0), Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SttIn], 0));
					this.m_dtVTTHChitiet_View.AcceptChanges();
				}
			}
			Utility.SetDataSourceForDataGridEx_Basic(this.grdVTTH, this.m_dtVTTHChitiet_View, false, true, "", KcbDonthuocChitiet.Columns.SttIn);
			this.ModifyCommmands();
		}

		// Token: 0x060013E9 RID: 5097 RVA: 0x0027B1AC File Offset: 0x002793AC
		private void frm_TonghopRavien_Load(object sender, EventArgs e)
		{
			try
			{
				this._allowTextChanged = false;
				DataBinding.BindDataCombobox(this.cboKhoanoitru, THU_VIEN_CHUNG.LaydanhsachKhoanoitruTheoBacsi(globalVariables.UserName, Utility.Bool2byte(globalVariables.IsAdmin), 1), DmucKhoaphong.Columns.IdKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "---Khoa nội trú tổng hợp---", false);
				this.cboKhoanoitru.SelectedIndex = Utility.GetSelectedIndex(this.cboKhoanoitru, globalVariablesPrivate.objKhoaphong.IdKhoaphong.ToString());
				if (this.cboKhoanoitru.SelectedIndex != 0 && this.cboKhoanoitru.Items.Count == 1)
				{
					this.cboKhoanoitru.SelectedIndex = 0;
				}
				this.ClearControl();
				this.lstVisibleColumns = Utility.GetVisibleColumns(this.grdAssignDetail);
				this._allowTextChanged = true;
				this.m_blnHasLoaded = true;
				if (this.ma_luotkham != "")
				{
					this.txtPatient_Code.Text = this.ma_luotkham;
					this.TimKiemThongTin();
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
			finally
			{
				this.ModifyCommmands();
				this.m_blnHasLoaded = true;
				this.txtPatient_Code.Focus();
				this.txtPatient_Code.Select();
			}
		}

		// Token: 0x060013EA RID: 5098 RVA: 0x0027B31C File Offset: 0x0027951C
		private KcbLuotkham CreatePatientExam()
		{
			SqlQuery sqlQuery = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(this.malankham).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(Utility.Int32Dbnull(this.txtPatient_ID.Text));
			return sqlQuery.ExecuteSingle<KcbLuotkham>();
		}

		// Token: 0x060013EB RID: 5099 RVA: 0x0027B380 File Offset: 0x00279580
		private void ClearControls(Control parent)
		{
			foreach (object obj in parent.Controls)
			{
				Control control = (Control)obj;
				if (control is EditBox)
				{
					((EditBox)control).Clear();
				}
				else if (control is MaskedEditBox)
				{
					control.Text = "";
				}
				else if (control is AutoCompleteTextbox)
				{
					((AutoCompleteTextbox)control)._Text = "";
				}
				else if (control is TextBox)
				{
					((TextBox)control).Clear();
				}
			}
		}

		// Token: 0x060013EC RID: 5100 RVA: 0x0027B468 File Offset: 0x00279668
		private void ClearControl()
		{
			try
			{
				this.grdAssignDetail.DataSource = null;
				this.grdPresDetail.DataSource = null;
				this.grdVTTH.DataSource = null;
				this.grdPhieudieutri.DataSource = null;
				this.txtIdPhieudieutri.Text = "-1";
				this.txtGiuong.Clear();
				this.txtBuong.Clear();
				this.txtKhoanoitru.Clear();
				this.ClearControls(this.pnlThongtinBNKCB);
				this.ClearControls(this.pnlKetluan);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060013ED RID: 5101 RVA: 0x0027B514 File Offset: 0x00279714
		private void GetData()
		{
			try
			{
				this.objPhieudieutri = null;
				string maLuotkham = this.objLuotkham.MaLuotkham;
				this.malankham = maLuotkham;
				long idBenhnhan = this.objLuotkham.IdBenhnhan;
				this.objBenhnhan = ReadOnlyRecord<KcbDanhsachBenhnhan>.FetchByID(this.objLuotkham.IdBenhnhan);
				if (this.objLuotkham != null)
				{
					this.ClearControl();
					DmucNhanvien dmucNhanvien = new Select().From(DmucNhanvien.Schema).Where(DmucNhanvien.UserNameColumn).IsEqualTo(Utility.sDbnull(this.objLuotkham.NguoiKetthuc, "")).ExecuteSingle<DmucNhanvien>();
					string text = this.objLuotkham.NguoiKetthuc;
					if (dmucNhanvien != null)
					{
						text = dmucNhanvien.TenNhanvien;
					}
					this.pnlGoiDV.Enabled = true;
					this.pnlVTTH.Enabled = true;
					DataTable dataTable = this._KCB_THAMKHAM.NoitruLaythongtinBenhnhan(this.objLuotkham.MaLuotkham, Utility.Int32Dbnull(this.objLuotkham.IdBenhnhan, -1));
					if (dataTable.Rows.Count > 0)
					{
						DataRow dataRow = dataTable.Rows[0];
						if (dataRow != null)
						{
							this.dtInput_Date.Value = Convert.ToDateTime(dataRow[KcbLuotkham.Columns.NgayTiepdon]);
							this.dtpNgaynhapvien.Value = this.objLuotkham.NgayNhapvien.Value;
							this.txtGioitinh.Text = this.objBenhnhan.GioiTinh;
							this.txtPatient_Name.Text = Utility.sDbnull(dataRow[KcbDanhsachBenhnhan.Columns.TenBenhnhan], "");
							this.txtPatient_ID.Text = Utility.sDbnull(dataRow[KcbDanhsachBenhnhan.Columns.IdBenhnhan], "");
							this.txtPatient_Code.Text = Utility.sDbnull(dataRow[KcbLuotkham.Columns.MaLuotkham], "");
							this.txtDiaChi.Text = Utility.sDbnull(dataRow[KcbDanhsachBenhnhan.Columns.DiaChi], "");
							this.txtObjectType_Name.Text = Utility.sDbnull(dataRow[DmucDoituongkcb.Columns.TenDoituongKcb], "");
							this.txtSoBHYT.Text = string.Format("{0}-{1}{2}", Utility.sDbnull(dataRow[KcbLuotkham.Columns.MatheBhyt], ""), Utility.sDbnull(dataRow[KcbLuotkham.Columns.MaNoicapBhyt]), Utility.sDbnull(dataRow[KcbLuotkham.Columns.MaKcbbd], ""));
							this.txtBHTT.Text = Utility.sDbnull(dataRow[KcbLuotkham.Columns.PtramBhytGoc], "0");
							this.dtpNgayhethanBHYT.Text = Utility.sDbnull(dataRow[KcbLuotkham.Columns.NgayketthucBhyt], globalVariables.SysDate.ToString("dd/MM/yyyy"));
							this.txtTuoi.Text = Utility.sDbnull(Utility.Int32Dbnull(globalVariables.SysDate.Year) - this.objBenhnhan.NgaySinh.Value.Year);
							this.txtKhoanoitru.Text = Utility.sDbnull(dataRow["ten_khoanoitru"], "");
							this.txtBuong.Text = Utility.sDbnull(dataRow["ten_buong"], "");
							this.txtGiuong.Text = Utility.sDbnull(dataRow["ten_giuong"], "");
							this.LaydanhsachPhieudieutri();
							this.LayLichsuBuongGiuong();
							this.LayLichsuTamung();
							this.TinhtoanTongchiphi();
						}
					}
				}
				this.ModifyCommmands();
			}
			catch
			{
			}
			finally
			{
			}
		}

		// Token: 0x060013EE RID: 5102 RVA: 0x0027B90C File Offset: 0x00279B0C
		private void LayLichsuTamung()
		{
			try
			{
				this.m_dtTamung = new KCB_THAMKHAM().NoitruTimkiemlichsuNoptientamung(this.objLuotkham.MaLuotkham, (int)this.objLuotkham.IdBenhnhan, 0, -1, 1);
				Utility.SetDataSourceForDataGridEx_Basic(this.grdTamung, this.m_dtTamung, false, true, "1=1", NoitruTamung.Columns.NgayTamung + " desc");
				this.grdTamung.MoveFirst();
			}
			catch (Exception ex)
			{
			}
			finally
			{
			}
		}

		// Token: 0x060013EF RID: 5103 RVA: 0x0027B9A4 File Offset: 0x00279BA4
		private void LayLichsuBuongGiuong()
		{
			try
			{
				bool flag = Utility.Coquyen("quyen_xemphieudieutricuabacsinoitrukhac") || THU_VIEN_CHUNG.Laygiatrithamsohethong("NOITRU_CHOPHEPXEM_PHIEUDIEUTRI_CUABACSIKHAC", "0", false) == "1" || !this._khoanoitrutonghop;
				this.m_dtBuongGiuong = this._KCB_THAMKHAM.NoitruTimkiemlichsuBuonggiuong(this.objLuotkham.MaLuotkham, (int)this.objLuotkham.IdBenhnhan, flag ? "-1" : Utility.sDbnull(this.cboKhoanoitru.SelectedValue, "0"));
				foreach (object obj in this.m_dtBuongGiuong.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (Utility.Int32Dbnull(dataRow[NoitruPhanbuonggiuong.Columns.Id], 0) == Utility.Int32Dbnull(this.objLuotkham.IdRavien, 0))
					{
						NoitruPhanbuonggiuong noitruPhanbuonggiuong = ReadOnlyRecord<NoitruPhanbuonggiuong>.FetchByID(Utility.Int64Dbnull(dataRow[NoitruPhanbuonggiuong.Columns.Id], 0));
						if (noitruPhanbuonggiuong.NgayKetthuc == null)
						{
							if (THU_VIEN_CHUNG.Laygiatrithamsohethong("NOITRU_TUDONG_TINHNGAYGIUONG", "0", false) == "1")
							{
								dataRow[NoitruPhanbuonggiuong.Columns.NgayKetthuc] = globalVariables.SysDate;
								dataRow[NoitruPhanbuonggiuong.Columns.SoLuong] = THU_VIEN_CHUNG.SongayChuaRaVien(noitruPhanbuonggiuong.NgayVaokhoa, globalVariables.SysDate);
								dataRow["thanh_tien"] = Utility.DecimaltoDbnull(dataRow[NoitruPhanbuonggiuong.Columns.DonGia], 0) * Utility.DecimaltoDbnull(dataRow[NoitruPhanbuonggiuong.Columns.SoLuong], 0);
							}
						}
					}
				}
				this.m_dtBuongGiuong.AcceptChanges();
				Utility.SetDataSourceForDataGridEx_Basic(this.grdBuongGiuong, this.m_dtBuongGiuong, false, true, "1=1", NoitruPhanbuonggiuong.Columns.NgayVaokhoa + " desc");
				this.grdBuongGiuong.MoveFirst();
			}
			catch (Exception ex)
			{
				this.log.Trace("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x060013F0 RID: 5104 RVA: 0x0027BC3C File Offset: 0x00279E3C
		private void LaydanhsachPhieudieutri()
		{
			try
			{
				bool obj = Utility.Coquyen("quyen_xemphieudieutricuabacsinoitrukhac") || THU_VIEN_CHUNG.Laygiatrithamsohethong("NOITRU_CHOPHEPXEM_PHIEUDIEUTRI_CUABACSIKHAC", "0", false) == "1" || !this._khoanoitrutonghop;
				short num = Utility.Int16Dbnull(this.cboKhoanoitru.SelectedValue, 0);
				if (!this._khoanoitrutonghop)
				{
					num = -1;
				}
				this.m_dtPhieudieutri = this._KCB_THAMKHAM.NoitruTimkiemphieudieutriTheoluotkham(Utility.Bool2byte(obj), "01/01/1900", this.objLuotkham.MaLuotkham, (int)this.objLuotkham.IdBenhnhan, num.ToString(), -1);
				Utility.SetDataSourceForDataGridEx_Basic(this.grdPhieudieutri, this.m_dtPhieudieutri, false, true, "1=1", NoitruPhieudieutri.Columns.NgayDieutri + " desc");
				this.grdPhieudieutri.MoveFirst();
			}
			catch (Exception ex)
			{
				this.log.Trace("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x060013F1 RID: 5105 RVA: 0x0027BD50 File Offset: 0x00279F50
		private string GetTenBenh(string MaBenh)
		{
			string result = "";
			DataRow[] array = globalVariables.gv_dtDmucBenh.Select(string.Format(DmucBenh.Columns.MaBenh + "='{0}'", MaBenh));
			if (array.GetLength(0) > 0)
			{
				result = Utility.sDbnull(array[0][DmucBenh.Columns.TenBenh], "");
			}
			return result;
		}

		// Token: 0x060013F2 RID: 5106 RVA: 0x0027BDB2 File Offset: 0x00279FB2
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060013F3 RID: 5107 RVA: 0x0027BDBC File Offset: 0x00279FBC
		private void frm_TonghopRavien_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				SendKeys.Send("{TAB}");
			}
			if (e.Control && e.KeyCode == Keys.P)
			{
			}
			if (e.KeyCode == Keys.Escape)
			{
				base.Close();
			}
			if (e.Control && e.KeyCode == Keys.F5)
			{
			}
			if (e.KeyCode == Keys.F11 && PropertyLib._AppProperties.ShowActiveControl)
			{
				Utility.ShowMsg(base.ActiveControl.Name);
			}
			if (e.KeyCode == Keys.F6)
			{
				this.txtPatient_Code.SelectAll();
				this.txtPatient_Code.Focus();
			}
			else if (e.KeyCode == Keys.F1)
			{
				Utility.Showhelps(base.GetType().Assembly.ManifestModule.Name.Replace(".DLL", "").Replace(".dll", ""), base.Name);
			}
		}

		// Token: 0x060013F4 RID: 5108 RVA: 0x0027BEEA File Offset: 0x0027A0EA
		private void grdAssignDetail_SelectionChanged(object sender, EventArgs e)
		{
			this.ChangeMenu(this.grdAssignDetail.CurrentRow);
			this.ShowResult();
		}

		// Token: 0x060013F5 RID: 5109 RVA: 0x0027BF08 File Offset: 0x0027A108
		private void ShowResult()
		{
			try
			{
				short num = Utility.Int16Dbnull(Utility.GetValueFromGridColumn(this.grdAssignDetail, VKcbChidinhcl.Columns.TrangthaiChitiet), 0);
				short num2 = Utility.Int16Dbnull(Utility.GetValueFromGridColumn(this.grdAssignDetail, VKcbChidinhcl.Columns.CoChitiet), 0);
				int num3 = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdAssignDetail, VKcbChidinhcl.Columns.IdChitietdichvu), 0);
				int value = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdAssignDetail, VKcbChidinhcl.Columns.IdDichvu), 0);
				int idchidinhchitiet = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdAssignDetail, VKcbChidinhcl.Columns.IdChitietchidinh), 0);
				int value2 = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdAssignDetail, VKcbChidinhcl.Columns.IdChidinh), 0);
				string a = Utility.sDbnull(Utility.GetValueFromGridColumn(this.grdAssignDetail, VKcbChidinhcl.Columns.MaLoaidichvu), "XN");
				string machidinh = Utility.sDbnull(Utility.GetValueFromGridColumn(this.grdAssignDetail, VKcbChidinhcl.Columns.MaChidinh), "XN");
				string mabenhpham = Utility.sDbnull(Utility.GetValueFromGridColumn(this.grdAssignDetail, VKcbChidinhcl.Columns.MaBenhpham), "XN");
				if (num < 3)
				{
					this.uiTabKqCls.Width = 0;
					Application.DoEvents();
				}
				else
				{
					if (a == "XN")
					{
						this.pnlXN.BringToFront();
					}
					else
					{
						this.pnlXN.SendToBack();
					}
					if (PropertyLib._ThamKhamProperties.HienthiKetquaCLSTrongluoiChidinh)
					{
						if (num2 == 1 || a != "XN")
						{
							this.uiTabKqCls.Width = PropertyLib._ThamKhamProperties.DorongVungKetquaCLS;
						}
						else
						{
							this.uiTabKqCls.Width = 0;
						}
					}
					else
					{
						this.uiTabKqCls.Width = PropertyLib._ThamKhamProperties.DorongVungKetquaCLS;
					}
					if (num2 == 1)
					{
						Utility.ShowColumns(this.grdKetqua, this.lstKQCochitietColumns);
					}
					else
					{
						Utility.ShowColumns(this.grdKetqua, this.lstKQKhongchitietColumns);
					}
					if (a == "XN")
					{
						DataTable dataSource = SPs.ClsTimkiemketquaXNChitiet(this.objLuotkham.MaLuotkham, machidinh, mabenhpham, new int?(value2), new int?((int)num2), new int?(value), new int?(num3)).GetDataSet().Tables[0];
						Utility.SetDataSourceForDataGridEx_Basic(this.grdKetqua, dataSource, true, true, "1=1", "stt_hthi_dichvu,stt_hthi_chitiet,ten_chitietdichvu");
						Utility.focusCell(this.grdKetqua, KcbKetquaCl.Columns.KetQua);
					}
					else
					{
						this.FillDynamicValues(num3, idchidinhchitiet);
					}
					Application.DoEvents();
				}
			}
			catch (Exception ex)
			{
				this.log.Trace("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x060013F6 RID: 5110 RVA: 0x0027C1EC File Offset: 0x0027A3EC
		private void FillDynamicValues(int idDichvuChitiet, int idchidinhchitiet)
		{
			try
			{
				this.pnlDynamicValues.Controls.Clear();
				DataTable dynamicFieldsValues = clsHinhanh.GetDynamicFieldsValues(new int?(idDichvuChitiet), this.txtMauKQ.myCode, "", "", new long?(-1L), new long?((long)idchidinhchitiet));
				foreach (DataRow dataRow in dynamicFieldsValues.Select("1=1", "Stt_hthi"))
				{
					dataRow[DynamicValue.Columns.IdChidinhchitiet] = Utility.Int32Dbnull(idchidinhchitiet);
					ucDynamicParam ucDynamicParam = new ucDynamicParam(dataRow, true);
					ucDynamicParam._ReadOnly = true;
					ucDynamicParam.TabStop = true;
					ucDynamicParam.TabIndex = 10 + Utility.Int32Dbnull(dataRow[DynamicField.Columns.Stt], 0);
					ucDynamicParam.Init();
					ucDynamicParam.Size = PropertyLib._DynamicInputProperties.DynamicSize;
					ucDynamicParam.txtValue.Size = PropertyLib._DynamicInputProperties.TextSize;
					ucDynamicParam.lblName.Size = PropertyLib._DynamicInputProperties.LabelSize;
					this.pnlDynamicValues.Controls.Add(ucDynamicParam);
				}
			}
			catch (Exception ex)
			{
				this.log.Trace("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x060013F7 RID: 5111 RVA: 0x0027C360 File Offset: 0x0027A560
		private void TimKiemThongTin()
		{
			DataTable dataTable = new DataTable();
			string text = Utility.AutoFullPatientCode(this.txtPatient_Code.Text);
			this.ClearControl();
			dataTable = this._KCB_THAMKHAM.TimkiemBenhnhan(this.txtPatient_Code.Text, -1, 1, 0);
			DataRow[] array = dataTable.Select(KcbLuotkham.Columns.MaLuotkham + "='" + text + "'");
			if (array.GetLength(0) <= 0)
			{
				if (dataTable.Rows.Count > 1)
				{
					frm_DSACH_BN_TKIEM frm_DSACH_BN_TKIEM = new frm_DSACH_BN_TKIEM("ALL");
					frm_DSACH_BN_TKIEM.MaLuotkham = this.txtPatient_Code.Text;
					frm_DSACH_BN_TKIEM.dtPatient = dataTable;
					frm_DSACH_BN_TKIEM.ShowDialog();
					if (!frm_DSACH_BN_TKIEM.has_Cancel)
					{
						this.txtPatient_Code.Text = frm_DSACH_BN_TKIEM.MaLuotkham;
					}
				}
				else
				{
					this.txtPatient_Code.Text = text;
				}
			}
			else
			{
				this.txtPatient_Code.Text = text;
			}
			this.objLuotkham = Utility.getKcbLuotkham(this.txtPatient_Code.Text);
			if (this.objLuotkham != null)
			{
				this.cmdInphoiBHYT.Visible = THU_VIEN_CHUNG.IsBaoHiem(this.objLuotkham.IdLoaidoituongKcb);
				this._allowTextChanged = false;
				this.GetData();
				this.txtPatient_Code.SelectAll();
				if (this.objLuotkham.TrangthaiNoitru == 0)
				{
					Utility.ShowMsg("Bệnh nhân chưa nhập viện nội trú nên bạn không thể lập phiếu ra viện được. Đề nghị bạn kiểm tra lại");
				}
			}
			else
			{
				string text2 = this.txtPatient_Code.Text;
				this.ClearControl();
				this.ModifyCommmands();
				this.txtPatient_Code.Text = text2;
				Utility.ShowMsg("Không tìm được Bệnh nhân nào có mã lượt khám " + this.txtPatient_Code.Text);
				this.txtPatient_Code.SelectAll();
				this.cmdRavien.Enabled = (this.cmdTonghop.Enabled = false);
			}
		}

		// Token: 0x060013F8 RID: 5112 RVA: 0x0027C54C File Offset: 0x0027A74C
		private void txtPatient_Code_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				if (e.KeyCode == Keys.Return)
				{
					this.TimKiemThongTin();
				}
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình lấy thông tin bệnh nhân");
			}
			finally
			{
				this._allowTextChanged = true;
			}
		}

		// Token: 0x060013F9 RID: 5113 RVA: 0x0027C5B4 File Offset: 0x0027A7B4
		public static ReportDocument GetReport(string fileName)
		{
			ReportDocument result;
			try
			{
				ReportDocument reportDocument = new ReportDocument();
				if (File.Exists(fileName))
				{
					reportDocument.Load(fileName);
					result = reportDocument;
				}
				else
				{
					result = null;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi nạp báo cáo " + fileName + "-->\n" + ex.Message);
				result = null;
			}
			return result;
		}

		// Token: 0x060013FA RID: 5114 RVA: 0x0027C620 File Offset: 0x0027A820
		private void grdAssignDetail_CellUpdated(object sender, ColumnActionEventArgs e)
		{
		}

		// Token: 0x060013FB RID: 5115 RVA: 0x0027C624 File Offset: 0x0027A824
		private bool IsValidGoidichvu()
		{
			bool flag = false;
			bool result;
			if (this.grdGoidichvu.GetCheckedRows().Length <= 0)
			{
				Utility.ShowMsg("Bạn phải chọn một bản ghi thực hiện xóa gói dịch vụ", "Thông báo", MessageBoxIcon.Exclamation);
				this.grdGoidichvu.Focus();
				result = false;
			}
			else
			{
				foreach (GridEXRow gridEXRow in this.grdGoidichvu.GetCheckedRows())
				{
					int num = Utility.Int32Dbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietchidinh].Value, -1);
					SqlQuery sqlQuery = new Select().From(KcbChidinhclsChitiet.Schema).Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(num).And(KcbChidinhclsChitiet.Columns.TrangthaiThanhtoan).IsEqualTo(1);
					if (sqlQuery.GetRecordCount() > 0)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					Utility.ShowMsg("Gói dịch vụ bạn chọn đã thanh toán nên không thể xóa. Mời bạn chọn lại !", "Thông báo", MessageBoxIcon.Exclamation);
					result = false;
				}
				else
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x060013FC RID: 5116 RVA: 0x0027C744 File Offset: 0x0027A944
		private bool IsValidChiphithem()
		{
			bool flag = false;
			bool result;
			if (this.grdChiphithem.GetCheckedRows().Length <= 0)
			{
				Utility.ShowMsg("Bạn phải chọn một bản ghi thực hiện xóa chi phí thêm", "Thông báo", MessageBoxIcon.Exclamation);
				this.grdChiphithem.Focus();
				result = false;
			}
			else
			{
				foreach (GridEXRow gridEXRow in this.grdChiphithem.GetCheckedRows())
				{
					int num = Utility.Int32Dbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietchidinh].Value, -1);
					SqlQuery sqlQuery = new Select().From(KcbChidinhclsChitiet.Schema).Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(num).And(KcbChidinhclsChitiet.Columns.TrangthaiThanhtoan).IsEqualTo(1);
					if (sqlQuery.GetRecordCount() > 0)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					Utility.ShowMsg("Chi phí thêm bạn chọn đã thanh toán nên không thể xóa. Mời bạn chọn lại !", "Thông báo", MessageBoxIcon.Exclamation);
					result = false;
				}
				else
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x060013FD RID: 5117 RVA: 0x0027C864 File Offset: 0x0027AA64
		private void XoaGoidichvu()
		{
			foreach (GridEXRow gridEXRow in this.grdGoidichvu.GetCheckedRows())
			{
				int num = Utility.Int32Dbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietchidinh].Value, -1);
				int num2 = Utility.Int32Dbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.IdChidinh].Value, -1);
				this._KCB_CHIDINH_CANLAMSANG.GoidichvuXoachitiet((long)num);
				gridEXRow.Delete();
				this.m_dtGoidichvu.AcceptChanges();
			}
		}

		// Token: 0x060013FE RID: 5118 RVA: 0x0027C904 File Offset: 0x0027AB04
		private void XoaChiphithem()
		{
			foreach (GridEXRow gridEXRow in this.grdChiphithem.GetCheckedRows())
			{
				int num = Utility.Int32Dbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietchidinh].Value, -1);
				int num2 = Utility.Int32Dbnull(gridEXRow.Cells[KcbChidinhclsChitiet.Columns.IdChidinh].Value, -1);
				this._KCB_CHIDINH_CANLAMSANG.GoidichvuXoachitiet((long)num);
				gridEXRow.Delete();
				this.m_dtChiphithem.AcceptChanges();
			}
		}

		// Token: 0x060013FF RID: 5119 RVA: 0x0027C9A4 File Offset: 0x0027ABA4
		private bool CheckPatientSelected()
		{
			bool result;
			if (this.objLuotkham == null)
			{
				Utility.ShowMsg("Bạn phải chọn Bệnh nhân trước khi thực hiện các công việc chỉ định Thăm khám, CLS, Kê đơn");
				result = false;
			}
			else if (this.objPhieudieutri == null)
			{
				Utility.ShowMsg("Bạn phải chọn Phiếu chỉ định trước khi thực hiện các công việc chỉ định Thăm khám, CLS, Kê đơn");
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06001400 RID: 5120 RVA: 0x0027C9F8 File Offset: 0x0027ABF8
		private decimal GetTotalDatatable(DataTable dataTable, string FiledName, string Filer)
		{
			return Utility.DecimaltoDbnull(dataTable.Compute("SUM(" + FiledName + ")", Filer), 0);
		}

		// Token: 0x06001401 RID: 5121 RVA: 0x0027CA68 File Offset: 0x0027AC68
		private bool ExistsDonThuoc()
		{
			bool result;
			try
			{
				string a = THU_VIEN_CHUNG.Laygiatrithamsohethong("KE_NHIEU_DON", "N", true);
				KcbDonthuocCollection kcbDonthuocCollection = new Select().From(KcbDonthuoc.Schema).Where(KcbDonthuoc.MaLuotkhamColumn).IsEqualTo(Utility.sDbnull(this.objLuotkham.MaLuotkham)).ExecuteAsCollection<KcbDonthuocCollection>();
				IEnumerable<KcbDonthuoc> source = from p in kcbDonthuocCollection
				where p.IdPhieudieutri == this.objPhieudieutri.IdPhieudieutri
				select p;
				if (this.objLuotkham.MaDoituongKcb == "BHYT")
				{
					if (a == "Y" && source.Count<KcbDonthuoc>() <= 0)
					{
						result = false;
					}
					else if (a == "N" && kcbDonthuocCollection.Count > 0 && source.Count<KcbDonthuoc>() <= 0)
					{
						Utility.ShowMsg("Chú ý: Bệnh nhân này thuộc đối tượng BHYT và đã được kê đơn thuốc tại phòng khám khác. Bạn cần trao đổi với bộ phận khác để được cấu hình kê đơn thuốc tại nhiều phòng khác khác nhau với đối tượng BHYT này", "Thông báo");
						result = false;
					}
					else
					{
						result = (kcbDonthuocCollection.Count > 0);
					}
				}
				else if (source.Count<KcbDonthuoc>() > 0)
				{
					if (source.FirstOrDefault<KcbDonthuoc>().TrangthaiThanhtoan == 0)
					{
						result = true;
					}
					else
					{
						result = false;
					}
				}
				else
				{
					result = false;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi kiểm tra số lượng đơn thuốc của lần khám\n" + ex.Message);
				result = false;
			}
			return result;
		}

		// Token: 0x06001402 RID: 5122 RVA: 0x0027CC30 File Offset: 0x0027AE30
		private List<int> GetIdChitietVTTH(int IdDonthuoc, int id_thuoc, decimal don_gia, ref string s)
		{
			DataRow[] array = this.m_dtVTTH.Select(string.Concat(new object[]
			{
				KcbDonthuocChitiet.Columns.IdDonthuoc,
				"=",
				IdDonthuoc,
				" AND ",
				KcbDonthuocChitiet.Columns.IdThuoc,
				"=",
				id_thuoc,
				"AND ",
				KcbDonthuocChitiet.Columns.DonGia,
				"=",
				don_gia
			}));
			List<int> result;
			if (array.Length > 0)
			{
				IEnumerable<string> source = (from q in array.AsEnumerable<DataRow>()
				select Utility.sDbnull(q[KcbDonthuocChitiet.Columns.IdChitietdonthuoc])).Distinct<string>();
				s = string.Join(",", source.ToArray<string>());
				IEnumerable<int> source2 = (from q in array.AsEnumerable<DataRow>()
				select Utility.Int32Dbnull(q[KcbDonthuocChitiet.Columns.IdChitietdonthuoc])).Distinct<int>();
				result = source2.ToList<int>();
			}
			else
			{
				result = new List<int>();
			}
			return result;
		}

		// Token: 0x06001403 RID: 5123 RVA: 0x0027CDA0 File Offset: 0x0027AFA0
		private List<int> GetIdChitietVTTHtronggoi(int IdDonthuoc, int id_thuoc, decimal don_gia, ref string s)
		{
			DataRow[] array = this.m_dtVTTH_tronggoi.Select(string.Concat(new object[]
			{
				KcbDonthuocChitiet.Columns.IdDonthuoc,
				"=",
				IdDonthuoc,
				" AND ",
				KcbDonthuocChitiet.Columns.IdThuoc,
				"=",
				id_thuoc,
				"AND ",
				KcbDonthuocChitiet.Columns.DonGia,
				"=",
				don_gia
			}));
			List<int> result;
			if (array.Length > 0)
			{
				IEnumerable<string> source = (from q in array.AsEnumerable<DataRow>()
				select Utility.sDbnull(q[KcbDonthuocChitiet.Columns.IdChitietdonthuoc])).Distinct<string>();
				s = string.Join(",", source.ToArray<string>());
				IEnumerable<int> source2 = (from q in array.AsEnumerable<DataRow>()
				select Utility.Int32Dbnull(q[KcbDonthuocChitiet.Columns.IdChitietdonthuoc])).Distinct<int>();
				result = source2.ToList<int>();
			}
			else
			{
				result = new List<int>();
			}
			return result;
		}

		// Token: 0x06001404 RID: 5124 RVA: 0x0027CF10 File Offset: 0x0027B110
		private List<int> GetIdChitiet(int IdDonthuoc, int id_thuoc, decimal don_gia, ref string s)
		{
			DataRow[] array = this.m_dtDonthuoc.Select(string.Concat(new object[]
			{
				KcbDonthuocChitiet.Columns.IdDonthuoc,
				"=",
				IdDonthuoc,
				" AND ",
				KcbDonthuocChitiet.Columns.IdThuoc,
				"=",
				id_thuoc,
				"AND ",
				KcbDonthuocChitiet.Columns.DonGia,
				"=",
				don_gia
			}));
			List<int> result;
			if (array.Length > 0)
			{
				IEnumerable<string> source = (from q in array.AsEnumerable<DataRow>()
				select Utility.sDbnull(q[KcbDonthuocChitiet.Columns.IdChitietdonthuoc])).Distinct<string>();
				s = string.Join(",", source.ToArray<string>());
				IEnumerable<int> source2 = (from q in array.AsEnumerable<DataRow>()
				select Utility.Int32Dbnull(q[KcbDonthuocChitiet.Columns.IdChitietdonthuoc])).Distinct<int>();
				result = source2.ToList<int>();
			}
			else
			{
				result = new List<int>();
			}
			return result;
		}

		// Token: 0x06001405 RID: 5125 RVA: 0x0027D06C File Offset: 0x0027B26C
		private void XoaVTTHKhoiBangDulieu_trongoi(List<int> lstIdChitietDonthuoc)
		{
			try
			{
				DataRow[] array = (from q in this.m_dtVTTH.Select("1=1").AsEnumerable<DataRow>()
				where lstIdChitietDonthuoc.Contains(Utility.Int32Dbnull(q[KcbDonthuocChitiet.Columns.IdChitietdonthuoc]))
				select q).ToArray<DataRow>();
				for (int i = 0; i <= array.Length - 1; i++)
				{
					this.m_dtVTTH_tronggoi.Rows.Remove(array[i]);
				}
				this.m_dtVTTH_tronggoi.AcceptChanges();
			}
			catch
			{
			}
		}

		// Token: 0x06001406 RID: 5126 RVA: 0x0027D110 File Offset: 0x0027B310
		private void cmdSave_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06001407 RID: 5127 RVA: 0x0027D114 File Offset: 0x0027B314
		private void TinhtoanTongchiphi()
		{
			DataSet dataSet = SPs.NoitruTongchiphi(this.objLuotkham.MaLuotkham, new int?((int)this.objLuotkham.IdBenhnhan)).GetDataSet();
			decimal d = Utility.DecimaltoDbnull(dataSet.Tables[0].Compute("SUM(TT)", "1=1"));
			decimal num = Utility.DecimaltoDbnull(dataSet.Tables[0].Compute("SUM(TT_BN_TUTUC)", "1=1"));
			decimal d2 = Utility.DecimaltoDbnull(dataSet.Tables[1].Compute("SUM(TT)", "1=1"));
			decimal d3 = Utility.DecimaltoDbnull(dataSet.Tables[2].Compute("SUM(TT)", "1=1"));
			decimal d4 = Utility.DecimaltoDbnull(dataSet.Tables[3].Compute("SUM(TT)", "1=1"));
			decimal d5 = Utility.DecimaltoDbnull(dataSet.Tables[4].Compute("SUM(TT)", "1=1"));
			decimal num2 = Utility.DecimaltoDbnull(this.m_dtTamung.Compute("SUM(so_tien)", "1=1"));
			decimal num3 = Utility.DecimaltoDbnull(dataSet.Tables[5].Compute("SUM(TT)", "1=1"));
			num += num3;
			decimal d6 = Utility.DecimaltoDbnull(dataSet.Tables[0].Compute("SUM(TT_BN)", "1=1"));
			decimal d7 = Utility.DecimaltoDbnull(dataSet.Tables[1].Compute("SUM(TT_BN)", "1=1"));
			decimal d8 = Utility.DecimaltoDbnull(dataSet.Tables[2].Compute("SUM(TT_BN)", "1=1"));
			decimal d9 = Utility.DecimaltoDbnull(dataSet.Tables[3].Compute("SUM(TT_BN)", "1=1"));
			decimal d10 = Utility.DecimaltoDbnull(dataSet.Tables[4].Compute("SUM(TT_BN)", "1=1"));
			decimal d11 = d6 + d7 + d9 + d10 + d8;
			decimal num4 = num3 + d + d2 + d4 + d5 + d3;
			decimal num5 = d11 + num;
			decimal num6 = num4 - num5;
			decimal num7 = num5 - num2;
			this.lblChiphithem.Text = string.Format(Utility.FormatDecimal(), Convert.ToDecimal(num3.ToString()));
			this.lblCLS.Text = string.Format(Utility.FormatDecimal(), Convert.ToDecimal(d.ToString()));
			this.lblThuoc.Text = string.Format(Utility.FormatDecimal(), Convert.ToDecimal(d2.ToString()));
			this.lblVTTH.Text = string.Format(Utility.FormatDecimal(), Convert.ToDecimal(d3.ToString()));
			this.lblBuonggiuong.Text = string.Format(Utility.FormatDecimal(), Convert.ToDecimal(d4.ToString()));
			this.lblDichvu.Text = string.Format(Utility.FormatDecimal(), Convert.ToDecimal(d5.ToString()));
			this.lblBHYTChiTra.Text = string.Format(Utility.FormatDecimal(), Convert.ToDecimal(num6.ToString()));
			this.lblTongChiphi.Text = string.Format(Utility.FormatDecimal(), Convert.ToDecimal(num4.ToString()));
			this.lblTongtamung.Text = string.Format(Utility.FormatDecimal(), Convert.ToDecimal(num2.ToString()));
			this.lblTuTuc.Text = string.Format(Utility.FormatDecimal(), Convert.ToDecimal(num.ToString()));
			this.lblBNChiTra.Text = string.Format(Utility.FormatDecimal(), Convert.ToDecimal(num5.ToString()));
			this.lblBNNop.Text = string.Format(Utility.FormatDecimal(), Convert.ToDecimal(num7.ToString()));
			this.lblChiphithem.Text = ((Utility.DoTrim(this.lblChiphithem.Text) == "") ? "0" : this.lblChiphithem.Text);
			this.lblCLS.Text = ((Utility.DoTrim(this.lblCLS.Text) == "") ? "0" : this.lblCLS.Text);
			this.lblThuoc.Text = ((Utility.DoTrim(this.lblThuoc.Text) == "") ? "0" : this.lblThuoc.Text);
			this.lblVTTH.Text = ((Utility.DoTrim(this.lblVTTH.Text) == "") ? "0" : this.lblVTTH.Text);
			this.lblBuonggiuong.Text = ((Utility.DoTrim(this.lblBuonggiuong.Text) == "") ? "0" : this.lblBuonggiuong.Text);
			this.lblDichvu.Text = ((Utility.DoTrim(this.lblDichvu.Text) == "") ? "0" : this.lblDichvu.Text);
			this.lblTongChiphi.Text = ((Utility.DoTrim(this.lblTongChiphi.Text) == "") ? "0" : this.lblTongChiphi.Text);
			this.lblTongtamung.Text = ((Utility.DoTrim(this.lblTongtamung.Text) == "") ? "0" : this.lblTongtamung.Text);
			string text = THU_VIEN_CHUNG.Canhbaotamung(this.objLuotkham, dataSet, this.m_dtTamung);
			if (THU_VIEN_CHUNG.Laygiatrithamsohethong("NOITRU_CANHBAOTAMUNG_PHIEUDIEUTRI", "1", false) == "1")
			{
				if (text.Trim() != "")
				{
					this.ShowErrorStatus(text);
				}
				else if (this.ucError1 != null)
				{
					UIAction._Visible(this.ucError1, false);
					this.ucError1.Reset();
				}
			}
			Utility.SetMsg(this.lblChenhlech, string.Format(Utility.FormatDecimal(), Convert.ToDecimal((num2 - num4).ToString())), !(num2 - num4 > 0m));
			this.lblChenhlech.Text = ((Utility.DoTrim(this.lblChenhlech.Text) == "") ? "0" : this.lblChenhlech.Text);
		}

		// Token: 0x06001408 RID: 5128 RVA: 0x0027D828 File Offset: 0x0027BA28
		private void HideErrorStatus()
		{
			try
			{
				UIAction._Visible(this.ucError1, false);
				this.ucError1.Reset();
			}
			catch
			{
			}
		}

		// Token: 0x06001409 RID: 5129 RVA: 0x0027D86C File Offset: 0x0027BA6C
		private void ShowErrorStatus(string msg)
		{
			try
			{
				UIAction._Visible(this.ucError1, true);
				this.ucError1.Reset();
				this.ucError1.Start(msg);
			}
			catch
			{
			}
		}

		// Token: 0x0600140A RID: 5130 RVA: 0x0027D8BC File Offset: 0x0027BABC
		private void pnlPatientInfor_Paint(object sender, PaintEventArgs e)
		{
		}

		// Token: 0x0600140B RID: 5131 RVA: 0x0027D8BF File Offset: 0x0027BABF
		private void frm_TonghopRavien_FormClosed(object sender, FormClosedEventArgs e)
		{
			this.bCancel = false;
		}

		// Token: 0x0600140C RID: 5132 RVA: 0x0027D8CC File Offset: 0x0027BACC
		private bool isValidData_Phanbuonggiuong()
		{
			string text = Utility.sDbnull(this.txtPatient_Code.Text, "");
			int num = Utility.Int32Dbnull(this.txtPatient_ID.Text, -1);
			int num2 = Utility.Int32Dbnull(this.cboKhoanoitru.SelectedValue);
			KcbLuotkham kcbLuotkham = Utility.getKcbLuotkham((long)num, text);
			bool result;
			if (kcbLuotkham == null)
			{
				Utility.ShowMsg("Không lấy được thông tin Bệnh nhân. Đề nghị bạn cần chọn ít nhất 1 Bệnh nhân trên lưới");
				result = false;
			}
			else if (Utility.Int32Dbnull(kcbLuotkham.TrangthaiNoitru, -1) == 4)
			{
				Utility.ShowMsg("Bệnh nhân đã được xác nhận dữ liệu nội trú để chuyển thanh toán nên không thể Hủy giường. Đề nghị bạn kiểm tra lại");
				result = false;
			}
			else if (kcbLuotkham.TrangthaiNoitru == 5)
			{
				Utility.ShowMsg("Bệnh nhân đã được duyệt thanh toán nội trú nên bạn không thể sửa lại trạng thái xác nhận dữ liệu nội trú");
				result = false;
			}
			else if (Utility.Byte2Bool(kcbLuotkham.TthaiThanhtoannoitru) || kcbLuotkham.TrangthaiNoitru == 6)
			{
				Utility.ShowMsg("Bệnh nhân đã được thanh toán nội trú nên bạn không thể sửa lại trạng thái xác nhận dữ liệu nội trú");
				result = false;
			}
			else if ((int)kcbLuotkham.IdKhoanoitru != num2)
			{
				Utility.ShowMsg("Bạn không được phân buồng giường cho Bệnh nhân của khoa khác. Đề nghị bạn kiểm tra lại");
				result = false;
			}
			else
			{
				int num3 = Utility.Int32Dbnull(this.grdBuongGiuong.GetValue(NoitruPhanbuonggiuong.Columns.Id));
				this._noitruPhanbuonggiuong = new Select().From<NoitruPhanbuonggiuong>().Where(NoitruPhanbuonggiuong.Columns.Id).IsEqualTo(num3).ExecuteSingle<NoitruPhanbuonggiuong>();
				result = true;
			}
			return result;
		}

		// Token: 0x0600140D RID: 5133 RVA: 0x0027DA5C File Offset: 0x0027BC5C
		private void mnughepgiuong_Click(object sender, EventArgs e)
		{
			if (this.isValidData_Phanbuonggiuong())
			{
				if (this._noitruPhanbuonggiuong != null)
				{
					frm_phanbuonggiuong frm_phanbuonggiuong = new frm_phanbuonggiuong
					{
						txtPatientDept_ID = 
						{
							Text = Utility.sDbnull(this._noitruPhanbuonggiuong.Id)
						},
						ObjPhanbuonggiuong = this._noitruPhanbuonggiuong
					};
					frm_phanbuonggiuong.ShowDialog();
					if (!frm_phanbuonggiuong.BCancel)
					{
						this.LayLichsuBuongGiuong();
					}
				}
			}
		}

		// Token: 0x0600140E RID: 5134 RVA: 0x0027DAD4 File Offset: 0x0027BCD4
		private void tabDiagInfo_SelectedTabChanged(object sender, TabEventArgs e)
		{
			if (this.tabDiagInfo.SelectedTab.Name == "tabPageCauhinh")
			{
				this.mnughepgiuong.Visible = true;
			}
			else
			{
				this.mnughepgiuong.Visible = false;
			}
		}

		// Token: 0x0600140F RID: 5135 RVA: 0x0027DB24 File Offset: 0x0027BD24
		private void cmdconfig2_Click(object sender, EventArgs e)
		{
			frm_Properties frm_Properties = new frm_Properties(PropertyLib._NoitruProperties);
			frm_Properties.ShowDialog();
		}

		// Token: 0x06001410 RID: 5136 RVA: 0x0027DB44 File Offset: 0x0027BD44
		private void label8_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06001411 RID: 5137 RVA: 0x0027DB47 File Offset: 0x0027BD47
		private void txtGiuong_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x040021BB RID: 8635
		private readonly string FileName = string.Format("{0}/{1}", Application.StartupPath, "SplitterDistanceThamKham.txt");

		// Token: 0x040021BC RID: 8636
		private readonly bool _khoanoitrutonghop;

		// Token: 0x040021BD RID: 8637
		private readonly MoneyByLetter MoneyByLetter = new MoneyByLetter();

		// Token: 0x040021BE RID: 8638
		private readonly KCB_CHIDINH_CANLAMSANG _KCB_CHIDINH_CANLAMSANG = new KCB_CHIDINH_CANLAMSANG();

		// Token: 0x040021BF RID: 8639
		private readonly KCB_THAMKHAM _KCB_THAMKHAM = new KCB_THAMKHAM();

		// Token: 0x040021C0 RID: 8640
		private readonly Logger log;

		// Token: 0x040021C1 RID: 8641
		private readonly List<string> lstKQCochitietColumns = new List<string>
		{
			"ten_chitietdichvu",
			"Ket_qua",
			"bt_nam",
			"bt_nu"
		};

		// Token: 0x040021C2 RID: 8642
		private readonly List<string> lstKQKhongchitietColumns = new List<string>
		{
			"Ket_qua",
			"bt_nam",
			"bt_nu"
		};

		// Token: 0x040021C3 RID: 8643
		private readonly DataTable m_dtVTTH_tronggoi = new DataTable();

		// Token: 0x040021C4 RID: 8644
		private readonly AutoCompleteStringCollection _namesCollection = new AutoCompleteStringCollection();

		// Token: 0x040021C5 RID: 8645
		private readonly AutoCompleteStringCollection _namesCollectionBenhChinh = new AutoCompleteStringCollection();

		// Token: 0x040021C6 RID: 8646
		private readonly AutoCompleteStringCollection _namesCollectionBenhPhu = new AutoCompleteStringCollection();

		// Token: 0x040021C7 RID: 8647
		private readonly AutoCompleteStringCollection _namesCollectionKetLuan = new AutoCompleteStringCollection();

		// Token: 0x040021C8 RID: 8648
		private readonly AutoCompleteStringCollection _namesCollectionMaLanKham = new AutoCompleteStringCollection();

		// Token: 0x040021C9 RID: 8649
		private readonly string _strSaveandprintPath = Application.StartupPath + "\\CAUHINH\\DefaultPrinter_PhieuHoaSinh.txt";

		// Token: 0x040021CA RID: 8650
		private bool _allowTextChanged;

		// Token: 0x040021CB RID: 8651
		private int Distance = 488;

		// Token: 0x040021CC RID: 8652
		private bool Selected;

		// Token: 0x040021CD RID: 8653
		private string TEN_BENHPHU = "";

		// Token: 0x040021CE RID: 8654
		private int _CurIdPhieudieutri = -1;

		// Token: 0x040021CF RID: 8655
		private DMUC_CHUNG _dmucChung = new DMUC_CHUNG();

		// Token: 0x040021D0 RID: 8656
		private KCB_KEDONTHUOC _kcbKedonthuoc = new KCB_KEDONTHUOC();

		// Token: 0x040021D1 RID: 8657
		private KcbChandoanKetluan _KcbChandoanKetluan = null;

		// Token: 0x040021D2 RID: 8658
		private bool _buttonClick;

		// Token: 0x040021D3 RID: 8659
		private string _rowFilter = "1=1";

		// Token: 0x040021D4 RID: 8660
		private bool b_Hasloaded;

		// Token: 0x040021D5 RID: 8661
		private DataSet ds = new DataSet();

		// Token: 0x040021D6 RID: 8662
		private DataTable _dtIcd = new DataTable();

		// Token: 0x040021D7 RID: 8663
		private bool hasMorethanOne = true;

		// Token: 0x040021D8 RID: 8664
		private bool isLike = true;

		// Token: 0x040021D9 RID: 8665
		private bool isNhapVien = false;

		// Token: 0x040021DA RID: 8666
		private List<string> _lstResultColumns = new List<string>
		{
			"ten_chitietdichvu",
			"ketqua_cls",
			"binhthuong_nam",
			"binhthuong_nu"
		};

		// Token: 0x040021DB RID: 8667
		private List<string> lstVisibleColumns = new List<string>();

		// Token: 0x040021DC RID: 8668
		private DataTable m_ExamTypeRelationList = new DataTable();

		// Token: 0x040021DD RID: 8669
		private bool m_blnHasLoaded;

		// Token: 0x040021DE RID: 8670
		public string ma_luotkham = "";

		// Token: 0x040021DF RID: 8671
		public bool bCancel = false;

		// Token: 0x040021E0 RID: 8672
		private DataTable m_dtAssignDetail;

		// Token: 0x040021E1 RID: 8673
		private DataTable m_dtBuongGiuong;

		// Token: 0x040021E2 RID: 8674
		private DataTable m_dtChandoanKCB = new DataTable();

		// Token: 0x040021E3 RID: 8675
		private DataTable m_dtChedoDinhduong = new DataTable();

		// Token: 0x040021E4 RID: 8676
		private DataTable m_dtChiphithem;

		// Token: 0x040021E5 RID: 8677
		private DataTable m_dtDataVTYT = new DataTable();

		// Token: 0x040021E6 RID: 8678
		private DataTable m_dtDoctorAssign;

		// Token: 0x040021E7 RID: 8679
		private DataTable m_dtDonthuoc = new DataTable();

		// Token: 0x040021E8 RID: 8680
		private DataTable m_dtDonthuocChitiet_View = new DataTable();

		// Token: 0x040021E9 RID: 8681
		private DataTable m_dtGoidichvu;

		// Token: 0x040021EA RID: 8682
		private DataTable m_dtPatients = new DataTable();

		// Token: 0x040021EB RID: 8683
		private DataTable m_dtPhieudieutri;

		// Token: 0x040021EC RID: 8684
		private DataTable m_dtReport = new DataTable();

		// Token: 0x040021ED RID: 8685
		private DataTable m_dtTamung;

		// Token: 0x040021EE RID: 8686
		private DataTable m_dtVTTH = new DataTable();

		// Token: 0x040021EF RID: 8687
		private DataTable m_dtVTTHChitiet_View = new DataTable();

		// Token: 0x040021F0 RID: 8688
		private action m_enActChandoan = action.FirstOrFinished;

		// Token: 0x040021F1 RID: 8689
		private DataTable m_hdt = new DataTable();

		// Token: 0x040021F2 RID: 8690
		private DataTable m_kl;

		// Token: 0x040021F3 RID: 8691
		private string m_strDefaultLazerPrinterName = "";

		// Token: 0x040021F4 RID: 8692
		private string malankham = "";

		// Token: 0x040021F5 RID: 8693
		public KcbDanhsachBenhnhan objBenhnhan = null;

		// Token: 0x040021F6 RID: 8694
		public KcbLuotkham objLuotkham = null;

		// Token: 0x040021F7 RID: 8695
		private NoitruPhieudieutri objPhieudieutri;

		// Token: 0x040021F8 RID: 8696
		private frm_DanhSachKham objSoKham;

		// Token: 0x040021F9 RID: 8697
		private GridEXRow row_Selected;

		// Token: 0x040021FA RID: 8698
		private bool trieuchung;

		// Token: 0x040021FB RID: 8699
		private bool viewAll;

		// Token: 0x040021FC RID: 8700
		private DataTable m_dtReportAssignInfo;

		// Token: 0x040021FD RID: 8701
		private DataTable _mDtKhoanoitru;

		// Token: 0x040021FE RID: 8702
		private NoitruPhanbuonggiuong _noitruPhanbuonggiuong;
	}
}
