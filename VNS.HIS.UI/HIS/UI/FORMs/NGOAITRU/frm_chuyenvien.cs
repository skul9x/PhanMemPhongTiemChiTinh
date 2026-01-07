using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Transactions;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.DANHMUC;
using VNS.HIS.UI.Forms.Cauhinh;
using VNS.HIS.UI.NGOAITRU;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.NGOAITRU
{
	// Token: 0x020000CC RID: 204
	public partial class frm_chuyenvien : Form
	{
		// Token: 0x06001275 RID: 4725 RVA: 0x00243E70 File Offset: 0x00242070
		public frm_chuyenvien()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.InitEvents();
		}

		// Token: 0x06001276 RID: 4726 RVA: 0x00243EEC File Offset: 0x002420EC
		private void InitEvents()
		{
			this.txtMaluotkham.KeyDown += this.txtMaluotkham_KeyDown;
			base.KeyDown += this.frm_chuyenvien_KeyDown;
			base.Load += this.frm_chuyenvien_Load;
			this.txtphuongtienvc._OnSaveAs += this.txtphuongtienvc__OnSaveAs;
			this.txtphuongtienvc._OnShowData += this.txtphuongtienvc__OnShowData;
			this.txtTrangthainguoibenh._OnSaveAs += this.txtTrangthainguoibenh__OnSaveAs;
			this.txtTrangthainguoibenh._OnShowData += this.txtTrangthainguoibenh__OnShowData;
			this.txtdauhieucls._OnSaveAs += this.txtdauhieucls__OnSaveAs;
			this.txtdauhieucls._OnShowData += this.txtdauhieucls__OnShowData;
			this.txtMaBenhChinh.KeyDown += this.txtMaBenhChinh_KeyDown;
			this.txtMaBenhChinh.TextChanged += this.txtMaBenhChinh_TextChanged;
			this.txtHuongdieutri._OnSaveAs += this.txtHuongdieutri__OnSaveAs;
			this.txtHuongdieutri._OnShowData += this.txtHuongdieutri__OnShowData;
			this.cmdExit.Click += this.cmdExit_Click;
			this.cmdChuyen.Click += this.cmdChuyen_Click;
			this.cmdHuy.Click += this.cmdHuy_Click;
			this.cmdgetPatient.Click += this.cmdgetPatient_Click;
			this.cmdGetBV.Click += this.cmdGetBV_Click;
			this.cmdPrint.Click += this.cmdPrint_Click;
		}

		// Token: 0x06001277 RID: 4727 RVA: 0x002440B8 File Offset: 0x002422B8
		private void cmdPrint_Click(object sender, EventArgs e)
		{
			Utility.WaitNow(this);
			DataTable dataTable = SPs.KcbThamkhamPhieuchuyenvien(Utility.DoTrim(this.txtMaluotkham.Text)).GetDataSet().Tables[0];
			if (dataTable.Rows.Count <= 0)
			{
				Utility.ShowMsg("Không tìm thấy dữ liệu cho báo cáo", "Thông báo", MessageBoxIcon.Exclamation);
			}
			else
			{
				THU_VIEN_CHUNG.CreateXML(dataTable, "thamkham_phieuchuyenvien.XML");
				Utility.UpdateLogotoDatatable(ref dataTable);
				string pVal = globalVariables.gv_strTenNhanvien;
				if (string.IsNullOrEmpty(globalVariables.gv_strTenNhanvien))
				{
					pVal = globalVariables.UserName;
				}
				string pVal2 = "";
				string path = "";
				ReportDocument report = Utility.GetReport("thamkham_phieuchuyenvien", ref pVal2, ref path);
				if (report != null)
				{
					try
					{
						frmPrintPreview frmPrintPreview = new frmPrintPreview("PHIẾU CHUYỂN TUYẾN", report, true, dataTable.Rows.Count > 0);
						report.SetDataSource(dataTable);
						frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
						frmPrintPreview.mv_sReportCode = "thamkham_phieuchuyenvien";
						Utility.SetParameterValue(report, "StaffName", pVal);
						Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
						Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
						Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
						Utility.SetParameterValue(report, "Phone", globalVariables.Branch_Phone);
						Utility.SetParameterValue(report, "sTitleReport", pVal2);
						Utility.SetParameterValue(report, "CurrentDate", Utility.FormatDateTimeWithThanhPho(this.dtpNgayin.Value));
						Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
						Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
						frmPrintPreview.crptViewer.ReportSource = report;
						frmPrintPreview.ShowDialog();
					}
					catch (Exception ex)
					{
						Utility.CatchException(ex);
					}
					finally
					{
						Utility.DefaultNow(this);
						GC.Collect();
						Utility.FreeMemory(report);
					}
				}
			}
		}

		// Token: 0x06001278 RID: 4728 RVA: 0x002442F4 File Offset: 0x002424F4
		private void cmdGetBV_Click(object sender, EventArgs e)
		{
			frm_danhsachbenhvien frm_danhsachbenhvien = new frm_danhsachbenhvien();
			if (frm_danhsachbenhvien.ShowDialog() == DialogResult.OK)
			{
				this.txtNoichuyenden.SetId(frm_danhsachbenhvien.idBenhvien);
			}
		}

		// Token: 0x06001279 RID: 4729 RVA: 0x00244334 File Offset: 0x00242534
		private void cmdgetPatient_Click(object sender, EventArgs e)
		{
			frm_DSACH_BN_TKIEM frm_DSACH_BN_TKIEM = new frm_DSACH_BN_TKIEM("ALL");
			if (frm_DSACH_BN_TKIEM.ShowDialog() == DialogResult.OK)
			{
				this.txtMaluotkham.Text = frm_DSACH_BN_TKIEM.MaLuotkham;
				this.txtMaluotkham_KeyDown(this.txtMaluotkham, new KeyEventArgs(Keys.Return));
			}
		}

		// Token: 0x0600127A RID: 4730 RVA: 0x00244388 File Offset: 0x00242588
		private void cmdHuy_Click(object sender, EventArgs e)
		{
			if (this.objLuotkham == null)
			{
				Utility.SetMsg(this.lblMsg, "Bạn cần chọn bệnh nhân trước khi thực hiện hủy chuyển viện", true);
			}
			else if (Utility.AcceptQuestion(string.Format("Bạn có chắc chắn muốn hủy chuyển viện cho bệnh nhân {0} hay không?", this.txtTenBN.Text), "Xác nhận hủy chuyển viện", true))
			{
				try
				{
					using (TransactionScope transactionScope = new TransactionScope())
					{
						using (new SharedDbConnectionScope())
						{
							this.objLuotkham.TthaiChuyendi = new byte?(0);
							this.objLuotkham.IdBenhvienDi = new short?(-1);
							this.objLuotkham.IdBacsiChuyenvien = new short?(-1);
							this.objLuotkham.NgayRavien = null;
							this.objLuotkham.IsNew = false;
							this.objLuotkham.MarkOld();
							this.objLuotkham.Save();
							new Delete().From(KcbPhieuchuyenvien.Schema).Where(KcbPhieuchuyenvien.Columns.IdPhieu).IsEqualTo(Utility.Int32Dbnull(this.txtId.Text, -1)).Execute();
						}
						transactionScope.Complete();
						Utility.SetMsg(this.lblMsg, string.Format("Hủy chuyển viện cho bệnh nhân {0} thành công", this.txtTenBN.Text), true);
					}
				}
				catch (Exception ex)
				{
					Utility.CatchException(ex);
				}
			}
		}

		// Token: 0x0600127B RID: 4731 RVA: 0x00244558 File Offset: 0x00242758
		private void cmdChuyen_Click(object sender, EventArgs e)
		{
			Utility.SetMsg(this.lblMsg, "", false);
			if (this.txtNoichuyenden.MyCode == "-1")
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải nhập thông tin nơi chuyển đến", true);
				this.txtNoichuyenden.Focus();
			}
			else if (Utility.DoTrim(this.txtdauhieucls.Text) == "")
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải nhập thông tin dấu hiệu lâm sàng", true);
				this.txtdauhieucls.Focus();
			}
			else if (Utility.DoTrim(this.txtChandoan.Text) == "" && Utility.DoTrim(this.txtMaBenhChinh.Text) == "")
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải nhập thông tin chẩn đoán", true);
				this.txtMaBenhChinh.Focus();
			}
			else if (Utility.DoTrim(this.txtTrangthainguoibenh.Text) == "")
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải nhập thông tin trạng thái người bệnh", true);
				this.txtTrangthainguoibenh.Focus();
			}
			else if (Utility.DoTrim(this.txtHuongdieutri.Text) == "")
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải nhập thông tin hướng điều trị", true);
				this.txtHuongdieutri.Focus();
			}
			else
			{
				try
				{
					KcbPhieuchuyenvien kcbPhieuchuyenvien = null;
					SqlQuery sqlQuery = new Select().From(KcbPhieuchuyenvien.Schema).Where(KcbPhieuchuyenvien.Columns.MaLuotkham).IsEqualTo(Utility.sDbnull(this.txtMaluotkham.Text));
					if (this.m_enAct == action.Insert && sqlQuery.GetRecordCount() <= 0)
					{
						kcbPhieuchuyenvien = new KcbPhieuchuyenvien();
						kcbPhieuchuyenvien.IsNew = true;
						kcbPhieuchuyenvien.NgayTao = globalVariables.SysDate;
						kcbPhieuchuyenvien.NguoiTao = globalVariables.UserName;
						kcbPhieuchuyenvien.SoChuyentuyen = (long)Utility.Int32Dbnull(frm_chuyenvien.GetmaxSoChuyenVien());
					}
					else
					{
						kcbPhieuchuyenvien = ReadOnlyRecord<KcbPhieuchuyenvien>.FetchByID(Utility.Int32Dbnull(this.txtId.Text));
						kcbPhieuchuyenvien.IsNew = false;
						kcbPhieuchuyenvien.MarkOld();
						kcbPhieuchuyenvien.NguoiSua = globalVariables.UserName;
						kcbPhieuchuyenvien.NgaySua = new DateTime?(globalVariables.SysDate);
						kcbPhieuchuyenvien.SoChuyentuyen = (long)Utility.Int32Dbnull(this.txtsochuyenvien.Text, -1);
					}
					kcbPhieuchuyenvien.IdBenhnhan = this.objLuotkham.IdBenhnhan;
					kcbPhieuchuyenvien.MaLuotkham = this.objLuotkham.MaLuotkham;
					kcbPhieuchuyenvien.IdBenhvienChuyenden = Utility.Int16Dbnull(this.txtNoichuyenden.MyID, -1);
					kcbPhieuchuyenvien.DauhieuCls = Utility.DoTrim(this.txtdauhieucls.Text);
					kcbPhieuchuyenvien.KetquaXnCls = Utility.DoTrim(this.txtketquaCls.Text);
					kcbPhieuchuyenvien.ChanDoan = Utility.DoTrim(this.txtChandoan.Text);
					kcbPhieuchuyenvien.Mabenh = Utility.DoTrim(this.txtMaBenhChinh.Text);
					kcbPhieuchuyenvien.ThuocSudung = Utility.DoTrim(this.txtThuocsudung.Text);
					kcbPhieuchuyenvien.TrangthaiBenhnhan = Utility.DoTrim(this.txtTrangthainguoibenh.Text);
					kcbPhieuchuyenvien.HuongDieutri = Utility.DoTrim(this.txtHuongdieutri.Text);
					kcbPhieuchuyenvien.LydoChuyen = Utility.sDbnull(this.radDuDieukien.Checked ? "1" : "0");
					kcbPhieuchuyenvien.PhuongtienChuyen = Utility.DoTrim(this.txtphuongtienvc.Text);
					kcbPhieuchuyenvien.NgayChuyenvien = this.dtNgaychuyenvien.Value;
					kcbPhieuchuyenvien.IdBacsiChuyenvien = new short?(Utility.Int16Dbnull(this.cboDoctorAssign.SelectedValue, -1));
					kcbPhieuchuyenvien.TenNguoichuyen = Utility.DoTrim(this.txtNguoivanchuyen.Text);
					kcbPhieuchuyenvien.NoiTru = this.noitru;
					kcbPhieuchuyenvien.IdRavien = new int?(Utility.Int32Dbnull(this.txtIdravien.Text, -1));
					kcbPhieuchuyenvien.IdKhoanoitru = new int?(Utility.Int32Dbnull(this.txtIdkhoanoitru.Text, -1));
					kcbPhieuchuyenvien.IdBuong = new int?(Utility.Int32Dbnull(this.txtidBuong.Text, -1));
					kcbPhieuchuyenvien.IdGiuong = new int?(Utility.Int32Dbnull(this.txtidgiuong.Text, -1));
					using (TransactionScope transactionScope = new TransactionScope())
					{
						using (new SharedDbConnectionScope())
						{
							kcbPhieuchuyenvien.Save();
							this.objLuotkham.TthaiChuyendi = new byte?(1);
							this.objLuotkham.IdBacsiChuyenvien = kcbPhieuchuyenvien.IdBacsiChuyenvien;
							this.objLuotkham.MabenhChinh = kcbPhieuchuyenvien.Mabenh;
							this.objLuotkham.NgayKetthuc = new DateTime?(kcbPhieuchuyenvien.NgayChuyenvien);
							this.objLuotkham.NguoiKetthuc = kcbPhieuchuyenvien.NguoiTao;
							this.objLuotkham.NgayRavien = new DateTime?(kcbPhieuchuyenvien.NgayChuyenvien);
							this.objLuotkham.KetLuan = "Chuyển viện";
							this.objLuotkham.HuongDieutri = "Chuyển viện";
							this.objLuotkham.IdBenhvienDi = new short?(Utility.Int16Dbnull(this.txtNoichuyenden.MyID, -1));
							this.objLuotkham.IsNew = false;
							this.objLuotkham.MarkOld();
							this.objLuotkham.Save();
							KcbChandoanKetluan kcbChandoanKetluan = new Select().From(KcbChandoanKetluan.Schema).Where(KcbChandoanKetluan.Columns.MaLuotkham).IsEqualTo(this.objLuotkham.MaLuotkham).And(KcbChandoanKetluan.Columns.IdBenhnhan).IsEqualTo(this.objLuotkham.IdBenhnhan).ExecuteSingle<KcbChandoanKetluan>();
							if (kcbChandoanKetluan != null)
							{
								new Update(KcbChandoanKetluan.Schema).Set(KcbChandoanKetluan.Columns.MabenhChinh).EqualTo(this.objLuotkham.MabenhChinh).Where(KcbChandoanKetluan.Columns.IdBenhnhan).IsEqualTo(this.objLuotkham.IdBenhnhan).And(KcbChandoanKetluan.Columns.MaLuotkham).IsEqualTo(this.objLuotkham.MaLuotkham).And(KcbChandoanKetluan.Columns.Noitru).IsEqualTo(0).Execute();
							}
							else
							{
								new KcbChandoanKetluan
								{
									IdBenhnhan = Utility.Int64Dbnull(this.objLuotkham.IdBenhnhan),
									MaLuotkham = Utility.sDbnull(this.objLuotkham.MaLuotkham, ""),
									SongayDieutri = new short?(1),
									MabenhChinh = this.objLuotkham.MabenhChinh,
									NgayChandoan = globalVariables.SysDate,
									NguoiTao = globalVariables.UserName,
									IdBacsikham = globalVariables.gv_intIDNhanvien,
									IpMaytao = globalVariables.gv_strIPAddress,
									Noitru = 0,
									IsNew = true
								}.Save();
							}
							new Update(KcbDangkyKcb.Schema).Set(KcbDangkyKcb.Columns.TrangThai).EqualTo(1).Where(KcbDangkyKcb.Columns.MaLuotkham).IsEqualTo(this.objLuotkham.MaLuotkham).And(KcbDangkyKcb.Columns.IdBenhnhan).IsEqualTo(this.objLuotkham.IdBenhnhan).Execute();
						}
						transactionScope.Complete();
					}
					Utility.SetMsg(this.lblMsg, "Cập nhật phiếu chuyển viện thành công", false);
					if (this.m_enAct == action.Insert)
					{
						this.cmdPrint.Enabled = true;
					}
					this.m_enAct = action.Update;
					this.txtId.Text = kcbPhieuchuyenvien.IdPhieu.ToString();
				}
				catch (Exception ex)
				{
					Utility.CatchException(ex);
				}
			}
		}

		// Token: 0x0600127C RID: 4732 RVA: 0x00244DAC File Offset: 0x00242FAC
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.DialogResult = DialogResult.Cancel;
			base.Close();
		}

		// Token: 0x0600127D RID: 4733 RVA: 0x00244DC0 File Offset: 0x00242FC0
		private void txtHuongdieutri__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtphuongtienvc.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string text = this.txtphuongtienvc.Text;
				this.txtphuongtienvc.Init();
				this.txtphuongtienvc._Text = text;
				this.txtphuongtienvc.Focus();
			}
		}

		// Token: 0x0600127E RID: 4734 RVA: 0x00244E24 File Offset: 0x00243024
		private void txtHuongdieutri__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txtHuongdieutri.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtphuongtienvc.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txtphuongtienvc.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string text = this.txtphuongtienvc.Text;
					this.txtphuongtienvc.Init();
					this.txtphuongtienvc._Text = text;
					this.txtphuongtienvc.Focus();
				}
			}
		}

		// Token: 0x0600127F RID: 4735 RVA: 0x00244EC0 File Offset: 0x002430C0
		private void txtdauhieucls__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtdauhieucls.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string text = this.txtdauhieucls.Text;
				this.txtdauhieucls.Init();
				this.txtdauhieucls._Text = text;
				this.txtdauhieucls.Focus();
			}
		}

		// Token: 0x06001280 RID: 4736 RVA: 0x00244F24 File Offset: 0x00243124
		private void txtdauhieucls__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txtdauhieucls.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtdauhieucls.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txtdauhieucls.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string text = this.txtdauhieucls.Text;
					this.txtdauhieucls.Init();
					this.txtdauhieucls._Text = text;
					this.txtdauhieucls.Focus();
				}
			}
		}

		// Token: 0x06001281 RID: 4737 RVA: 0x00244FC0 File Offset: 0x002431C0
		private void txtTrangthainguoibenh__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtTrangthainguoibenh.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string text = this.txtTrangthainguoibenh.Text;
				this.txtTrangthainguoibenh.Init();
				this.txtTrangthainguoibenh._Text = text;
				this.txtTrangthainguoibenh.Focus();
			}
		}

		// Token: 0x06001282 RID: 4738 RVA: 0x00245024 File Offset: 0x00243224
		private void txtTrangthainguoibenh__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txtTrangthainguoibenh.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtTrangthainguoibenh.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txtTrangthainguoibenh.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string text = this.txtTrangthainguoibenh.Text;
					this.txtTrangthainguoibenh.Init();
					this.txtTrangthainguoibenh._Text = text;
					this.txtTrangthainguoibenh.Focus();
				}
			}
		}

		// Token: 0x06001283 RID: 4739 RVA: 0x002450C0 File Offset: 0x002432C0
		private void txtphuongtienvc__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtphuongtienvc.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string text = this.txtphuongtienvc.Text;
				this.txtphuongtienvc.Init();
				this.txtphuongtienvc._Text = text;
				this.txtphuongtienvc.Focus();
			}
		}

		// Token: 0x06001284 RID: 4740 RVA: 0x00245124 File Offset: 0x00243324
		private void txtphuongtienvc__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txtHuongdieutri.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtphuongtienvc.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txtphuongtienvc.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string text = this.txtphuongtienvc.Text;
					this.txtphuongtienvc.Init();
					this.txtphuongtienvc._Text = text;
					this.txtphuongtienvc.Focus();
				}
			}
		}

		// Token: 0x06001285 RID: 4741 RVA: 0x002451C0 File Offset: 0x002433C0
		private void Load_DSach_ICD()
		{
			try
			{
				this.dt_ICD = this._KCB_THAMKHAM.LaydanhsachBenh();
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình lấy danh sách ICD");
			}
		}

		// Token: 0x06001286 RID: 4742 RVA: 0x00245204 File Offset: 0x00243404
		private void frm_chuyenvien_Load(object sender, EventArgs e)
		{
			try
			{
				this.LaydanhsachBacsi();
				this.AutocompleteBenhvien();
				this.txtphuongtienvc.Init();
				this.txtTrangthainguoibenh.Init();
				this.txtHuongdieutri.Init();
				this.txtdauhieucls.Init();
				this.dtNgaychuyenvien.Value = DateTime.Now;
				this.dtpNgayin.Value = DateTime.Now;
				this.Load_DSach_ICD();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06001287 RID: 4743 RVA: 0x002452A0 File Offset: 0x002434A0
		private void txtMaBenhChinh_TextChanged(object sender, EventArgs e)
		{
			try
			{
				this.hasMorethanOne = true;
				DataRow[] array;
				if (this.isLike)
				{
					array = globalVariables.gv_dtDmucBenh.Select(DmucBenh.Columns.MaBenh + " like '" + Utility.sDbnull(this.txtMaBenhChinh.Text, "") + "%'");
				}
				else
				{
					array = globalVariables.gv_dtDmucBenh.Select(DmucBenh.Columns.MaBenh + " = '" + Utility.sDbnull(this.txtMaBenhChinh.Text, "") + "'");
				}
				if (!string.IsNullOrEmpty(this.txtMaBenhChinh.Text))
				{
					if (array.GetLength(0) == 1)
					{
						this.hasMorethanOne = false;
						this.txtMaBenhChinh.Text = array[0][DmucBenh.Columns.MaBenh].ToString();
						this.txtChandoan.Text = Utility.sDbnull(array[0][DmucBenh.Columns.TenBenh], "");
					}
					else
					{
						this.txtChandoan.Text = "";
					}
				}
				else
				{
					this.txtChandoan.Text = "";
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
			finally
			{
			}
		}

		// Token: 0x06001288 RID: 4744 RVA: 0x00245414 File Offset: 0x00243614
		private void txtMaBenhChinh_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.DSACH_ICD(this.txtMaBenhChinh, DmucChung.Columns.Ma, 0);
				this.hasMorethanOne = false;
			}
		}

		// Token: 0x06001289 RID: 4745 RVA: 0x00245450 File Offset: 0x00243650
		private void DSACH_ICD(EditBox tEditBox, string LOAITIMKIEM, int CP)
		{
			try
			{
				string filterExpression = "";
				if (LOAITIMKIEM.ToUpper() == DmucChung.Columns.Ten)
				{
					filterExpression = string.Concat(new string[]
					{
						" Disease_Name like '%",
						tEditBox.Text,
						"%' OR FirstChar LIKE '%",
						tEditBox.Text,
						"%'"
					});
				}
				else if (LOAITIMKIEM == DmucChung.Columns.Ma)
				{
					filterExpression = DmucBenh.Columns.MaBenh + " LIKE '%" + tEditBox.Text + "%'";
				}
				DataRow[] array = this.dt_ICD.Select(filterExpression);
				if (array.Length == 1)
				{
					if (CP == 0)
					{
						this.txtMaBenhChinh.Text = "";
						this.txtMaBenhChinh.Text = Utility.sDbnull(array[0][DmucBenh.Columns.MaBenh], "");
						this.hasMorethanOne = false;
						this.txtMaBenhChinh_TextChanged(this.txtMaBenhChinh, new EventArgs());
						this.txtMaBenhChinh.Focus();
					}
				}
				else if (array.Length > 1)
				{
					frm_DanhSach_ICD frm_DanhSach_ICD = new frm_DanhSach_ICD(CP);
					frm_DanhSach_ICD.dt_ICD = array.CopyToDataTable<DataRow>();
					frm_DanhSach_ICD.ShowDialog();
					if (!frm_DanhSach_ICD.has_Cancel)
					{
						List<GridEXRow> lstSelectedRows = frm_DanhSach_ICD.lstSelectedRows;
						if (CP == 0)
						{
							this.isLike = false;
							this.txtMaBenhChinh.Text = "";
							this.txtMaBenhChinh.Text = Utility.sDbnull(lstSelectedRows[0].Cells[DmucBenh.Columns.MaBenh].Value, "");
							this.hasMorethanOne = false;
							this.txtMaBenhChinh_TextChanged(this.txtMaBenhChinh, new EventArgs());
						}
					}
					else
					{
						this.hasMorethanOne = true;
					}
				}
				else
				{
					this.hasMorethanOne = true;
				}
			}
			catch
			{
			}
			finally
			{
				this.isLike = true;
				this.hasMorethanOne = true;
			}
		}

		// Token: 0x0600128A RID: 4746 RVA: 0x00245698 File Offset: 0x00243898
		private void LaydanhsachBacsi()
		{
			try
			{
				DataTable dataTable = THU_VIEN_CHUNG.LaydanhsachBacsi(-1, 0);
				DataBinding.BindDataCombox(this.cboDoctorAssign, dataTable, DmucNhanvien.Columns.IdNhanvien, DmucNhanvien.Columns.TenNhanvien, "---Bác sỹ chỉ định---", true);
				if (globalVariables.gv_intIDNhanvien <= 0)
				{
					if (this.cboDoctorAssign.Items.Count > 0)
					{
						this.cboDoctorAssign.SelectedIndex = 0;
					}
				}
				else if (this.cboDoctorAssign.Items.Count > 0)
				{
					this.cboDoctorAssign.SelectedIndex = Utility.GetSelectedIndex(this.cboDoctorAssign, globalVariables.gv_intIDNhanvien.ToString());
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600128B RID: 4747 RVA: 0x0024575C File Offset: 0x0024395C
		private void frm_chuyenvien_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.ProcessTabKey(true);
			}
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
			if (e.Control && e.KeyCode == Keys.S)
			{
				this.cmdChuyen.PerformClick();
			}
			if (e.Control && e.KeyCode == Keys.P)
			{
				this.cmdPrint.PerformClick();
			}
		}

		// Token: 0x0600128C RID: 4748 RVA: 0x002457F4 File Offset: 0x002439F4
		public static int GetmaxSoChuyenVien()
		{
			int num = new Select(new Aggregate[]
			{
				Aggregate.Max(KcbPhieuchuyenvien.SoChuyentuyenColumn)
			}).From(KcbPhieuchuyenvien.Schema).ExecuteScalar<int>();
			return num + 1;
		}

		// Token: 0x0600128D RID: 4749 RVA: 0x00245838 File Offset: 0x00243A38
		public void txtMaluotkham_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				if (e.KeyCode == Keys.Return && Utility.DoTrim(this.txtMaluotkham.Text) != "")
				{
					DataTable dataTable = new DataTable();
					this.objLuotkham = null;
					string text = Utility.AutoFullPatientCode(this.txtMaluotkham.Text);
					this.ClearControls();
					this.txtMaluotkham.Text = text;
					DataTable dataTable2 = new KCB_THAMKHAM().TimkiemThongtinBenhnhansaukhigoMaBN(this.txtMaluotkham.Text, -1, globalVariables.MA_KHOA_THIEN);
					if (dataTable2 != null && dataTable2.Rows.Count > 0)
					{
						this.txtIdBn.Text = Utility.sDbnull(dataTable2.Rows[0][KcbDanhsachBenhnhan.Columns.IdBenhnhan], "");
						this.objLuotkham = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(this.txtIdBn.Text).And(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(this.txtMaluotkham.Text).ExecuteSingle<KcbLuotkham>();
						this.txtTenBN.Text = Utility.sDbnull(dataTable2.Rows[0][KcbDanhsachBenhnhan.Columns.TenBenhnhan], "");
						this.txttuoi.Text = Utility.sDbnull(dataTable2.Rows[0]["Tuoi"], "");
						this.txtgioitinh.Text = Utility.sDbnull(dataTable2.Rows[0][KcbDanhsachBenhnhan.Columns.GioiTinh], "");
						this.txtDiaChi.Text = Utility.sDbnull(dataTable2.Rows[0][KcbDanhsachBenhnhan.Columns.DiaChi], "");
						this.txtmatheBhyt.Text = Utility.sDbnull(dataTable2.Rows[0][KcbLuotkham.Columns.MatheBhyt], "");
						this.txtKhoanoitru.Text = Utility.sDbnull(dataTable2.Rows[0]["ten_khoaphong_noitru"], "");
						this.txtBuong.Text = Utility.sDbnull(dataTable2.Rows[0][NoitruDmucBuong.Columns.TenBuong], "");
						this.txtGiuong.Text = Utility.sDbnull(dataTable2.Rows[0][NoitruDmucGiuongbenh.Columns.TenGiuong], "");
						this.txtIdkhoanoitru.Text = Utility.sDbnull(dataTable2.Rows[0][KcbLuotkham.Columns.IdKhoanoitru], "-1");
						this.txtIdravien.Text = Utility.sDbnull(dataTable2.Rows[0][KcbLuotkham.Columns.IdRavien], "-1");
						this.txtidBuong.Text = Utility.sDbnull(dataTable2.Rows[0][KcbLuotkham.Columns.IdBuong], "-1");
						this.txtidgiuong.Text = Utility.sDbnull(dataTable2.Rows[0][KcbLuotkham.Columns.IdGiuong], "-1");
						this.txtThuocsudung.Text = Utility.sDbnull(dataTable2.Rows[0]["thuoc_sudung"], "");
						this.txtMaBenhChinh.Text = Utility.sDbnull(dataTable2.Rows[0][KcbLuotkham.Columns.MabenhChinh], "");
						this.txtChandoan.Text = Utility.sDbnull(dataTable2.Rows[0]["chan_doan"], "");
						this.txtketquaCls.Text = Utility.sDbnull(dataTable2.Rows[0]["ketqua_cls"], "");
						this.objPhieuchuyenvien = new Select().From(KcbPhieuchuyenvien.Schema).Where(KcbPhieuchuyenvien.Columns.IdBenhnhan).IsEqualTo(this.txtIdBn.Text).And(KcbPhieuchuyenvien.Columns.MaLuotkham).IsEqualTo(this.txtMaluotkham.Text).ExecuteSingle<KcbPhieuchuyenvien>();
						if (this.objPhieuchuyenvien != null)
						{
							this.txtId.Text = this.objPhieuchuyenvien.IdPhieu.ToString();
							this.txtsochuyenvien.Text = Utility.sDbnull(this.objPhieuchuyenvien.SoChuyentuyen);
							this.txtNoichuyenden.SetId(this.objPhieuchuyenvien.IdBenhvienChuyenden);
							this.txtdauhieucls._Text = this.objPhieuchuyenvien.DauhieuCls;
							this.txtketquaCls.Text = this.objPhieuchuyenvien.KetquaXnCls;
							this.txtChandoan.Text = Utility.sDbnull(this.objPhieuchuyenvien.ChanDoan, "");
							this.txtMaBenhChinh.Text = Utility.sDbnull(this.objPhieuchuyenvien.Mabenh, "");
							this.txtThuocsudung.Text = this.objPhieuchuyenvien.ThuocSudung;
							this.txtTrangthainguoibenh._Text = this.objPhieuchuyenvien.TrangthaiBenhnhan;
							this.txtHuongdieutri._Text = this.objPhieuchuyenvien.HuongDieutri;
							this.txtphuongtienvc._Text = this.objPhieuchuyenvien.PhuongtienChuyen;
							this.txtNguoivanchuyen.Text = this.objPhieuchuyenvien.TenNguoichuyen;
							this.cboDoctorAssign.SelectedIndex = Utility.GetSelectedIndex(this.cboDoctorAssign, Utility.sDbnull(this.objPhieuchuyenvien.IdBacsiChuyenvien, "-1"));
							this.cmdPrint.Enabled = true;
							this.cmdHuy.Enabled = true;
						}
						else
						{
							this.txtsochuyenvien.Text = Utility.sDbnull(frm_chuyenvien.GetmaxSoChuyenVien());
							this.cmdPrint.Enabled = false;
							this.cmdHuy.Enabled = false;
						}
						this.m_enAct = ((this.objPhieuchuyenvien == null) ? action.Insert : action.Update);
						if (this.m_enAct == action.Insert)
						{
							this.cmdPrint.Enabled = false;
						}
						else
						{
							this.cmdPrint.Enabled = true;
						}
						this.dtNgaychuyenvien.Focus();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi: " + ex.Message);
			}
			finally
			{
				this.AllowTextChanged = true;
			}
		}

		// Token: 0x0600128E RID: 4750 RVA: 0x00245F80 File Offset: 0x00244180
		private void AutocompleteBenhvien()
		{
			DataTable dataTable = new Select().From(DmucBenhvien.Schema).Where(DmucBenhvien.Columns.Trangthai).IsEqualTo(1).OrderAsc(new string[]
			{
				DmucBenhvien.Columns.SttHthi
			}).ExecuteDataSet().Tables[0];
			try
			{
				if (dataTable != null)
				{
					if (!dataTable.Columns.Contains("ShortCut"))
					{
						dataTable.Columns.Add(new DataColumn("ShortCut", typeof(string)));
					}
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string text = dataRow[DmucBenhvien.Columns.TenBenhvien].ToString().Trim() + " " + Utility.Bodau(dataRow[DmucBenhvien.Columns.TenBenhvien].ToString().Trim());
						string text2 = dataRow[DmucBenhvien.Columns.MaBenhvien].ToString().Trim();
						string[] array = text.ToLower().Split(new char[]
						{
							' '
						});
						string text3 = "";
						foreach (string text4 in array)
						{
							if (text4.Trim() != "")
							{
								text3 = text3 + text4 + " ";
							}
						}
						text2 += text3;
						foreach (string text4 in array)
						{
							if (text4.Trim() != "")
							{
								text2 += text4.Substring(0, 1);
							}
						}
						dataRow["ShortCut"] = text2;
					}
					List<string> autoCompleteList = new List<string>();
					EnumerableRowCollection<string> source = from p in dataTable.AsEnumerable()
					select string.Concat(new string[]
					{
						p[DmucBenhvien.Columns.IdBenhvien].ToString(),
						"#",
						p[DmucBenhvien.Columns.MaBenhvien].ToString(),
						"@",
						p[DmucBenhvien.Columns.TenBenhvien].ToString(),
						"@",
						p["shortcut"].ToString()
					});
					autoCompleteList = source.ToList<string>();
					this.txtNoichuyenden.AutoCompleteList = autoCompleteList;
					this.txtNoichuyenden.TextAlign = HorizontalAlignment.Left;
					this.txtNoichuyenden.CaseSensitive = false;
					this.txtNoichuyenden.MinTypedCharacters = 1;
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
			finally
			{
			}
		}

		// Token: 0x0600128F RID: 4751 RVA: 0x00246288 File Offset: 0x00244488
		private void ClearControls()
		{
			try
			{
				this.cmdPrint.Enabled = false;
				this.cmdHuy.Enabled = false;
				foreach (object obj in this.pnlTop.Controls)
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
				foreach (object obj2 in this.pnlFill.Controls)
				{
					Control control = (Control)obj2;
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
			catch (Exception)
			{
			}
		}

		// Token: 0x06001290 RID: 4752 RVA: 0x002464A4 File Offset: 0x002446A4
		private void cmdSearchBenhChinh_Click(object sender, EventArgs e)
		{
			this.ShowDiseaseList();
		}

		// Token: 0x06001291 RID: 4753 RVA: 0x002464B0 File Offset: 0x002446B0
		private void ShowDiseaseList()
		{
			try
			{
				frm_QuickSearchDiseases frm_QuickSearchDiseases = new frm_QuickSearchDiseases();
				frm_QuickSearchDiseases.DiseaseType_ID = -1;
				frm_QuickSearchDiseases.ShowDialog();
				if (frm_QuickSearchDiseases.m_blnCancel)
				{
					this.txtMaBenhChinh.Text = frm_QuickSearchDiseases.v_DiseasesCode;
					this.txtMaBenhChinh.Focus();
					this.txtMaBenhChinh.SelectAll();
				}
			}
			catch (Exception ex)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg(ex.ToString());
				}
			}
		}

		// Token: 0x06001292 RID: 4754 RVA: 0x00246540 File Offset: 0x00244740
		private void cmdPrint_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x06001293 RID: 4755 RVA: 0x00246543 File Offset: 0x00244743
		private void cmdChuyen_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x04001F03 RID: 7939
		private bool AllowTextChanged = false;

		// Token: 0x04001F04 RID: 7940
		private KcbPhieuchuyenvien objPhieuchuyenvien = null;

		// Token: 0x04001F05 RID: 7941
		private KcbLuotkham objLuotkham = null;

		// Token: 0x04001F06 RID: 7942
		private action m_enAct = action.Insert;

		// Token: 0x04001F07 RID: 7943
		public byte noitru = 0;

		// Token: 0x04001F08 RID: 7944
		private DataTable dt_ICD = new DataTable();

		// Token: 0x04001F09 RID: 7945
		private readonly KCB_THAMKHAM _KCB_THAMKHAM = new KCB_THAMKHAM();

		// Token: 0x04001F0A RID: 7946
		private bool hasMorethanOne = true;

		// Token: 0x04001F0B RID: 7947
		private bool isLike = true;
	}
}
