using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using SubSonic;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.Libs;

namespace VNS.HIS.UI.HOADONDO
{
	// Token: 0x020000BA RID: 186
	public partial class frm_AllocateRedInvoice : Form
	{
		// Token: 0x06000F7F RID: 3967 RVA: 0x001E2DE3 File Offset: 0x001E0FE3
		public frm_AllocateRedInvoice()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
		}

		// Token: 0x06000F80 RID: 3968 RVA: 0x001E2E90 File Offset: 0x001E1090
		private void AutocompleteKieuKham()
		{
			DataTable dataTable = new DataTable();
			try
			{
				dataTable = new Select(new string[]
				{
					SysUser.Columns.PkSuid,
					string.Format("({0} + isnull(' - ' + {1},'')) as Staff_Name", SysUser.Columns.PkSuid, SysUser.Columns.SFullName)
				}).From(SysUser.Schema).ExecuteDataSet().Tables[0];
				if (dataTable != null)
				{
					if (!dataTable.Columns.Contains("ShortCut"))
					{
						dataTable.Columns.Add(new DataColumn("ShortCut", typeof(string)));
					}
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string text = dataRow["Staff_Name"].ToString().Trim() + " " + Utility.Bodau(dataRow["Staff_Name"].ToString().Trim());
						string text2 = dataRow[SysUser.Columns.PkSuid].ToString().Trim();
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
				}
			}
			catch
			{
			}
			finally
			{
				List<string> autoCompleteList = new List<string>();
				EnumerableRowCollection<string> source = from p in dataTable.AsEnumerable()
				select string.Concat(new string[]
				{
					p[SysUser.Columns.PkSuid].ToString(),
					"#",
					p[SysUser.Columns.PkSuid].ToString(),
					"@",
					p["Staff_Name"].ToString(),
					"@",
					p.Field("shortcut").ToString()
				});
				autoCompleteList = source.ToList<string>();
				this.txtNhanvien.AutoCompleteList = autoCompleteList;
				this.txtNhanvien.TextAlign = HorizontalAlignment.Center;
				this.txtNhanvien.CaseSensitive = false;
				this.txtNhanvien.MinTypedCharacters = 1;
			}
		}

		// Token: 0x06000F81 RID: 3969 RVA: 0x001E3194 File Offset: 0x001E1394
		private void frm_AddRedInvoice_Load(object sender, EventArgs e)
		{
			try
			{
				this.LoadSerieDauCuoi();
				this.LoadTrangThai();
				this.AutocompleteKieuKham();
				if (this.id_capphat > 0)
				{
					this.LoadInvoice();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06000F82 RID: 3970 RVA: 0x001E31F4 File Offset: 0x001E13F4
		private void LoadSerieDauCuoi()
		{
			this.objHoaDon = new Select().From(HoadonMau.Schema).Where(HoadonMau.Columns.IdHoadonMau).IsEqualTo(this.HDON_MAU_ID).ExecuteSingle<HoadonMau>();
			this.txtMau_HD.Text = this.objHoaDon.MauHoadon;
			this.txtKi_Hieu.Text = this.objHoaDon.KiHieu;
			this.txtSoQuyen.Text = this.objHoaDon.MaQuyen;
			this.lblSerieDau.Text = string.Format("({0})", this.objHoaDon.SerieDau);
			this.txtSerie_Dau.MaxLength = this.lblSerieDau.Text.Length - 2;
			this.lblSerieCuoi.Text = string.Format("({0})", this.objHoaDon.SerieCuoi);
			this.txtSerie_Cuoi.MaxLength = this.lblSerieCuoi.Text.Length - 2;
			this.txtSerie_HienTai.MaxLength = this.lblSerieCuoi.Text.Length - 2;
		}

		// Token: 0x06000F83 RID: 3971 RVA: 0x001E3318 File Offset: 0x001E1518
		private void LoadTrangThai()
		{
			DataTable data = new Select(new string[]
			{
				"*"
			}).From(HoadonTrangthai.Schema).Where(HoadonTrangthai.Columns.MessageType).IsEqualTo("CapPhatHD").OrderAsc(new string[]
			{
				HoadonTrangthai.Columns.MessageOrder
			}).ExecuteDataSet().Tables[0];
			DataBinding.BindData(this.cboTrang_Thai, data, "Message_ID", "Message_Name");
			this.cboTrang_Thai.SelectedIndex = 0;
		}

		// Token: 0x06000F84 RID: 3972 RVA: 0x001E33A4 File Offset: 0x001E15A4
		private void LoadInvoice()
		{
			this.objCapPhat = new Select().From(HoadonCapphat.Schema).Where(HoadonCapphat.Columns.IdCapphat).IsEqualTo(this.id_capphat).ExecuteSingle<HoadonCapphat>();
			this.txtSerie_Dau.Text = this.objCapPhat.SerieDau;
			this.txtSerie_Cuoi.Text = this.objCapPhat.SerieCuoi;
			this.txtSoQuyen.Text = this.objHoaDon.MaQuyen;
			this.txtSerie_HienTai.Text = this.objCapPhat.SerieHientai;
			this.cboTrang_Thai.SelectedIndex = Utility.Int32Dbnull(this.objCapPhat.TrangThai);
			this.txtNhanvien.SetCode(this.objCapPhat.MaNhanvien);
			this.currentDr = Utility.GetDataRow(this.dtCapPhat, new string[]
			{
				HoadonCapphat.Columns.IdCapphat
			}, new object[]
			{
				this.id_capphat
			});
		}

		// Token: 0x06000F85 RID: 3973 RVA: 0x001E34B4 File Offset: 0x001E16B4
		private void cmdGhi_Click(object sender, EventArgs e)
		{
			if (this.ValidObj())
			{
				try
				{
					if (this.id_capphat <= 0)
					{
						HoadonCapphat hoadonCapphat = new HoadonCapphat();
						hoadonCapphat.IdHoadonMau = (long)this.HDON_MAU_ID;
						hoadonCapphat.MauHoadon = this.txtMau_HD.Text;
						hoadonCapphat.KiHieu = this.txtKi_Hieu.Text;
						hoadonCapphat.MaQuyen = this.txtSoQuyen.Text;
						hoadonCapphat.MaNhanvien = this.txtNhanvien.MyCode;
						hoadonCapphat.SerieDau = this.txtSerie_Dau.Text;
						hoadonCapphat.SerieCuoi = this.txtSerie_Cuoi.Text;
						hoadonCapphat.SerieHientai = this.txtSerie_HienTai.Text;
						hoadonCapphat.NgayCapphat = globalVariables.SysDate;
						hoadonCapphat.TrangThai = 0;
						hoadonCapphat.IsNew = true;
						hoadonCapphat.Save();
						this.id_capphat = Utility.Int32Dbnull(hoadonCapphat.IdCapphat);
						new Update(HoadonMau.Schema).Set(HoadonMau.Columns.TrangThai).EqualTo(1).Where(HoadonMau.Columns.IdHoadonMau).IsEqualTo(this.HDON_MAU_ID).Execute();
						DataRow row = this.dtCapPhat.NewRow();
						this.ProcessData(ref row);
						this.dtCapPhat.Rows.InsertAt(row, 0);
						this.dtCapPhat.AcceptChanges();
					}
					else
					{
						int num = Utility.Int32Dbnull(HoadonLog.CreateQuery().WHERE(HoadonLog.Columns.IdCapphat, this.objCapPhat.IdCapphat).GetMin(HoadonLog.Columns.Serie), 0);
						int num2 = Utility.Int32Dbnull(HoadonLog.CreateQuery().WHERE(HoadonLog.Columns.IdCapphat, this.objCapPhat.IdCapphat).GetMax(HoadonLog.Columns.Serie), 0);
						if (Utility.Int32Dbnull(this.txtSerie_Dau.Text) > num && num > 0)
						{
							Utility.ShowMsg(string.Concat(new object[]
							{
								"Đã có hóa đơn seri ",
								num,
								" đc in nhỏ hơn số Seri đầu : ",
								this.txtSerie_Dau.Text
							}));
							this.txtSerie_Dau.Focus();
							return;
						}
						if (Utility.Int32Dbnull(this.txtSerie_Cuoi.Text) < num2 && num2 > 0)
						{
							Utility.ShowMsg(string.Concat(new object[]
							{
								"Đã có hóa đơn seri ",
								num2,
								" đc in lớn hơn số Seri cuối : ",
								this.txtSerie_Dau.Text
							}));
							this.txtSerie_Cuoi.Focus();
							return;
						}
						this.objCapPhat.MaNhanvien = this.txtNhanvien.MyCode;
						this.objCapPhat.SerieDau = this.txtSerie_Dau.Text;
						this.objCapPhat.SerieCuoi = this.txtSerie_Cuoi.Text;
						this.objCapPhat.IsNew = false;
						this.objCapPhat.Save();
						this.ProcessData(ref this.currentDr);
						this.currentDr.AcceptChanges();
					}
					this.cmdThoat.PerformClick();
				}
				catch (Exception ex)
				{
					Utility.ShowMsg(ex.Message);
				}
			}
		}

		// Token: 0x06000F86 RID: 3974 RVA: 0x001E383C File Offset: 0x001E1A3C
		private void ProcessData(ref DataRow dr)
		{
			dr[HoadonCapphat.Columns.IdCapphat] = this.id_capphat;
			dr[HoadonCapphat.Columns.MaNhanvien] = this.txtNhanvien.MyCode;
			dr["TEN_NVIEN"] = this.txtNhanvien.Text;
			dr[HoadonCapphat.Columns.MauHoadon] = this.txtMau_HD.Text;
			dr[HoadonCapphat.Columns.KiHieu] = this.txtKi_Hieu.Text;
			dr[HoadonCapphat.Columns.MaQuyen] = this.txtSoQuyen.Text;
			dr[HoadonCapphat.Columns.SerieDau] = this.txtSerie_Dau.Text;
			dr[HoadonCapphat.Columns.SerieCuoi] = this.txtSerie_Cuoi.Text;
			dr[HoadonCapphat.Columns.SerieHientai] = this.txtSerie_HienTai.Text;
			dr[HoadonCapphat.Columns.TrangThai] = this.cboTrang_Thai.SelectedIndex;
			dr["TRANG_THAI_Message"] = this.cboTrang_Thai.Text;
		}

		// Token: 0x06000F87 RID: 3975 RVA: 0x001E3958 File Offset: 0x001E1B58
		private bool ValidObj()
		{
			try
			{
				if (string.IsNullOrEmpty(this.txtMau_HD.Text) | string.IsNullOrEmpty(this.txtKi_Hieu.Text))
				{
					Utility.ShowMsg("Mã hóa đơn và kí hiệu hóa đơn không được để trống");
					return false;
				}
				if (string.IsNullOrEmpty(this.txtSerie_Dau.Text) | string.IsNullOrEmpty(this.txtSerie_Cuoi.Text))
				{
					Utility.ShowMsg("Số serie hóa đơn không được để trống");
					return false;
				}
				if (this.txtSerie_Dau.Text.Length != this.txtSerie_Cuoi.Text.Length | this.txtSerie_Dau.Text.Length != this.objHoaDon.SerieDau.Length)
				{
					Utility.ShowMsg("Số ký tự của serie đầu và serie cuối không đúng");
					return false;
				}
				if (string.Compare(this.txtSerie_Dau.Text, this.txtSerie_Cuoi.Text, StringComparison.InvariantCulture) > 0)
				{
					Utility.ShowMsg("Serie đầu phải nhỏ hơn serie cuối");
					return false;
				}
				if (string.Compare(this.objHoaDon.SerieDau, this.txtSerie_Dau.Text, StringComparison.InvariantCulture) > 0 | string.Compare(this.txtSerie_Cuoi.Text, this.objHoaDon.SerieCuoi, StringComparison.InvariantCulture) > 0)
				{
					Utility.ShowMsg(string.Format("Serie đầu hoặc cuối cần được nhập trong khoảng {0} đến {1}", this.lblSerieDau.Text, this.txtSerie_Cuoi.Text));
					return false;
				}
				foreach (DataRow dataRow in this.dtCapPhat.Select(HoadonCapphat.Columns.IdHoadonMau + " = " + this.HDON_MAU_ID))
				{
					if (this.id_capphat <= 0 || (this.id_capphat > 0 && this.id_capphat != Utility.Int32Dbnull(dataRow[HoadonCapphat.Columns.IdCapphat])))
					{
						int num = Utility.Int32Dbnull(dataRow[HoadonCapphat.Columns.SerieDau]);
						int num2 = Utility.Int32Dbnull(dataRow[HoadonCapphat.Columns.SerieCuoi]);
						if ((Utility.Int32Dbnull(this.txtSerie_Dau.Text) >= num & Utility.Int32Dbnull(this.txtSerie_Dau.Text) <= num2) || (Utility.Int32Dbnull(this.txtSerie_Cuoi.Text) >= num & Utility.Int32Dbnull(this.txtSerie_Cuoi.Text) <= num2) || (Utility.Int32Dbnull(this.txtSerie_Dau.Text) <= num & Utility.Int32Dbnull(this.txtSerie_Cuoi.Text) >= num2))
						{
							Utility.ShowMsg(string.Format("Đã có serie trong khoảng ({0} - {1}) được cấp phát", this.txtSerie_Dau.Text, this.txtSerie_Cuoi.Text));
							return false;
						}
					}
				}
			}
			catch (Exception)
			{
				return false;
			}
			return true;
		}

		// Token: 0x06000F88 RID: 3976 RVA: 0x001E3C94 File Offset: 0x001E1E94
		private void frm_AddRedInvoice_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				if (e.KeyCode == Keys.Return)
				{
					SendKeys.Send("{TAB}");
				}
				else if (e.Control && e.KeyCode == Keys.S)
				{
					this.cmdGhi_Click(this.cmdGhi, new EventArgs());
				}
				else if (e.Control && e.KeyCode == Keys.Escape)
				{
					this.cmdThoat_Click(this.cmdThoat, new EventArgs());
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06000F89 RID: 3977 RVA: 0x001E3D4C File Offset: 0x001E1F4C
		private void cmdThoat_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000F8A RID: 3978 RVA: 0x001E3D56 File Offset: 0x001E1F56
		private void txtSerie_Dau_KeyPress(object sender, KeyPressEventArgs e)
		{
			Utility.OnlyDigit(e);
		}

		// Token: 0x06000F8B RID: 3979 RVA: 0x001E3D60 File Offset: 0x001E1F60
		private void txtSerie_Cuoi_KeyPress(object sender, KeyPressEventArgs e)
		{
			Utility.OnlyDigit(e);
		}

		// Token: 0x04001A1B RID: 6683
		public DataTable dtCapPhat;

		// Token: 0x04001A1C RID: 6684
		public int HDON_MAU_ID;

		// Token: 0x04001A1D RID: 6685
		public int id_capphat = -1;

		// Token: 0x04001A1E RID: 6686
		private DataRow currentDr;

		// Token: 0x04001A1F RID: 6687
		private HoadonCapphat objCapPhat;

		// Token: 0x04001A20 RID: 6688
		private HoadonMau objHoaDon;
	}
}
