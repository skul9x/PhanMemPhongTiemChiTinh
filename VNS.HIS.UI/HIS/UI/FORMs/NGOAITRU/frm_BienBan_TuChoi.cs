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
using Janus.Windows.UI.StatusBar;
using newBus.Ngoaitru;
using SubSonic;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.NGOAITRU
{
	// Token: 0x020000C3 RID: 195
	public partial class frm_BienBan_TuChoi : Form
	{
		// Token: 0x06001038 RID: 4152 RVA: 0x001F5F6C File Offset: 0x001F416C
		public frm_BienBan_TuChoi()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.dtpngaytuchoi.Value = globalVariables.SysDate;
		}

		// Token: 0x06001039 RID: 4153 RVA: 0x001F5FBC File Offset: 0x001F41BC
		private void LaydanhsachbacsiChidinh()
		{
			try
			{
				this.txtBacsi.Init(globalVariables.gv_dtDmucNhanvien, new List<string>
				{
					DmucNhanvien.Columns.IdNhanvien,
					DmucNhanvien.Columns.MaNhanvien,
					DmucNhanvien.Columns.TenNhanvien
				});
				if (globalVariables.gv_intIDNhanvien <= 0)
				{
					this.txtBacsi.SetId(-1);
				}
				else
				{
					this.txtBacsi.SetId(globalVariables.gv_intIDNhanvien);
				}
				if (globalVariables.IsAdmin)
				{
					this.txtBacsi.Enabled = true;
				}
				else
				{
					this.txtBacsi.Enabled = false;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi: " + ex.Message);
			}
		}

		// Token: 0x0600103A RID: 4154 RVA: 0x001F609C File Offset: 0x001F429C
		private KcbBienbanTuchoi CreateKcbBienbanTuchoi()
		{
			KcbBienbanTuchoi kcbBienbanTuchoi = new KcbBienbanTuchoi();
			if (this.action == action.Insert)
			{
				kcbBienbanTuchoi.Id = -1L;
				kcbBienbanTuchoi.MacMaytao = THU_VIEN_CHUNG.GetMACAddress();
				kcbBienbanTuchoi.IpMaytao = THU_VIEN_CHUNG.GetIP4Address();
				kcbBienbanTuchoi.NguoiTao = globalVariables.UserName;
			}
			else
			{
				kcbBienbanTuchoi.MacMaysua = THU_VIEN_CHUNG.GetMACAddress();
				kcbBienbanTuchoi.IpMaysua = THU_VIEN_CHUNG.GetIP4Address();
				kcbBienbanTuchoi.NguoiSua = globalVariables.UserName;
			}
			kcbBienbanTuchoi.MaLuotkham = this.ObjKcbLuotkham.MaLuotkham;
			kcbBienbanTuchoi.IdBenhnhan = this.ObjKcbLuotkham.IdBenhnhan;
			kcbBienbanTuchoi.LydoTuchoi = this.txtlydotuchoi.Text;
			kcbBienbanTuchoi.NguoiGiao = this.txtbengiaomau.Text;
			kcbBienbanTuchoi.NguoiNhan = this.txtbennhanmau.Text;
			kcbBienbanTuchoi.NgayTuchoi = new DateTime?(this.dtpngaytuchoi.Value);
			kcbBienbanTuchoi.IdNhanvien = new int?(Utility.Int32Dbnull(this.txtBacsi.MyID, -1));
			return kcbBienbanTuchoi;
		}

		// Token: 0x0600103B RID: 4155 RVA: 0x001F61B0 File Offset: 0x001F43B0
		private void cmdSave_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.InvaliData())
				{
					KcbBienbanTuchoi objBienbanTuchoi = this.CreateKcbBienbanTuchoi();
					switch (this.action)
					{
					case action.Insert:
					{
						long num = -1L;
						ActionResult actionResult = this._kcbGuimau.Mau_ThemMoiBBTuChoi(objBienbanTuchoi, ref num);
						ActionResult actionResult2 = actionResult;
						if (actionResult2 != ActionResult.Error)
						{
							if (actionResult2 == ActionResult.Success)
							{
								this.txtid.Text = Utility.sDbnull(num);
								this.cmdinphieu.Enabled = true;
							}
						}
						else
						{
							Utility.ShowMsg("Lỗi trong quá trình lưu thông tin");
							this.cmdinphieu.Enabled = true;
						}
						break;
					}
					case action.Update:
					{
						ActionResult actionResult = this._kcbGuimau.Mau_CapnhatBBTuChoi(objBienbanTuchoi);
						ActionResult actionResult2 = actionResult;
						if (actionResult2 != ActionResult.Error)
						{
							if (actionResult2 == ActionResult.Success)
							{
								Utility.ShowMsg("Cập nhập thông tin thành công");
							}
						}
						else
						{
							Utility.ShowMsg("Lỗi trong quá trình cập nhật thông tin");
						}
						break;
					}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x0600103C RID: 4156 RVA: 0x001F62B4 File Offset: 0x001F44B4
		private bool InvaliData()
		{
			bool result;
			if (this.ObjKcbLuotkham == null)
			{
				Utility.ShowMsg("Không tồn tại bệnh nhân", "Thông báo", MessageBoxIcon.Exclamation);
				result = false;
			}
			else if (Utility.sDbnull(this.txtbengiaomau.Text, "") == "")
			{
				Utility.ShowMsg("Không được để trống bên giao mẫu", "Thông báo", MessageBoxIcon.Exclamation);
				this.txtbengiaomau.Focus();
				result = false;
			}
			else if (Utility.sDbnull(this.txtbennhanmau.Text, "") == "")
			{
				Utility.ShowMsg("Không được để trống bên nhận mẫu", "Thông báo", MessageBoxIcon.Exclamation);
				this.txtbennhanmau.Focus();
				result = false;
			}
			else if (Utility.sDbnull(this.txtlydotuchoi.Text, "") == "")
			{
				Utility.ShowMsg("Không được để trống lý do từ chối mẫu", "Thông báo", MessageBoxIcon.Exclamation);
				this.txtbennhanmau.Focus();
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x0600103D RID: 4157 RVA: 0x001F63D0 File Offset: 0x001F45D0
		private void frm_BienBan_TuChoi_Load(object sender, EventArgs e)
		{
			this.LaydanhsachbacsiChidinh();
			if (this.ObjKcbLuotkham != null)
			{
				KcbDanhsachBenhnhan kcbDanhsachBenhnhan = ReadOnlyRecord<KcbDanhsachBenhnhan>.FetchByID(this.ObjKcbLuotkham.IdBenhnhan);
				if (kcbDanhsachBenhnhan != null)
				{
					KcbBienbanTuchoi kcbBienbanTuchoi = new Select().From(KcbBienbanTuchoi.Schema).Where(KcbBienbanTuchoi.Columns.MaLuotkham).IsEqualTo(this.ObjKcbLuotkham.MaLuotkham).And(KcbBienbanTuchoi.Columns.IdBenhnhan).IsEqualTo(this.ObjKcbLuotkham.IdBenhnhan).ExecuteSingle<KcbBienbanTuchoi>();
					if (kcbBienbanTuchoi != null)
					{
						this.txtid.Text = Utility.sDbnull(kcbBienbanTuchoi.Id);
						this.txtbengiaomau._Text = Utility.sDbnull(kcbBienbanTuchoi.NguoiGiao, "");
						this.txtbennhanmau._Text = Utility.sDbnull(kcbBienbanTuchoi.NguoiNhan, "");
						this.txtlydotuchoi._Text = Utility.sDbnull(kcbBienbanTuchoi.LydoTuchoi, "");
						this.dtpngaytuchoi.Value = Convert.ToDateTime(kcbBienbanTuchoi.NgayTuchoi);
						this.txtBacsi.SetId(kcbBienbanTuchoi.IdNhanvien);
					}
					else
					{
						this.txtid.Text = Utility.sDbnull(-1);
						this.txtbengiaomau._Text = Utility.sDbnull(kcbDanhsachBenhnhan.TenBenhnhan);
						this.txtbennhanmau._Text = globalVariables.gv_strTenNhanvien;
						this.txtlydotuchoi._Text = "";
						this.dtpngaytuchoi.Value = globalVariables.SysDate;
						this.txtBacsi.SetId(globalVariables.gv_intIDNhanvien);
					}
				}
			}
		}

		// Token: 0x0600103E RID: 4158 RVA: 0x001F6590 File Offset: 0x001F4790
		private void cmdinphieu_Click(object sender, EventArgs e)
		{
			try
			{
				if (Utility.Int64Dbnull(this.txtid.Text, -1) <= 0L)
				{
					Utility.ShowMsg("Không tồn tại dữ liệu để in");
				}
				else
				{
					DataTable dataTable = SPs.MauInbienbanTuchoi(new long?(Utility.Int64Dbnull(this.txtid.Text, -1)), this.ObjKcbLuotkham.MaLuotkham, new long?(this.ObjKcbLuotkham.IdBenhnhan)).GetDataSet().Tables[0];
					THU_VIEN_CHUNG.CreateXML(dataTable, "mau_bienban_tuchoi_A4.XML");
					if (dataTable.Rows.Count <= 0)
					{
						Utility.ShowMsg("Không có dữ liệu để in", "Thông báo", MessageBoxIcon.Exclamation);
					}
					else
					{
						this._kcbGuimau.Mau_InBienBanTuChoi(dataTable, "BIÊN BẢN TỪ CHỐI MẪU XÉT NGHIỆM", "A4");
						new Update(KcbBienbanTuchoi.Schema).Set(KcbBienbanTuchoi.Columns.DaIn).EqualTo(1).Set(KcbBienbanTuchoi.Columns.NguoiIn).EqualTo(globalVariables.UserName).Where(KcbBienbanTuchoi.Columns.Id).IsEqualTo(Utility.Int64Dbnull(this.txtid.Text, -1)).Execute();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x04001B7B RID: 7035
		public KcbLuotkham ObjKcbLuotkham;

		// Token: 0x04001B7C RID: 7036
		private action action = action.Insert;

		// Token: 0x04001B7D RID: 7037
		private KCB_GUIMAU _kcbGuimau = new KCB_GUIMAU();
	}
}
