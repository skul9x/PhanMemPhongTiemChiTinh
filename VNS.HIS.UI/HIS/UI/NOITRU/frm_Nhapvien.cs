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
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.Baocao;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.UI.NOITRU
{
	// Token: 0x020000E6 RID: 230
	public partial class frm_Nhapvien : Form
	{
		// Token: 0x06001616 RID: 5654 RVA: 0x002BC860 File Offset: 0x002BAA60
		public frm_Nhapvien()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.txtGhiChu.LostFocus += this.txtGhiChu_LostFocus;
			base.KeyDown += this.frm_Nhapvien_KeyDown;
			this.dtNgayNhapVien.Value = globalVariables.SysDate;
			this.chkThoatngaysaukhinhapvien.CheckedChanged += this.chkThoatngaysaukhinhapvien_CheckedChanged;
			if (globalVariables.gv_TuSinhSo_BA)
			{
				this.cmdTuSinh.Enabled = false;
				this.txtSoBenhAn.ReadOnly = true;
			}
		}

		// Token: 0x06001617 RID: 5655 RVA: 0x002BC90E File Offset: 0x002BAB0E
		private void chkThoatngaysaukhinhapvien_CheckedChanged(object sender, EventArgs e)
		{
			PropertyLib._NoitruProperties.ThoatNgaysaukhiNhapvienthanhcong = this.chkThoatngaysaukhinhapvien.Checked;
			PropertyLib.SaveProperty(PropertyLib._NoitruProperties);
		}

		// Token: 0x06001618 RID: 5656 RVA: 0x002BC934 File Offset: 0x002BAB34
		private void frm_Nhapvien_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				SendKeys.Send("{TAB}");
			}
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit_Click(this.cmdExit, new EventArgs());
			}
			if (e.Control && e.KeyCode == Keys.S)
			{
				this.cmdAccept_Click(this.cmdAccept, new EventArgs());
			}
			if (e.Control && e.KeyCode == Keys.D)
			{
				this.cmdHUY_VAO_VIEN_Click(this.cmdHUY_VAO_VIEN, new EventArgs());
			}
		}

		// Token: 0x06001619 RID: 5657 RVA: 0x002BC9DF File Offset: 0x002BABDF
		private void txtGhiChu_LostFocus(object sender, EventArgs e)
		{
		}

		// Token: 0x0600161A RID: 5658 RVA: 0x002BC9E2 File Offset: 0x002BABE2
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x0600161B RID: 5659 RVA: 0x002BC9EC File Offset: 0x002BABEC
		private void cmdPHIEU_VAOVIEN_Click(object sender, EventArgs e)
		{
			this.IN_PHIEU_KHAM_VAO_VIEN();
		}

		// Token: 0x0600161C RID: 5660 RVA: 0x002BC9F6 File Offset: 0x002BABF6
		private void cmdTuSinh_Click(object sender, EventArgs e)
		{
			this.txtSoBenhAn.Text = Utility.sDbnull(THU_VIEN_CHUNG.LaySoBenhAn());
		}

		// Token: 0x0600161D RID: 5661 RVA: 0x002BCA10 File Offset: 0x002BAC10
		private void getData()
		{
			this.objLuotkham = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(this.objLuotkham.MaLuotkham).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(this.objLuotkham.IdBenhnhan).ExecuteSingle<KcbLuotkham>();
			if (this.objLuotkham != null)
			{
				this.txtKhoanoitru.SetId(this.objLuotkham.IdKhoanoitru);
				if (!string.IsNullOrEmpty(this.objLuotkham.NgayNhapvien.ToString()))
				{
					this.dtNgayNhapVien.Value = Convert.ToDateTime(this.objLuotkham.NgayNhapvien);
				}
				else
				{
					this.dtNgayNhapVien.Value = globalVariables.SysDate;
				}
				this.txtGhiChu.Text = Utility.sDbnull(this.objLuotkham.MotaNhapvien);
				this.txtSoBenhAn.Text = (string.IsNullOrEmpty(Utility.sDbnull(this.objLuotkham.SoBenhAn, "")) ? THU_VIEN_CHUNG.LaySoBenhAn() : Utility.sDbnull(this.objLuotkham.SoBenhAn, ""));
			}
			else
			{
				Utility.SetMsg(this.lblMsg, "Chưa chọn bệnh nhân để nhập viện", true);
			}
		}

		// Token: 0x0600161E RID: 5662 RVA: 0x002BCB70 File Offset: 0x002BAD70
		private void ModifyCommand()
		{
			try
			{
				this.cmdPHIEU_VAOVIEN.Enabled = (Utility.Int32Dbnull(this.objLuotkham.TrangthaiNoitru, -1) > 0);
				this.cmdHUY_VAO_VIEN.Enabled = (Utility.Int32Dbnull(this.objLuotkham.TrangthaiNoitru, -1) >= 1);
				this.cmdAccept.Tag = ((this.objLuotkham.TrangthaiNoitru == 0) ? "0" : "1");
				this.cmdAccept.Text = ((this.objLuotkham.TrangthaiNoitru == 0) ? "Nhập viện" : "Cập nhật");
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x0600161F RID: 5663 RVA: 0x002BCC3C File Offset: 0x002BAE3C
		private bool InValiHuyVaoVien()
		{
			Utility.SetMsg(this.lblMsg, "", false);
			KcbLuotkham kcbLuotkham = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(this.objLuotkham.MaLuotkham).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(this.objLuotkham.IdBenhnhan).ExecuteSingle<KcbLuotkham>();
			bool result;
			if (kcbLuotkham != null && kcbLuotkham.TrangthaiNoitru <= 0)
			{
				Utility.SetMsg(this.lblMsg, "Bệnh nhân phải là bệnh nhân nội trú,Bạn mới có thể thực hiện việc hủy nội trú", true);
				result = false;
			}
			else if (kcbLuotkham != null && kcbLuotkham.TrangthaiNoitru > 1)
			{
				Utility.SetMsg(this.lblMsg, "Bệnh nhân đã có dữ liệu nội trú nên không thể hủy nhập viện được. Mời bạn kiểm tra lại", true);
				result = false;
			}
			else
			{
				NoitruPhanbuonggiuongCollection noitruPhanbuonggiuongCollection = new Select().From(NoitruPhanbuonggiuong.Schema).Where(NoitruPhanbuonggiuong.Columns.NoiTru).IsEqualTo(1).And(NoitruPhanbuonggiuong.Columns.MaLuotkham).IsEqualTo(this.objLuotkham.MaLuotkham).ExecuteAsCollection<NoitruPhanbuonggiuongCollection>();
				if (noitruPhanbuonggiuongCollection != null && noitruPhanbuonggiuongCollection.Count > 1)
				{
					Utility.SetMsg(this.lblMsg, "Bệnh nhân đã chuyển khoa hoặc chuyển giường nên bạn không thể hủy thông tin nhập viện", true);
					result = false;
				}
				else if (noitruPhanbuonggiuongCollection != null && noitruPhanbuonggiuongCollection.Count == 1 && Utility.Int32Dbnull(noitruPhanbuonggiuongCollection[0].IdBuong, -1) > 0)
				{
					Utility.ShowMsg("Bệnh nhân đã phân buồng giường nên bạn không thể hủy thông tin nhập viện ", "Thông báo", MessageBoxIcon.Exclamation);
					result = false;
				}
				else
				{
					NoitruTamung noitruTamung = new Select().From(NoitruTamung.Schema).Where(NoitruTamung.Columns.MaLuotkham).IsEqualTo(this.objLuotkham.MaLuotkham).And(NoitruTamung.Columns.IdBenhnhan).IsEqualTo(this.objLuotkham.IdBenhnhan).ExecuteSingle<NoitruTamung>();
					if (noitruTamung != null)
					{
						Utility.SetMsg(this.lblMsg, "Bệnh nhân này đã đóng tiền tạm ứng , Bạn không thể hủy nhập viện", true);
						result = false;
					}
					else
					{
						result = true;
					}
				}
			}
			return result;
		}

		// Token: 0x06001620 RID: 5664 RVA: 0x002BCE48 File Offset: 0x002BB048
		private void cmdHUY_VAO_VIEN_Click(object sender, EventArgs e)
		{
			try
			{
				Utility.SetMsg(this.lblMsg, "", false);
				if (this.InValiHuyVaoVien())
				{
					if (Utility.AcceptQuestion("Bạn có muốn thực hiện việc hủy nhập viện cho bệnh nhân nội trú không,\n Nếu hủy thì bệnh nhân sẽ trở lại ngoại trú,Thông tin gói dịch vụ nội trú sẽ bị xóa theo ?", "Thông báo", true))
					{
						if (this.objLuotkham != null)
						{
							ActionResult actionResult = new noitru_nhapvien().Huynhapvien(this.objLuotkham);
							ActionResult actionResult2 = actionResult;
							if (actionResult2 != ActionResult.Error)
							{
								if (actionResult2 == ActionResult.Success)
								{
									this.objLuotkham.TrangthaiNoitru = 0;
									this.objLuotkham.SoBenhAn = string.Empty;
									this.objLuotkham.NgayNhapvien = null;
									this.objLuotkham.IdKhoanoitru = new short?(-1);
									this.objLuotkham.MotaNhapvien = "";
									this.objLuotkham.IdNhapvien = new long?(-1L);
									this.objLuotkham.Noitru = new byte?(0);
									this.txtSoBenhAn.Clear();
									new Update(KcbDangkyKcb.Schema).Set(KcbDangkyKcb.Columns.IdBacsikham).EqualTo(null).Set(KcbDangkyKcb.Columns.TrangThai).EqualTo(0).Where(KcbDangkyKcb.Columns.IdKham).IsEqualTo(this.id_kham).Execute();
									this.ModifyCommand();
									Utility.SetMsg(this.lblMsg, "Bạn hủy nội trú cho bệnh nhân thành công", false);
								}
							}
							else
							{
								Utility.SetMsg(this.lblMsg, "Lỗi trong quá trình hủy nội trú cho bệnh nhân", true);
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
			finally
			{
				this.ModifyCommand();
			}
		}

		// Token: 0x06001621 RID: 5665 RVA: 0x002BD0AC File Offset: 0x002BB2AC
		private void AutocompleteKhoanoitru()
		{
			DataTable dataTable = THU_VIEN_CHUNG.Laydanhmuckhoa("NOI", 0);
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
						string text = dataRow[DmucKhoaphong.Columns.TenKhoaphong].ToString().Trim() + " " + Utility.Bodau(dataRow[DmucKhoaphong.Columns.TenKhoaphong].ToString().Trim());
						string text2 = dataRow[DmucKhoaphong.Columns.MaKhoaphong].ToString().Trim();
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
						p[DmucKhoaphong.Columns.IdKhoaphong].ToString(),
						"#",
						p[DmucKhoaphong.Columns.MaKhoaphong].ToString(),
						"@",
						p[DmucKhoaphong.Columns.TenKhoaphong].ToString(),
						"@",
						p["shortcut"].ToString()
					});
					autoCompleteList = source.ToList<string>();
					this.txtKhoanoitru.AutoCompleteList = autoCompleteList;
					this.txtKhoanoitru.TextAlign = HorizontalAlignment.Left;
					this.txtKhoanoitru.CaseSensitive = false;
					this.txtKhoanoitru.MinTypedCharacters = 1;
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06001622 RID: 5666 RVA: 0x002BD354 File Offset: 0x002BB554
		private void frm_Nhapvien_Load(object sender, EventArgs e)
		{
			this.AutocompleteKhoanoitru();
			this.getData();
			this.ModifyCommand();
			this.chkInNgaySauKhiNhapVien.Checked = PropertyLib._NoitruProperties.InphieuNhapvienNgaysaukhiNhapvien;
			this.chkThoatngaysaukhinhapvien.Checked = PropertyLib._NoitruProperties.ThoatNgaysaukhiNhapvienthanhcong;
			this.txtKhoanoitru.Focus();
		}

		// Token: 0x06001623 RID: 5667 RVA: 0x002BD3B0 File Offset: 0x002BB5B0
		private NoitruPhanbuonggiuong TaoBuonggiuong()
		{
			return new NoitruPhanbuonggiuong
			{
				MaLuotkham = Utility.sDbnull(this.objLuotkham.MaLuotkham),
				IdBenhnhan = (long)Utility.Int32Dbnull(this.objLuotkham.IdBenhnhan, -1),
				IdKhoanoitru = Utility.Int16Dbnull(this.txtKhoanoitru.MyID, -1),
				NgayTao = globalVariables.SysDate,
				NgayVaokhoa = this.dtNgayNhapVien.Value,
				IdKham = new int?(this.id_kham),
				NguoiTao = globalVariables.UserName,
				IdBacsiChidinh = new short?(globalVariables.gv_intIDNhanvien),
				NoiTru = new int?(1),
				TrangthaiThanhtoan = new int?(0),
				TrangThai = 0,
				DuyetBhyt = new int?(0),
				CachtinhSoluong = new byte?(0),
				SoluongGio = new int?(0)
			};
		}

		// Token: 0x06001624 RID: 5668 RVA: 0x002BD4B8 File Offset: 0x002BB6B8
		private bool IsValidData()
		{
			Utility.SetMsg(this.lblMsg, "", false);
			Utility.ResetMessageError(this.errorProvider1);
			bool result;
			if (Utility.Int32Dbnull(this.txtKhoanoitru.MyID, -1) == -1)
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải chọn khoa nội trú", true);
				this.txtKhoanoitru.Focus();
				result = false;
			}
			else
			{
				NoitruPhanbuonggiuongCollection noitruPhanbuonggiuongCollection = new Select().From(NoitruPhanbuonggiuong.Schema).Where(NoitruPhanbuonggiuong.Columns.NoiTru).IsEqualTo(1).And(NoitruPhanbuonggiuong.Columns.MaLuotkham).IsEqualTo(this.objLuotkham.MaLuotkham).ExecuteAsCollection<NoitruPhanbuonggiuongCollection>();
				if (noitruPhanbuonggiuongCollection != null && noitruPhanbuonggiuongCollection.Count > 1)
				{
					Utility.SetMsg(this.lblMsg, "Bệnh nhân đã chuyển khoa hoặc chuyển giường nên bạn không thể cập nhật lại thông tin nhập viện", true);
					result = false;
				}
				else
				{
					SqlQuery sqlQuery = new Select().From(NoitruPhieudieutri.Schema).Where(NoitruPhieudieutri.Columns.MaLuotkham).IsEqualTo(this.objLuotkham.MaLuotkham);
					if (sqlQuery.GetRecordCount() > 0)
					{
						Utility.SetMsg(this.lblMsg, "Bệnh nhân đã có phiếu điều trị nên bạn không thể cập nhật lại thông tin nhập viện", true);
						result = false;
					}
					else if (noitruPhanbuonggiuongCollection != null && noitruPhanbuonggiuongCollection.Count == 1 && Utility.Int32Dbnull(noitruPhanbuonggiuongCollection[0].IdBuong, -1) > 0)
					{
						Utility.ShowMsg("Bệnh nhân đã phân buồng giường nên bạn không thể cập nhật lại thông tin nhập viện", "Thông báo", MessageBoxIcon.Exclamation);
						result = false;
					}
					else
					{
						this.objLuotkham = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(this.objLuotkham.MaLuotkham).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(this.objLuotkham.IdBenhnhan).ExecuteSingle<KcbLuotkham>();
						if (this.objLuotkham != null && this.objLuotkham.TrangthaiNoitru > 1)
						{
							Utility.SetMsg(this.lblMsg, "Bệnh nhân đã có dữ liệu nội trú nên bạn không thể cập nhật lại thông tin nhập viện. Mời bạn kiểm tra lại ", true);
							result = false;
						}
						else
						{
							result = true;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06001625 RID: 5669 RVA: 0x002BD6D4 File Offset: 0x002BB8D4
		private void cmdAccept_Click(object sender, EventArgs e)
		{
			try
			{
				Utility.SetMsg(this.lblMsg, "", false);
				if (this.IsValidData())
				{
					this.objLuotkham.SoBenhAn = Utility.sDbnull(this.txtSoBenhAn.Text);
					this.objLuotkham.MotaNhapvien = Utility.DoTrim(this.txtGhiChu.Text);
					switch (new noitru_nhapvien().Nhapvien(this.TaoBuonggiuong(), this.objLuotkham, null))
					{
					case ActionResult.Error:
						Utility.SetMsg(this.lblMsg, "Lỗi trong quá trình nhập viện ", true);
						break;
					case ActionResult.ExistedRecord:
						Utility.SetMsg(this.lblMsg, "Bệnh nhân đã thanh toán, Mời bạn xem lại ", true);
						break;
					case ActionResult.Success:
						this.txtSoBenhAn.Text = Utility.sDbnull(this.objLuotkham.SoBenhAn, "");
						this.objLuotkham.IdKhoanoitru = new short?(Utility.Int16Dbnull(this.txtKhoanoitru.MyID, -1));
						this.objLuotkham.TrangthaiNoitru = 1;
						this.objLuotkham.SoBenhAn = Utility.sDbnull(this.txtSoBenhAn.Text);
						this.objLuotkham.NgayNhapvien = new DateTime?(this.dtNgayNhapVien.Value);
						this.objLuotkham.MotaNhapvien = Utility.DoTrim(this.txtGhiChu.Text);
						this.b_Cancel = true;
						Utility.SetMsg(this.lblMsg, (Utility.sDbnull(this.cmdAccept.Tag, "0") == "0") ? "Bạn thực hiện nhập viện cho bệnh nhân thành công" : "Bạn thực hiện cập nhật khoa nội trú cho bệnh nhân thành công", false);
						if (this.chkInNgaySauKhiNhapVien.Checked)
						{
							this.IN_PHIEU_KHAM_VAO_VIEN();
						}
						new Update(KcbDangkyKcb.Schema).Set(KcbDangkyKcb.Columns.IdBacsikham).EqualTo(globalVariables.gv_intIDNhanvien).Set(KcbDangkyKcb.Columns.TrangThai).EqualTo(1).Where(KcbDangkyKcb.Columns.IdKham).IsEqualTo(this.id_kham).Execute();
						if (this.chkThoatngaysaukhinhapvien.Checked)
						{
							base.Close();
						}
						break;
					}
				}
			}
			catch (Exception ex)
			{
				Utility.sDbnull("Lỗi:" + ex.Message);
			}
			finally
			{
				this.ModifyCommand();
			}
		}

		// Token: 0x06001626 RID: 5670 RVA: 0x002BDA00 File Offset: 0x002BBC00
		private void IN_PHIEU_KHAM_VAO_VIEN()
		{
			DataTable dataTable = new noitru_nhapvien().NoitruLaythongtinInphieunhapvien(this.objLuotkham.MaLuotkham, new int?(Utility.Int32Dbnull(this.objLuotkham.IdBenhnhan)));
			if (dataTable.Rows.Count <= 0)
			{
				Utility.ShowMsg("Không tìm thấy bản ghi nào\n Mời bạn xem lại", "Thông báo", MessageBoxIcon.Hand);
			}
			else
			{
				SqlQuery sqlQuery = new Select().From(KcbChandoanKetluan.Schema).Where(KcbChandoanKetluan.Columns.MaLuotkham).IsEqualTo(this.objLuotkham.MaLuotkham).And(KcbChandoanKetluan.Columns.IdBenhnhan).IsEqualTo(this.objLuotkham.IdBenhnhan).OrderAsc(new string[]
				{
					KcbChandoanKetluan.Columns.NgayChandoan
				});
				KcbChandoanKetluanCollection kcbChandoanKetluanCollection = sqlQuery.ExecuteAsCollection<KcbChandoanKetluanCollection>();
				string text = "";
				string str = "";
				foreach (KcbChandoanKetluan kcbChandoanKetluan in kcbChandoanKetluanCollection)
				{
					string text2 = "";
					string str2 = "";
					this.GetChanDoan(Utility.sDbnull(kcbChandoanKetluan.MabenhChinh, ""), Utility.sDbnull(kcbChandoanKetluan.MabenhPhu, ""), ref text2, ref str2);
					text += (string.IsNullOrEmpty(kcbChandoanKetluan.Chandoan) ? text2 : Utility.sDbnull(kcbChandoanKetluan.Chandoan));
					str += str2;
				}
				DataSet dataSet = new noitru_nhapvien().KcbLaythongtinthuocKetquaCls(this.objLuotkham.MaLuotkham, new int?(Utility.Int32Dbnull(this.objLuotkham.IdBenhnhan)));
				DataTable source = dataSet.Tables[0];
				DataTable source2 = dataSet.Tables[1];
				string[] value = (from thuoc in source.AsEnumerable()
				let y = Utility.sDbnull(thuoc["ten_thuoc"])
				select y).ToArray<string>();
				string value2 = string.Join(";", value);
				string[] value3 = (from kq in source2.AsEnumerable()
				let y = Utility.sDbnull(kq["ketqua"])
				select y).ToArray<string>();
				string value4 = string.Join("; ", value3);
				DataRow dataRow = dataTable.Rows[0];
				if (dataRow != null)
				{
					dataRow["thuockedon"] = value2;
					dataRow["CHANDOAN_VAOVIEN"] = text;
					dataRow["KETQUA_CLS"] = value4;
				}
				dataTable.AcceptChanges();
				noitru_baocao.Inphieunhapvien(dataTable, "PHIẾU NHẬP VIỆN", globalVariables.SysDate);
			}
		}

		// Token: 0x06001627 RID: 5671 RVA: 0x002BDD1C File Offset: 0x002BBF1C
		private void GetChanDoan(string ICD_chinh, string IDC_Phu, ref string ICD_Name, ref string ICD_Code)
		{
			try
			{
				List<string> paramValue = ICD_chinh.Split(new char[]
				{
					','
				}).ToList<string>();
				DmucBenhCollection dmucBenhCollection = new DmucBenhController().FetchByQuery(DmucBenh.CreateQuery().AddWhere(DmucBenh.MaBenhColumn.ColumnName, Comparison.In, paramValue));
				foreach (DmucBenh dmucBenh in dmucBenhCollection)
				{
					ICD_Name = ICD_Name + dmucBenh.TenBenh + ";";
					ICD_Code = ICD_Code + dmucBenh.MaBenh + ";";
				}
				paramValue = IDC_Phu.Split(new char[]
				{
					','
				}).ToList<string>();
				dmucBenhCollection = new DmucBenhController().FetchByQuery(DmucBenh.CreateQuery().AddWhere(DmucBenh.MaBenhColumn.ColumnName, Comparison.In, paramValue));
				foreach (DmucBenh dmucBenh in dmucBenhCollection)
				{
					ICD_Name = ICD_Name + dmucBenh.TenBenh + ";";
					ICD_Code = ICD_Code + dmucBenh.MaBenh + ";";
				}
				if (ICD_Name.Trim() != "")
				{
					ICD_Name = ICD_Name.Substring(0, ICD_Name.Length - 1);
				}
				if (ICD_Code.Trim() != "")
				{
					ICD_Code = ICD_Code.Substring(0, ICD_Code.Length - 1);
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001628 RID: 5672 RVA: 0x002BDF18 File Offset: 0x002BC118
		private void chkInNgaySauKhiNhapVien_CheckedChanged(object sender, EventArgs e)
		{
			PropertyLib._NoitruProperties.InphieuNhapvienNgaysaukhiNhapvien = this.chkInNgaySauKhiNhapVien.Checked;
			PropertyLib.SaveProperty(PropertyLib._NoitruProperties);
		}

		// Token: 0x04002567 RID: 9575
		public KcbLuotkham objLuotkham;

		// Token: 0x04002568 RID: 9576
		public int id_kham;

		// Token: 0x04002569 RID: 9577
		public bool b_Cancel = false;
	}
}
