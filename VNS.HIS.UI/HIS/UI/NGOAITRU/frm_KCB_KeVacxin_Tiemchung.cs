using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using Janus.Windows.UI.StatusBar;
using Janus.Windows.UI.Tab;
using MaskedTextBox;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.NGHIEPVU.THUOC;
using VNS.HIS.UCs;
using VNS.HIS.UI.DANHMUC;
using VNS.Libs;
using VNS.Properties;
using VNS.UCs;

namespace VNS.HIS.UI.NGOAITRU
{
	// Token: 0x020000C8 RID: 200
	public partial class frm_KCB_KeVacxin_Tiemchung : Form
	{
		// Token: 0x0600110B RID: 4363 RVA: 0x0021059C File Offset: 0x0020E79C
		public frm_KCB_KeVacxin_Tiemchung(string KIEU_THUOC_VT)
		{
			this.InitializeComponent();
			this.KIEU_THUOC_VT = KIEU_THUOC_VT;
			base.KeyPreview = true;
			this.dtpCreatedDate.Value = (this.dtNgayIn.Value = (this.dtNgayKhamLai.Value = globalVariables.SysDate));
			this.InitEvents();
			this.CauHinh();
		}

		// Token: 0x0600110C RID: 4364 RVA: 0x00210860 File Offset: 0x0020EA60
		private void AddBenhphu()
		{
			Func<DataRow, bool> func = null;
			try
			{
				if (this.txtMaBenhphu.Text.TrimStart(new char[0]).TrimEnd(new char[0]) != "" && !(this.txtTenBenhPhu.Text.TrimStart(new char[0]).TrimEnd(new char[0]) == ""))
				{
					if (func == null)
					{
						func = ((DataRow benh) => Utility.sDbnull(benh[DmucBenh.Columns.MaBenh]) == this.txtMaBenhphu.Text);
					}
					if (!this.dt_ICD_PHU.AsEnumerable().Where(func).Any<DataRow>())
					{
						this.AddMaBenh(this.txtMaBenhphu.Text, this.TEN_BENHPHU);
						this.txtMaBenhphu.ResetText();
						this.txtTenBenhPhu.ResetText();
						this.txtMaBenhphu.Focus();
						this.txtMaBenhphu.SelectAll();
						this.Selected = false;
					}
					else
					{
						this.txtMaBenhphu.ResetText();
						this.txtTenBenhPhu.ResetText();
						this.txtMaBenhphu.Focus();
						this.txtMaBenhphu.SelectAll();
					}
				}
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình thêm thông tin vào lưới");
			}
			finally
			{
			}
		}

		// Token: 0x0600110D RID: 4365 RVA: 0x00210A70 File Offset: 0x0020EC70
		private void AddMaBenh(string MaBenh, string TenBenh)
		{
			Func<DataRow, bool> func = null;
			if (!(from benh in this.dt_ICD_PHU.AsEnumerable()
			where Utility.sDbnull(benh[DmucBenh.Columns.MaBenh]) == MaBenh
			select benh).Any<DataRow>())
			{
				DataRow dataRow = this.dt_ICD_PHU.NewRow();
				dataRow[DmucBenh.Columns.MaBenh] = MaBenh;
				if (func == null)
				{
					func = ((DataRow benh) => Utility.sDbnull(benh[DmucBenh.Columns.MaBenh]) == MaBenh);
				}
				EnumerableRowCollection<string> source = from benh in globalVariables.gv_dtDmucBenh.AsEnumerable().Where(func)
				select Utility.sDbnull(benh[DmucBenh.Columns.TenBenh]);
				if (source.Any<string>())
				{
					dataRow[DmucBenh.Columns.TenBenh] = Utility.sDbnull(source.FirstOrDefault<string>());
				}
				this.dt_ICD_PHU.Rows.Add(dataRow);
				this.dt_ICD_PHU.AcceptChanges();
				this.grd_ICD.AutoSizeColumns();
			}
		}

		// Token: 0x0600110E RID: 4366 RVA: 0x00210C0C File Offset: 0x0020EE0C
		private string KiemtraCamchidinhchungphieu(int id_thuoc, string ten_chitiet)
		{
			string text = "";
			List<string> list = new List<string>();
			DataRow[] array = this.m_dtDanhmucthuoc.Select(string.Concat(new object[]
			{
				DmucThuoc.Columns.SingleService,
				"=1 AND ",
				DmucThuoc.Columns.IdThuoc,
				"=",
				id_thuoc
			}));
			string result;
			if (array.Length > 0 && this.m_dtDonthuocChitiet.Select(KcbDonthuocChitiet.Columns.IdThuoc + "<>" + id_thuoc.ToString()).Length > 0)
			{
				result = string.Format("Single-Service: {0}", ten_chitiet);
			}
			else
			{
				List<int> lstID = (from c in this.m_dtDonthuocChitiet.AsEnumerable()
				select Utility.Int32Dbnull(c[KcbDonthuocChitiet.Columns.IdThuoc], 0)).Distinct<int>().ToList<int>();
				EnumerableRowCollection<DataRow> source = from p in this.m_dtDanhmucthuoc.AsEnumerable()
				where Utility.ByteDbnull(p[DmucThuoc.Columns.SingleService], 0) == 1 && lstID.Contains(Utility.Int32Dbnull(p[DmucThuoc.Columns.IdThuoc], 0))
				select p;
				if (source.Any<DataRow>())
				{
					result = string.Format("Single-Service: {0}", Utility.sDbnull(source.FirstOrDefault<DataRow>()[DmucThuoc.Columns.TenThuoc], ""));
				}
				else
				{
					DataRow[] array2 = this.m_dtqheCamchidinhChungphieu.Select(QheCamchidinhChungphieu.Columns.IdDichvu + "=" + id_thuoc);
					DataRow[] array3 = this.m_dtqheCamchidinhChungphieu.Select(QheCamchidinhChungphieu.Columns.IdDichvuCamchidinhchung + "=" + id_thuoc);
					foreach (DataRow dataRow in array2)
					{
						DataRow[] array5 = this.m_dtDonthuocChitiet.Select(KcbDonthuocChitiet.Columns.IdThuoc + "=" + Utility.sDbnull(dataRow[QheCamchidinhChungphieu.Columns.IdDichvuCamchidinhchung]));
						if (array5.Length > 0)
						{
							foreach (DataRow dataRow2 in array5)
							{
								string text2 = string.Empty;
								string item = id_thuoc.ToString() + "-" + Utility.sDbnull(dataRow2[KcbDonthuocChitiet.Columns.IdThuoc], "");
								if (!list.Contains(item))
								{
									list.Add(item);
									text2 = string.Format("{0} - {1}", ten_chitiet, Utility.sDbnull(dataRow2[DmucThuoc.Columns.IdThuoc], ""));
								}
								if (text2 != string.Empty)
								{
									text = text + text2 + "\n";
								}
							}
						}
					}
					foreach (DataRow dataRow in array3)
					{
						DataRow[] array5 = this.m_dtDonthuocChitiet.Select(KcbDonthuocChitiet.Columns.IdThuoc + "=" + Utility.sDbnull(dataRow[QheCamchidinhChungphieu.Columns.IdDichvu]));
						if (array5.Length > 0)
						{
							foreach (DataRow dataRow2 in array5)
							{
								string text2 = string.Empty;
								string item = id_thuoc.ToString() + "-" + Utility.sDbnull(dataRow2[KcbDonthuocChitiet.Columns.IdThuoc], "");
								if (!list.Contains(item))
								{
									list.Add(item);
									text2 = string.Format("{0} - {1}", ten_chitiet, Utility.sDbnull(dataRow2[DmucThuoc.Columns.TenThuoc], ""));
								}
								if (text2 != string.Empty)
								{
									text = text + text2 + "\n";
								}
							}
						}
					}
					result = text;
				}
			}
			return result;
		}

		// Token: 0x0600110F RID: 4367 RVA: 0x00211000 File Offset: 0x0020F200
		private void AddPreDetail()
		{
			try
			{
				string text = string.Empty;
				string text2 = string.Empty;
				this.setMsg(this.lblMsg, "", false);
				this.tu_tuc = (this.chkTutuc.Checked ? 1 : 0);
				if (this.objDKho == null)
				{
					this.setMsg(this.lblMsg, "Bạn cần chọn kho thuốc trước khi chọn thuốc kê đơn", true);
					this.cboStock.Focus();
				}
				else if (Utility.Int32Dbnull(this.txtDrugID.Text) < 0)
				{
					this.txtdrug.Focus();
					this.txtdrug.SelectAll();
				}
				else if ((this.noitru == 0 && Utility.DecimaltoDbnull(this.txtSoluong.Text, 0) <= 0m) || (this.noitru == 1 && Utility.DecimaltoDbnull(this.txtSoluong.Text, 0) <= 0m && Utility.Int32Dbnull(this.txtDonvichiaBut.Text, 0) <= 0))
				{
					this.setMsg(this.lblMsg, "Số lượng " + ((this.KIEU_THUOC_VT == "THUOC") ? "thuốc" : "vật tư") + " phải lớn hơn 0", true);
					this.txtSoluong.Focus();
				}
				else if (Utility.Int32Dbnull(this.txtGioihanke.Text, -1) > 0 && Utility.DecimaltoDbnull(this.txtSoluong.Text, 0) > Utility.Int32Dbnull(this.txtGioihanke.Text, -1))
				{
					this.setMsg(this.lblMsg, "Thuốc đã đặt giới hạn kê tối đa 1 lần nhỏ hơn hoặc bằng " + Utility.Int32Dbnull(this.txtGioihanke.Text, 0).ToString() + " " + this.txtDonViDung.Text, true);
					this.txtSoluong.Focus();
				}
				else
				{
					DmucThuoc dmucThuoc = ReadOnlyRecord<DmucThuoc>.FetchByID(Utility.Int32Dbnull(this.txtDrugID.Text, -1));
					if (dmucThuoc != null)
					{
						if (Utility.sDbnull(dmucThuoc.CanhBao, "") != "")
						{
							if (!Utility.AcceptQuestion(string.Format("Thuốc được cảnh báo: {0}. \n Bạn có muốn tiếp tục thêm thuốc không? ", Utility.sDbnull(dmucThuoc.MotaThem, "")), "Cảnh báo", true))
							{
								return;
							}
						}
					}
					if (Utility.Int32Dbnull(this.objDKho.KtraTon) == 1)
					{
						decimal d = CommonLoadDuoc.SoLuongTonTrongKho(-1L, Utility.Int32Dbnull(this.cboStock.SelectedValue), Utility.Int32Dbnull(this.txtDrugID.Text, -1), this.txtdrug.GridView ? ((long)this.id_thuockho) : ((long)this.txtdrug.id_thuockho), new int?(Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KIEMTRATHUOC_CHOXACNHAN", "1", false), 1)), Utility.ByteDbnull(this.objLuotkham.Noitru, 0));
						if (Utility.DecimaltoDbnull(this.txtSoluong.Text, 0) > d)
						{
							Utility.ShowMsg(string.Format(string.Concat(new string[]
							{
								"Số lượng ",
								(this.KIEU_THUOC_VT == "THUOC") ? "thuốc" : "vật tư",
								" cấp phát {0} vượt quá số lượng ",
								(this.KIEU_THUOC_VT == "THUOC") ? "thuốc" : "vật tư",
								" trong kho {1}.\nCó thể trong lúc bạn chọn ",
								(this.KIEU_THUOC_VT == "THUOC") ? "thuốc" : "vật tư",
								" chưa kịp đưa vào đơn, các Bác sĩ khác hoặc Dược sĩ đã kê hoặc cấp phát mất một lượng ",
								(this.KIEU_THUOC_VT == "THUOC") ? "thuốc" : "vật tư",
								" so với thời điểm bạn chọn.\nMời bạn liên hệ phòng Dược kiểm tra lại"
							}), this.txtSoluong.Text, d.ToString()), "Cảnh báo", MessageBoxIcon.Hand);
							this.txtSoluong.Focus();
							return;
						}
					}
					if (!this.m_dtDonthuocChitiet.Columns.Contains("sngayhen_muiketiep"))
					{
						this.m_dtDonthuocChitiet.Columns.Add(new DataColumn("sngayhen_muiketiep", typeof(string)));
					}
					DataTable objThuocKhoCollection = new XuatThuoc().GetObjThuocKhoCollection(Utility.Int32Dbnull(this.cboStock.SelectedValue, 0), Utility.Int32Dbnull(this.txtDrugID.Text, -1), this.txtdrug.GridView ? this.id_thuockho : this.txtdrug.id_thuockho, (int)Utility.DecimaltoDbnull(this.txtSoluong.Text, 0), Utility.ByteDbnull(this.objLuotkham.IdLoaidoituongKcb.Value, 0), Utility.ByteDbnull(this.objLuotkham.DungTuyen.Value, 0), (byte)this.noitru, (byte)this.tu_tuc);
					List<KcbDonthuocChitiet> list = new List<KcbDonthuocChitiet>();
					foreach (object obj in objThuocKhoCollection.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						int num = Utility.Int32Dbnull(dataRow[TThuockho.Columns.SoLuong], 0);
						if (num > 0)
						{
							DataRow[] array = this.m_dtDonthuocChitiet.Select(TThuockho.Columns.IdThuockho + "=" + Utility.sDbnull(dataRow[TThuockho.Columns.IdThuockho]));
							if (array.Length > 0)
							{
								array[0][KcbDonthuocChitiet.Columns.SoLuong] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) + num;
								array[0][KcbDonthuocChitiet.Columns.SluongMua] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SluongMua]) + num;
								array[0]["TT_KHONG_PHUTHU"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.DonGia]);
								array[0]["TT"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.DonGia]) + Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu]));
								array[0]["TT_BHYT"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BhytChitra]);
								array[0]["TT_BN"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BnhanChitra], 0) + Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu], 0));
								array[0]["TT_PHUTHU"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu], 0);
								array[0]["TT_BN_KHONG_PHUTHU"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BnhanChitra], 0);
								this.AddtoView(array[0], num);
								list.Add(this.getNewItem(array[0]));
							}
							else
							{
								DataRow dataRow2 = this.m_dtDonthuocChitiet.NewRow();
								dataRow2[DmucThuoc.Columns.TenThuoc] = Utility.sDbnull(this.txtDrug_Name.Text, "");
								dataRow2[KcbDonthuocChitiet.Columns.SoLuong] = num;
								dataRow2[KcbDonthuocChitiet.Columns.SluongMua] = num;
								dataRow2[KcbDonthuocChitiet.Columns.PhuThu] = Utility.DecimaltoDbnull(dataRow["phu_thu"], 0);
								dataRow2[KcbDonthuocChitiet.Columns.PhuthuDungtuyen] = Utility.DecimaltoDbnull(dataRow[TThuockho.Columns.PhuthuDungtuyen], 0);
								dataRow2[KcbDonthuocChitiet.Columns.PhuthuTraituyen] = Utility.DecimaltoDbnull(dataRow[TThuockho.Columns.PhuthuTraituyen], 0);
								dataRow2[KcbDonthuocChitiet.Columns.IdThuoc] = Utility.Int32Dbnull(this.txtDrugID.Text, -1);
								dataRow2[KcbDonthuocChitiet.Columns.IdDonthuoc] = this.IdDonthuoc;
								dataRow2["IsNew"] = 1;
								dataRow2[KcbDonthuocChitiet.Columns.MadoituongGia] = this.madoituong_gia;
								dataRow2[KcbDonthuocChitiet.Columns.IdThuockho] = Utility.Int64Dbnull(dataRow[TThuockho.Columns.IdThuockho], -1);
								dataRow2[KcbDonthuocChitiet.Columns.GiaNhap] = Utility.DecimaltoDbnull(dataRow[TThuockho.Columns.GiaNhap], 0);
								dataRow2[KcbDonthuocChitiet.Columns.GiaBan] = Utility.DecimaltoDbnull(dataRow[TThuockho.Columns.GiaBan], 0);
								dataRow2[KcbDonthuocChitiet.Columns.GiaBhyt] = Utility.DecimaltoDbnull(dataRow[TThuockho.Columns.GiaBhyt], 0);
								dataRow2[KcbDonthuocChitiet.Columns.Vat] = Utility.DecimaltoDbnull(dataRow[TThuockho.Columns.Vat], 0);
								dataRow2[KcbDonthuocChitiet.Columns.SoLo] = Utility.sDbnull(dataRow[TThuockho.Columns.SoLo], "");
								dataRow2[KcbDonthuocChitiet.Columns.SoDky] = Utility.sDbnull(dataRow[TThuockho.Columns.SoDky], "");
								dataRow2[KcbDonthuocChitiet.Columns.SoQdinhthau] = Utility.sDbnull(dataRow[TThuockho.Columns.SoQdinhthau], "");
								dataRow2[KcbDonthuocChitiet.Columns.MaNhacungcap] = Utility.sDbnull(dataRow[TThuockho.Columns.MaNhacungcap], "");
								dataRow2["ten_donvitinh"] = this.txtDonViDung.Text;
								dataRow2["sNgay_hethan"] = Utility.sDbnull(dataRow["sNgay_hethan"], "");
								dataRow2["sNgay_nhap"] = Utility.sDbnull(dataRow["sNgay_nhap"], "");
								dataRow2[KcbDonthuocChitiet.Columns.NgayHethan] = dataRow[TThuockho.Columns.NgayHethan];
								dataRow2[KcbDonthuocChitiet.Columns.NgayNhap] = dataRow[TThuockho.Columns.NgayNhap];
								dataRow2[KcbDonthuocChitiet.Columns.IdKho] = Utility.Int32Dbnull(this.cboStock.SelectedValue, -1);
								dataRow2[TDmucKho.Columns.TenKho] = Utility.sDbnull(this.cboStock.Text, -1);
								dataRow2[KcbDonthuocChitiet.Columns.DonviTinh] = this.txtDonViDung.Text;
								dataRow2[DmucThuoc.Columns.HoatChat] = this.txtBietduoc.Text;
								dataRow2[KcbDonthuocChitiet.Columns.ChidanThem] = this.txtChiDanThem.Text;
								dataRow2[KcbDonthuocChitiet.Columns.MotaThem] = Utility.sDbnull(this.txtChiDanDungThuoc.Text);
								dataRow2["mota_them_chitiet"] = Utility.sDbnull(this.txtChiDanDungThuoc.Text);
								dataRow2[KcbDonthuocChitiet.Columns.CachDung] = Utility.sDbnull(this.txtCachDung.Text);
								dataRow2[KcbDonthuocChitiet.Columns.SoluongDung] = Utility.sDbnull(this.txtSoLuongDung.Text);
								dataRow2[KcbDonthuocChitiet.Columns.SolanDung] = Utility.sDbnull(this.txtSolan.Text);
								dataRow2["ma_loaithuoc"] = this.txtdrugtypeCode.Text;
								dataRow2[KcbDonthuocChitiet.Columns.TrangthaiThanhtoan] = 0;
								dataRow2[KcbDonthuocChitiet.Columns.SttIn] = this.GetMaxSTT(this.m_dtDonthuocChitiet);
								dataRow2[KcbDonthuocChitiet.Columns.TuTuc] = (this.chkTutuc.Checked ? 1 : this.tu_tuc);
								dataRow2[KcbDonthuocChitiet.Columns.DonGia] = Utility.DecimaltoDbnull(dataRow["GIA_BAN"], 0);
								dataRow2[KcbDonthuocChitiet.Columns.PtramBhyt] = this.objLuotkham.PtramBhyt;
								dataRow2[KcbDonthuocChitiet.Columns.PtramBhytGoc] = this.objLuotkham.PtramBhytGoc;
								dataRow2[KcbDonthuocChitiet.Columns.MaDoituongKcb] = this.MaDoiTuong;
								dataRow2[KcbDonthuocChitiet.Columns.KieuBiendong] = dataRow["kieubiendong"];
								dataRow2[KcbDonthuocChitiet.Columns.NguoiTiem] = Utility.Int16Dbnull(this.txtNguoitiem.MyID, -1);
								dataRow2[KcbDonthuocChitiet.Columns.MuiThu] = Utility.Int16Dbnull(this.txtMuithu.Text, 1);
								dataRow2[KcbDonthuocChitiet.Columns.VitriTiem] = this.txtVitritiem.myCode;
								dataRow2[KcbDonthuocChitiet.Columns.MotaThem] = this.txtMota.Text;
								if (this.chkHennhaclai.Checked)
								{
									dataRow2["hen_nhaclai"] = this.dtpHennhaclai.Text;
									dataRow2[KcbDonthuocChitiet.Columns.NgayhenMuiketiep] = this.dtpHennhaclai.Value;
								}
								else
								{
									dataRow2["hen_nhaclai"] = "Không hẹn";
									dataRow2[KcbDonthuocChitiet.Columns.NgayhenMuiketiep] = DBNull.Value;
								}
								dataRow2[KcbDonthuocChitiet.Columns.LydoTiemchung] = this.txtLydotiem.Text;
								if (this.em_CallAction == CallAction.FromMenu)
								{
									if (this.tu_tuc == 0)
									{
										decimal num2;
										if (this.objLuotkham.DungTuyen == 1)
										{
											num2 = Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.DonGia], 0) * (Utility.DecimaltoDbnull(this.objLuotkham.PtramBhyt, 0) / 100m);
										}
										else if (this.objLuotkham.TrangthaiNoitru <= 0)
										{
											num2 = Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.DonGia], 0) * (Utility.DecimaltoDbnull(this.objLuotkham.PtramBhyt, 0) / 100m);
										}
										else
										{
											num2 = Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.DonGia], 0) * (Utility.DecimaltoDbnull(this.objLuotkham.PtramBhytGoc, 0) / 100m) * (this.BHYT_PTRAM_TRAITUYENNOITRU / 100m);
										}
										decimal num3 = Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.DonGia], 0) - num2;
										dataRow2[KcbDonthuocChitiet.Columns.BhytChitra] = num2;
										dataRow2[KcbDonthuocChitiet.Columns.BnhanChitra] = num3;
									}
									else
									{
										dataRow2[KcbDonthuocChitiet.Columns.PtramBhyt] = 0;
										dataRow2[KcbDonthuocChitiet.Columns.BhytChitra] = 0;
										dataRow2[KcbDonthuocChitiet.Columns.BnhanChitra] = Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.DonGia], 0);
									}
								}
								dataRow2["TT_KHONG_PHUTHU"] = Utility.Int32Dbnull(dataRow2[KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.DonGia]);
								dataRow2["TT"] = Utility.Int32Dbnull(dataRow2[KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.DonGia]) + Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.PhuThu]));
								dataRow2["TT_BHYT"] = Utility.Int32Dbnull(dataRow2[KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.BhytChitra]);
								dataRow2["TT_BN"] = Utility.Int32Dbnull(dataRow2[KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.BnhanChitra], 0) + Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.PhuThu], 0));
								dataRow2["TT_PHUTHU"] = Utility.Int32Dbnull(dataRow2[KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.PhuThu], 0);
								dataRow2["TT_BN_KHONG_PHUTHU"] = Utility.Int32Dbnull(dataRow2[KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.BnhanChitra], 0);
								text2 = this.KiemtraCamchidinhchungphieu(Utility.Int32Dbnull(dataRow2[KcbDonthuocChitiet.Columns.IdThuoc], 0), Utility.sDbnull(dataRow2[DmucThuoc.Columns.TenThuoc], ""));
								if (text2 != string.Empty)
								{
									text += text2;
								}
								else
								{
									this.m_dtDonthuocChitiet.Rows.Add(dataRow2);
									this.AddtoView(dataRow2, num);
									list.Add(this.getNewItem(dataRow2));
								}
							}
						}
					}
					if (text != string.Empty)
					{
						if (text.Contains("Single-Service:"))
						{
							Utility.ShowMsg("Thuốc sau được đánh dấu không được phép kê chung đơn bất kỳ Thuốc nào. Đề nghị bạn kiểm tra lại:\n" + Utility.DoTrim(text.Replace("Single-Service:", "")));
						}
						else
						{
							Utility.ShowMsg("Các cặp Thuốc sau đã được thiết lập chống kê chung đơn. Đề nghị bạn kiểm tra lại:\n" + text);
						}
					}
					else
					{
						this.PerformAction(list.ToArray());
						Utility.GotoNewRowJanus(this.grdPresDetail, KcbDonthuocChitiet.Columns.IdThuoc, this.txtDrugID.Text);
						this.UpdateDataWhenChanged();
					}
					this.ClearControl();
					this.txtdrug.Focus();
					this.txtdrug.SelectAll();
					this.m_dtDanhmucthuoc.DefaultView.RowFilter = "1=2";
					this.m_dtDanhmucthuoc.AcceptChanges();
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06001110 RID: 4368 RVA: 0x00212474 File Offset: 0x00210674
		private void AddQuantity(int id_thuoc, int id_thuockho, int newQuantity)
		{
			try
			{
				this.tu_tuc = (this.chkTutuc.Checked ? 1 : 0);
				this.setMsg(this.lblMsg, "", false);
				if (Utility.Int32Dbnull(this.objDKho.KtraTon) == 1)
				{
					decimal d = CommonLoadDuoc.SoLuongTonTrongKho(-1L, Utility.Int32Dbnull(this.cboStock.SelectedValue), id_thuoc, (long)id_thuockho, new int?(Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KIEMTRATHUOC_CHOXACNHAN", "1", false), 1)), Utility.ByteDbnull(this.objLuotkham.Noitru, 0));
					if (newQuantity > d)
					{
						Utility.ShowMsg(string.Concat(new string[]
						{
							"Số lượng ",
							(this.KIEU_THUOC_VT == "THUOC") ? "thuốc" : "vật tư",
							" cấp phát vượt quá số lượng ",
							(this.KIEU_THUOC_VT == "THUOC") ? "thuốc" : "vật tư",
							" trong kho. Mời bạn kiểm tra lại"
						}), "Cảnh báo", MessageBoxIcon.Hand);
						this.txtSoluong.Focus();
						return;
					}
				}
				DataTable objThuocKhoCollection = new XuatThuoc().GetObjThuocKhoCollection(Utility.Int32Dbnull(this.cboStock.SelectedValue, 0), id_thuoc, id_thuockho, newQuantity, Utility.ByteDbnull(this.objLuotkham.IdLoaidoituongKcb.Value, 0), Utility.ByteDbnull(this.objLuotkham.DungTuyen.Value, 0), (byte)this.noitru, (byte)this.tu_tuc);
				List<KcbDonthuocChitiet> list = new List<KcbDonthuocChitiet>();
				foreach (object obj in objThuocKhoCollection.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					int num = Utility.Int32Dbnull(dataRow[TThuockho.Columns.SoLuong], 0);
					if (num > 0)
					{
						DataRow[] array = this.m_dtDonthuocChitiet.Select(TThuockho.Columns.IdThuockho + "=" + Utility.sDbnull(dataRow[TThuockho.Columns.IdThuockho]));
						if (array.Length > 0)
						{
							array[0][KcbDonthuocChitiet.Columns.SoLuong] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) + num;
							array[0][KcbDonthuocChitiet.Columns.SluongMua] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SluongMua]) + num;
							newQuantity -= num;
							array[0]["TT_KHONG_PHUTHU"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.DonGia]);
							array[0]["TT"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.DonGia]) + Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu]));
							array[0]["TT_BHYT"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BhytChitra]);
							array[0]["TT_BN"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BnhanChitra], 0) + Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu], 0));
							array[0]["TT_PHUTHU"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu], 0);
							array[0]["TT_BN_KHONG_PHUTHU"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BnhanChitra], 0);
							this.AddtoView(array[0], num);
							list.Add(this.getNewItem(array[0]));
						}
						else
						{
							DataRow dataRow2 = this.m_dtDonthuocChitiet.NewRow();
							string value = "";
							string value2 = "";
							string value3 = "";
							string value4 = "";
							string value5 = "";
							string value6 = "";
							string text = "";
							string text2 = "";
							string value7 = "";
							this.getInfor(id_thuoc, ref text, ref text2, ref value7, ref value, ref value2, ref value3, ref value4, ref value5, ref value6);
							this.txtDrugID.Text = id_thuoc.ToString();
							this.txtDrugID_TextChanged(this.txtDrugID, new EventArgs());
							dataRow2[DmucThuoc.Columns.TenThuoc] = Utility.sDbnull(this.txtDrug_Name.Text, "");
							dataRow2[KcbDonthuocChitiet.Columns.SoLuong] = num;
							dataRow2[KcbDonthuocChitiet.Columns.PhuThu] = Utility.DecimaltoDbnull(dataRow["phu_thu"], 0);
							dataRow2[KcbDonthuocChitiet.Columns.PhuthuDungtuyen] = Utility.DecimaltoDbnull(dataRow[TThuockho.Columns.PhuthuDungtuyen], 0);
							dataRow2[KcbDonthuocChitiet.Columns.PhuthuTraituyen] = Utility.DecimaltoDbnull(dataRow[TThuockho.Columns.PhuthuTraituyen], 0);
							dataRow2[KcbDonthuocChitiet.Columns.IdThuoc] = id_thuoc;
							dataRow2[KcbDonthuocChitiet.Columns.IdDonthuoc] = this.IdDonthuoc;
							dataRow2["IsNew"] = 1;
							dataRow2[KcbDonthuocChitiet.Columns.MadoituongGia] = this.madoituong_gia;
							dataRow2[KcbDonthuocChitiet.Columns.IdThuockho] = Utility.Int64Dbnull(dataRow[TThuockho.Columns.IdThuockho], 0);
							dataRow2[KcbDonthuocChitiet.Columns.GiaNhap] = Utility.DecimaltoDbnull(dataRow[TThuockho.Columns.GiaNhap], 0);
							dataRow2[KcbDonthuocChitiet.Columns.GiaBan] = Utility.DecimaltoDbnull(dataRow[TThuockho.Columns.GiaBan], 0);
							dataRow2[KcbDonthuocChitiet.Columns.GiaBhyt] = Utility.DecimaltoDbnull(dataRow[TThuockho.Columns.GiaBhyt], 0);
							dataRow2[KcbDonthuocChitiet.Columns.Vat] = Utility.DecimaltoDbnull(dataRow[TThuockho.Columns.Vat], 0);
							dataRow2[KcbDonthuocChitiet.Columns.SoLo] = Utility.sDbnull(dataRow[TThuockho.Columns.SoLo], "");
							dataRow2[KcbDonthuocChitiet.Columns.SoDky] = Utility.sDbnull(dataRow[TThuockho.Columns.SoDky], "");
							dataRow2[KcbDonthuocChitiet.Columns.SoQdinhthau] = Utility.sDbnull(dataRow[TThuockho.Columns.SoQdinhthau], "");
							dataRow2[KcbDonthuocChitiet.Columns.MaNhacungcap] = Utility.sDbnull(dataRow[TThuockho.Columns.MaNhacungcap], "");
							dataRow2["ten_donvitinh"] = this.txtDonViDung.Text;
							dataRow2["sNgay_hethan"] = Utility.sDbnull(dataRow["sNgay_hethan"]);
							dataRow2["sNgay_nhap"] = Utility.sDbnull(dataRow["sNgay_nhap"], "");
							dataRow2[KcbDonthuocChitiet.Columns.NgayHethan] = dataRow[TThuockho.Columns.NgayHethan];
							dataRow2[KcbDonthuocChitiet.Columns.NgayNhap] = dataRow[TThuockho.Columns.NgayNhap];
							dataRow2[KcbDonthuocChitiet.Columns.IdKho] = Utility.Int32Dbnull(this.cboStock.SelectedValue, -1);
							dataRow2[TDmucKho.Columns.TenKho] = Utility.sDbnull(this.cboStock.Text, -1);
							dataRow2[KcbDonthuocChitiet.Columns.DonviTinh] = value;
							dataRow2[DmucThuoc.Columns.HoatChat] = value7;
							dataRow2[KcbDonthuocChitiet.Columns.ChidanThem] = value2;
							dataRow2["mota_them_chitiet"] = value2;
							dataRow2[KcbDonthuocChitiet.Columns.MotaThem] = value3;
							dataRow2[KcbDonthuocChitiet.Columns.CachDung] = value4;
							dataRow2[KcbDonthuocChitiet.Columns.SoluongDung] = value5;
							dataRow2[KcbDonthuocChitiet.Columns.SolanDung] = value6;
							dataRow2["ma_loaithuoc"] = this.txtdrugtypeCode.Text;
							dataRow2[KcbDonthuocChitiet.Columns.TrangthaiThanhtoan] = 0;
							dataRow2[KcbDonthuocChitiet.Columns.SttIn] = this.GetMaxSTT(this.m_dtDonthuocChitiet);
							dataRow2[KcbDonthuocChitiet.Columns.TuTuc] = (this.chkTutuc.Checked ? 1 : this.tu_tuc);
							dataRow2[KcbDonthuocChitiet.Columns.DonGia] = Utility.DecimaltoDbnull(dataRow["GIA_BAN"], 0);
							dataRow2[KcbDonthuocChitiet.Columns.PtramBhyt] = this.objLuotkham.PtramBhyt;
							dataRow2[KcbDonthuocChitiet.Columns.PtramBhytGoc] = this.objLuotkham.PtramBhytGoc;
							dataRow2[KcbDonthuocChitiet.Columns.MaDoituongKcb] = this.MaDoiTuong;
							dataRow2[KcbDonthuocChitiet.Columns.KieuBiendong] = dataRow["kieubiendong"];
							if (this.em_CallAction == CallAction.FromMenu)
							{
								if (this.tu_tuc == 0)
								{
									decimal num2;
									if (this.objLuotkham.DungTuyen == 1)
									{
										num2 = Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.DonGia], 0) * (Utility.DecimaltoDbnull(this.objLuotkham.PtramBhyt, 0) / 100m);
									}
									else if (this.objLuotkham.TrangthaiNoitru <= 0)
									{
										num2 = Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.DonGia], 0) * (Utility.DecimaltoDbnull(this.objLuotkham.PtramBhyt, 0) / 100m);
									}
									else
									{
										num2 = Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.DonGia], 0) * (Utility.DecimaltoDbnull(this.objLuotkham.PtramBhytGoc, 0) / 100m) * (this.BHYT_PTRAM_TRAITUYENNOITRU / 100m);
									}
									decimal num3 = Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.DonGia], 0) - num2;
									dataRow2[KcbDonthuocChitiet.Columns.BhytChitra] = num2;
									dataRow2[KcbDonthuocChitiet.Columns.BnhanChitra] = num3;
								}
								else
								{
									dataRow2[KcbDonthuocChitiet.Columns.PtramBhyt] = 0;
									dataRow2[KcbDonthuocChitiet.Columns.BhytChitra] = 0;
									dataRow2[KcbDonthuocChitiet.Columns.BnhanChitra] = Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.DonGia], 0);
								}
							}
							dataRow2["TT_KHONG_PHUTHU"] = Utility.Int32Dbnull(dataRow2[KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.DonGia]);
							dataRow2["TT"] = Utility.Int32Dbnull(dataRow2[KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.DonGia]) + Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.PhuThu]));
							dataRow2["TT_BHYT"] = Utility.Int32Dbnull(dataRow2[KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.BhytChitra]);
							dataRow2["TT_BN"] = Utility.Int32Dbnull(dataRow2[KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.BnhanChitra], 0) + Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.PhuThu], 0));
							dataRow2["TT_PHUTHU"] = Utility.Int32Dbnull(dataRow2[KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.PhuThu], 0);
							dataRow2["TT_BN_KHONG_PHUTHU"] = Utility.Int32Dbnull(dataRow2[KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.BnhanChitra], 0);
							this.m_dtDonthuocChitiet.Rows.Add(dataRow2);
							int num4 = newQuantity - num;
							this.AddtoView(dataRow2, (num4 > 0) ? num : newQuantity);
							list.Add(this.getNewItem(dataRow2));
						}
					}
				}
				this.PerformAction(list.ToArray());
				Utility.GotoNewRowJanus(this.grdPresDetail, KcbDonthuocChitiet.Columns.IdThuoc, this.txtDrugID.Text);
				this.UpdateDataWhenChanged();
				this.ClearControl();
				this.txtdrug.Focus();
				this.txtdrug.SelectAll();
				this.m_dtDanhmucthuoc.DefaultView.RowFilter = "1=2";
				this.m_dtDanhmucthuoc.AcceptChanges();
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06001111 RID: 4369 RVA: 0x00213344 File Offset: 0x00211544
		private void AddtoView(DataRow newDr, int newQuantity)
		{
			DataRow[] array = this.m_dtDonthuocChitiet_View.Select(string.Concat(new string[]
			{
				KcbDonthuocChitiet.Columns.IdThuoc,
				"=",
				Utility.sDbnull(newDr[KcbDonthuocChitiet.Columns.IdThuoc], "-1"),
				"AND ",
				KcbDonthuocChitiet.Columns.DonGia,
				"=",
				Utility.sDbnull(newDr[KcbDonthuocChitiet.Columns.DonGia], "-1"),
				" AND PHU_THU=",
				Utility.sDbnull(newDr[KcbDonthuocChitiet.Columns.PhuThu], "-1")
			}));
			if (array.Length <= 0)
			{
				this.m_dtDonthuocChitiet_View.ImportRow(newDr);
			}
			else
			{
				array[0][KcbDonthuocChitiet.Columns.SoLuong] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong], 0) + newQuantity;
				array[0][KcbDonthuocChitiet.Columns.SluongMua] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SluongMua], 0) + newQuantity;
				array[0]["TT_KHONG_PHUTHU"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.DonGia]);
				array[0]["TT"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.DonGia]) + Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu]));
				array[0]["TT_BHYT"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BhytChitra]);
				array[0]["TT_BN"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BnhanChitra], 0) + Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu], 0));
				array[0]["TT_PHUTHU"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu], 0);
				array[0]["TT_BN_KHONG_PHUTHU"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BnhanChitra], 0);
				array[0][KcbDonthuocChitiet.Columns.SttIn] = Math.Min(Utility.Int32Dbnull(newDr[KcbDonthuocChitiet.Columns.SttIn], 0), Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SttIn], 0));
				this.m_dtDonthuocChitiet_View.AcceptChanges();
			}
		}

		// Token: 0x06001112 RID: 4370 RVA: 0x00213718 File Offset: 0x00211918
		private void AutoCompleteDmucChung()
		{
			try
			{
				List<string> lstLoai = new List<string>
				{
					"CDDT"
				};
				DataTable dataTable = THU_VIEN_CHUNG.LayDulieuDanhmucChung(lstLoai, true);
				if (dataTable != null)
				{
					if (!dataTable.Columns.Contains("ShortCut"))
					{
						dataTable.Columns.Add(new DataColumn("ShortCut", typeof(string)));
					}
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string text = dataRow["TEN"].ToString().Trim() + " " + Utility.Bodau(dataRow["TEN"].ToString().Trim());
						string text2 = dataRow["MA"].ToString().Trim();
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
					autoCompleteList = (from p in dataTable.AsEnumerable()
					where p.Field("LOAI").ToString() == "CDDT"
					select string.Concat(new string[]
					{
						"-1#",
						p.Field("MA").ToString(),
						"@",
						p.Field("TEN").ToString(),
						"@",
						p.Field("shortcut").ToString()
					})).ToList<string>();
					this.txtCachDung.AutoCompleteList = autoCompleteList;
					this.txtCachDung.TextAlign = HorizontalAlignment.Center;
					this.txtCachDung.CaseSensitive = false;
					this.txtCachDung.MinTypedCharacters = 1;
				}
			}
			catch
			{
			}
			finally
			{
			}
		}

		// Token: 0x06001113 RID: 4371 RVA: 0x00213A08 File Offset: 0x00211C08
		private void AutoloadSaveAndPrintConfig()
		{
			try
			{
				this.AllowTextChanged = false;
				PropertyLib._MayInProperties.InDonthuocsaukhiluu = this.chkSaveAndPrint.Checked;
				PropertyLib.SaveProperty(PropertyLib._MayInProperties);
			}
			catch
			{
			}
			finally
			{
				this.AllowTextChanged = true;
			}
		}

		// Token: 0x06001114 RID: 4372 RVA: 0x00213A74 File Offset: 0x00211C74
		private void LayDanhsachBSKham()
		{
			try
			{
				DataTable dataTable = THU_VIEN_CHUNG.LaydanhsachBacsi(this.departmentID, this.noitru);
				this.txtBacsi.Init(dataTable, new List<string>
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
				DataTable dataTable2 = THU_VIEN_CHUNG.Laydanhsachnhanvien("NGUOITIEM");
				this.txtNguoitiem.Init(dataTable2, new List<string>
				{
					DmucNhanvien.Columns.IdNhanvien,
					DmucNhanvien.Columns.MaNhanvien,
					DmucNhanvien.Columns.TenNhanvien
				});
				this.txtNguoitiem.SetCode(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TIEMCHUNG_MANHANVIEN_MACDINH", false));
				if (this.txtNguoitiem.MyCode == "-1" && globalVariables.gv_intIDNhanvien > 0)
				{
					this.txtNguoitiem.SetId(globalVariables.gv_intIDNhanvien);
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001115 RID: 4373 RVA: 0x00213BCC File Offset: 0x00211DCC
		private void AutoWarning()
		{
			try
			{
				string message = THU_VIEN_CHUNG.Canhbaotamung(this.objLuotkham);
				Utility.SetMsg(this.lblMsg, message, true);
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06001116 RID: 4374 RVA: 0x00213C10 File Offset: 0x00211E10
		private void CauHinh()
		{
			if (PropertyLib._ThamKhamProperties != null)
			{
				this.cboA4.Text = ((PropertyLib._MayInProperties.CoGiayInDonthuoc == Papersize.A4) ? "A4" : "A5");
			}
			this.cboPrintPreview.SelectedIndex = (PropertyLib._MayInProperties.PreviewInDonthuoc ? 0 : 1);
			this.cboLaserPrinters.Text = PropertyLib._MayInProperties.TenMayInBienlai;
			this.pnlPrint.Visible = PropertyLib._ThamKhamProperties.ChophepIndonthuoc;
			this.chkSaveAndPrint.Checked = PropertyLib._MayInProperties.InDonthuocsaukhiluu;
			this.cmdPrintPres.Visible = PropertyLib._ThamKhamProperties.ChophepIndonthuoc;
			this.chkHienthithuoctheonhom.Checked = PropertyLib._ThamKhamProperties.Hienthinhomthuoc;
			globalVariables.KHOKEDON = PropertyLib._ThamKhamProperties.IDKho;
			this.ModifyButton();
		}

		// Token: 0x06001117 RID: 4375 RVA: 0x00213CF3 File Offset: 0x00211EF3
		private void cboA4_SelectedIndexChanged(object sender, EventArgs e)
		{
			PropertyLib._MayInProperties.CoGiayInDonthuoc = ((this.cboA4.SelectedIndex == 0) ? Papersize.A4 : Papersize.A5);
			PropertyLib.SaveProperty(PropertyLib._MayInProperties);
		}

		// Token: 0x06001118 RID: 4376 RVA: 0x00213D1E File Offset: 0x00211F1E
		private void cboLaserPrinters_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.SaveDefaultPrinter();
		}

		// Token: 0x06001119 RID: 4377 RVA: 0x00213D28 File Offset: 0x00211F28
		private void cboPrintPreview_SelectedIndexChanged(object sender, EventArgs e)
		{
			PropertyLib._MayInProperties.PreviewInDonthuoc = (this.cboPrintPreview.SelectedIndex == 0);
			PropertyLib.SaveProperty(PropertyLib._MayInProperties);
		}

		// Token: 0x0600111A RID: 4378 RVA: 0x00213D50 File Offset: 0x00211F50
		private void cboStock_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.blnHasLoaded && this.cboStock.Items.Count > 0 && (this.cboStock.SelectedValue == null || this.cboStock.SelectedValue.ToString() != "-1"))
				{
					globalVariables.KHOKEDON = Utility.Int32Dbnull(this.cboStock.SelectedValue, -1);
					if (this.KIEU_THUOC_VT == "THUOC")
					{
						PropertyLib._ThamKhamProperties.IDKho = globalVariables.KHOKEDON;
					}
					else
					{
						PropertyLib._ThamKhamProperties.IDKhoVT = globalVariables.KHOKEDON;
					}
					PropertyLib.SaveProperty(PropertyLib._ThamKhamProperties);
					int num = Utility.Int32Dbnull(this.cboStock.SelectedValue, -1);
					if (num > 0 && this.blnHasLoaded && this.cboStock.Items.Count > 0)
					{
						this.m_dtDanhmucthuoc = this._KEDONTHUOC.LayThuoctrongkhokedon(num, this.KIEU_THUOC_VT, Utility.sDbnull(this.objLuotkham.MaDoituongKcb, "DV"), Utility.Int32Dbnull(this.objLuotkham.DungTuyen.Value, 0), this.noitru, globalVariables.MA_KHOA_THIEN);
						this.ProcessData();
						this.objDKho = ReadOnlyRecord<TDmucKho>.FetchByID(num);
						this.rowFilter = "1=1";
						this.txtdrug.AllowedSelectPrice = Utility.Byte2Bool(this.objDKho.ChophepChongia);
						this.txtdrug.dtData = this.m_dtDanhmucthuoc;
						this.txtdrug.ChangeDataSource();
						this.txtdrug.Focus();
						this.txtdrug.SelectAll();
					}
					else
					{
						this.objDKho = null;
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x0600111B RID: 4379 RVA: 0x00213F60 File Offset: 0x00212160
		private void ChiDanThuoc()
		{
			string containGuide = this.GetContainGuide();
			this.txtChiDanDungThuoc.Text = containGuide;
		}

		// Token: 0x0600111C RID: 4380 RVA: 0x00213F82 File Offset: 0x00212182
		private void chkAskbeforeDeletedrug_CheckedChanged(object sender, EventArgs e)
		{
			PropertyLib._ThamKhamProperties.Hoitruockhixoathuoc = this.chkAskbeforeDeletedrug.Checked;
			PropertyLib.SaveProperty(PropertyLib._ThamKhamProperties);
		}

		// Token: 0x0600111D RID: 4381 RVA: 0x00213FA8 File Offset: 0x002121A8
		private void chkHienthithuoctheonhom_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				PropertyLib._ThamKhamProperties.Hienthinhomthuoc = this.chkHienthithuoctheonhom.Checked;
				PropertyLib.SaveProperty(PropertyLib._ThamKhamProperties);
				this.grdPresDetail.RootTable.Groups.Clear();
				if (this.chkHienthithuoctheonhom.Checked)
				{
					GridEXColumn column = this.grdPresDetail.RootTable.Columns["ma_loaithuoc"];
					GridEXGroup group = new GridEXGroup(column)
					{
						GroupPrefix = "Loại " + ((this.KIEU_THUOC_VT == "THUOC") ? "thuốc" : "vật tư") + " :"
					};
					this.grdPresDetail.RootTable.Groups.Add(group);
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600111E RID: 4382 RVA: 0x0021408C File Offset: 0x0021228C
		private void chkNgayTaiKham_CheckedChanged(object sender, EventArgs e)
		{
			this.dtNgayKhamLai.Enabled = this.chkNgayTaiKham.Checked;
		}

		// Token: 0x0600111F RID: 4383 RVA: 0x002140A8 File Offset: 0x002122A8
		private void chkSaveAndPrint_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				PropertyLib._MayInProperties.InDonthuocsaukhiluu = this.chkSaveAndPrint.Checked;
				PropertyLib.SaveProperty(PropertyLib._MayInProperties);
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi lưu trạng thái-->" + ex.Message);
			}
		}

		// Token: 0x06001120 RID: 4384 RVA: 0x00214108 File Offset: 0x00212308
		private void chkSaveAndPrint_CheckedChanged_1(object sender, EventArgs e)
		{
		}

		// Token: 0x06001121 RID: 4385 RVA: 0x0021410C File Offset: 0x0021230C
		private void ClearControl()
		{
			this.txtdrug.Clear();
			this.txtDonViDung.Clear();
			this.txtVitritiem.Clear();
			this.txtLoaivacxin.Clear();
			this.txtLieuluong.Clear();
			this.txtMuithu.Clear();
			this.chkHennhaclai.Checked = false;
			this.txtMota.Clear();
			this.txtSoluong.Text = "1";
			this.txtChiDanDungThuoc.Clear();
			this.ModifyButton();
		}

		// Token: 0x06001122 RID: 4386 RVA: 0x002141A0 File Offset: 0x002123A0
		private void cmdAddDetail_Click(object sender, EventArgs e)
		{
			try
			{
				if (Utility.Int32Dbnull(this.txtBacsi.MyID, -1) <= 0)
				{
					Utility.SetMsg(this.lblMsg, "Bạn cần chọn bác sĩ chỉ định trước khi thực hiện kê đơn thuốc", true);
					this.txtBacsi.Focus();
				}
				else
				{
					if (this.objPhieudieutriNoitru != null)
					{
						if (this.dtpCreatedDate.Value.Date > this.objPhieudieutriNoitru.NgayDieutri.Value.Date)
						{
							Utility.ShowMsg("Ngày kê đơn phải <= " + this.objPhieudieutriNoitru.NgayDieutri.Value.ToString("dd/MM/yyyy"));
							return;
						}
					}
					this.AddPreDetail();
					this.Manual = true;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06001123 RID: 4387 RVA: 0x002142AC File Offset: 0x002124AC
		private void cmdCauHinh_Click(object sender, EventArgs e)
		{
			new frm_Properties(PropertyLib._ThamKhamProperties).ShowDialog();
			this.CauHinh();
		}

		// Token: 0x06001124 RID: 4388 RVA: 0x002142C8 File Offset: 0x002124C8
		private void cmdDelete_Click(object sender, EventArgs e)
		{
			try
			{
				this.setMsg(this.lblMsg, "", false);
				if (this.grdPresDetail.GetCheckedRows().Length <= 0)
				{
					this.setMsg(this.lblMsg, "Bạn phải chọn " + ((this.KIEU_THUOC_VT == "THUOC") ? "thuốc" : "vật tư") + " để xóa", true);
					this.grdPresDetail.Focus();
				}
				else
				{
					string text = "";
					List<int> idChitiet = this.GetIdChitiet(Utility.Int32Dbnull(this.grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.IdThuoc].Value, -1), Utility.DecimaltoDbnull(this.grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.DonGia].Value, -1), ref text);
					foreach (GridEXRow gridEXRow in this.grdPresDetail.GetCheckedRows())
					{
						int num = Utility.Int32Dbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.IdChitietdonthuoc].Value, -1);
						if (num > 0 && new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(num).And(KcbDonthuocChitiet.Columns.TrangthaiThanhtoan).IsEqualTo(1).GetRecordCount() > 0)
						{
							this.setMsg(this.lblMsg, "Bản ghi đã thanh toán, bạn không thể xóa", true);
							this.grdPresDetail.Focus();
							return;
						}
					}
					if (!PropertyLib._ThamKhamProperties.Hoitruockhixoathuoc || Utility.AcceptQuestion("Bạn Có muốn xóa các " + ((this.KIEU_THUOC_VT == "THUOC") ? "thuốc" : "vật tư") + " đang chọn hay không?", "thông báo xóa", true))
					{
						foreach (GridEXRow gridEXRow in this.grdPresDetail.GetCheckedRows())
						{
							int num = Utility.Int32Dbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.IdChitietdonthuoc].Value, -1);
							if (num > 0)
							{
								this._KEDONTHUOC.XoaChitietDonthuoc(num);
								THU_VIEN_CHUNG.Log(base.Name, globalVariables.UserName, string.Format("Xóa vắc xin có mã {2} của có mã lượt khám là: {0}, và mã bệnh nhân là {1}", this.objLuotkham.MaLuotkham, this.objLuotkham.IdBenhnhan, idChitiet), action.Delete, "UI");
							}
							gridEXRow.Delete();
							this.grdPresDetail.UpdateData();
							this.DeletefromDatatable(idChitiet);
							this.m_dtDonthuocChitiet.AcceptChanges();
						}
						this.m_dtDonthuocChitiet.AcceptChanges();
						this.m_blnCancel = false;
						this.UpdateDataWhenChanged();
					}
				}
			}
			catch (Exception ex)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg(ex.ToString());
				}
			}
			finally
			{
				if (this.grdPresDetail.RowCount <= 0)
				{
					this.em_Action = action.Insert;
				}
			}
		}

		// Token: 0x06001125 RID: 4389 RVA: 0x00214648 File Offset: 0x00212848
		private void cmdDonThuocDaKe_Click(object sender, EventArgs e)
		{
			try
			{
			}
			catch (Exception ex)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg(ex.ToString());
				}
			}
		}

		// Token: 0x06001126 RID: 4390 RVA: 0x0021468C File Offset: 0x0021288C
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001127 RID: 4391 RVA: 0x00214696 File Offset: 0x00212896
		private void cmdPrintPres_Click(object sender, EventArgs e)
		{
			this.PrintPres(Utility.Int32Dbnull(this.txtPres_ID.Text));
		}

		// Token: 0x06001128 RID: 4392 RVA: 0x002146B0 File Offset: 0x002128B0
		private void cmdSavePres_Click(object sender, EventArgs e)
		{
			try
			{
				this.cmdSavePres.Enabled = false;
				this.isSaved = true;
				if (Utility.Int32Dbnull(this.txtBacsi.MyID, -1) <= 0)
				{
					Utility.SetMsg(this.lblMsg, "Bạn cần chọn bác sĩ chỉ định trước khi thực hiện kê đơn thuốc", true);
					this.txtBacsi.Focus();
				}
				else
				{
					if (this.objPhieudieutriNoitru != null)
					{
						if (this.dtpCreatedDate.Value.Date > this.objPhieudieutriNoitru.NgayDieutri.Value.Date)
						{
							Utility.ShowMsg("Ngày kê đơn phải <= " + this.objPhieudieutriNoitru.NgayDieutri.Value.ToString("dd/MM/yyyy"));
							this.dtpCreatedDate.Focus();
							return;
						}
					}
					if (this.grdPresDetail.RowCount <= 0)
					{
						this.setMsg(this.lblMsg, "Hiện chưa Có bản ghi nào để thực hiện  lưu lại", true);
						this.txtdrug.Focus();
						this.txtdrug.SelectAll();
					}
					else
					{
						List<KcbDonthuocChitiet> changedData = this.GetChangedData();
						this.PerformAction((changedData == null) ? new List<KcbDonthuocChitiet>().ToArray() : changedData.ToArray());
					}
				}
			}
			catch
			{
			}
			finally
			{
				this.cmdSavePres.Enabled = true;
				this.Manual = false;
				this.hasChanged = false;
				base.Close();
			}
		}

		// Token: 0x06001129 RID: 4393 RVA: 0x0021486C File Offset: 0x00212A6C
		private void cmdUpdateChiDan_Click(object sender, EventArgs e)
		{
			this.UpdateChiDanThem();
		}

		// Token: 0x0600112A RID: 4394 RVA: 0x00214878 File Offset: 0x00212A78
		private void Create_ChandoanKetluan()
		{
			if (Utility.DoTrim(this.txtTenBenhChinh.Text) != "" || this.grd_ICD.GetDataRows().Length > 0 || Utility.DoTrim(this.txtChanDoan.Text) != "")
			{
				if (this._KcbChandoanKetluan == null)
				{
					this._KcbChandoanKetluan = new KcbChandoanKetluan();
				}
				this._KcbChandoanKetluan.IdKham = (long)this.id_kham;
				this._KcbChandoanKetluan.MaLuotkham = this.objLuotkham.MaLuotkham;
				this._KcbChandoanKetluan.IdBenhnhan = this.objLuotkham.IdBenhnhan;
				this._KcbChandoanKetluan.MabenhChinh = Utility.sDbnull(this.txtMaBenhChinh.Text, "");
				if (Utility.Int16Dbnull(this.txtBacsi.MyID, -1) > 0)
				{
					this._KcbChandoanKetluan.IdBacsikham = Utility.Int16Dbnull(this.txtBacsi.MyID, -1);
				}
				else
				{
					this._KcbChandoanKetluan.IdBacsikham = globalVariables.gv_intIDNhanvien;
				}
				this._KcbChandoanKetluan.MabenhPhu = Utility.sDbnull(this.GetDanhsachBenhphu().ToString(), "");
				if (this._KcbChandoanKetluan.IsNew)
				{
					this._KcbChandoanKetluan.NgayTao = this.dtpCreatedDate.Value;
					this._KcbChandoanKetluan.NguoiTao = globalVariables.UserName;
					this._KcbChandoanKetluan.IpMaytao = globalVariables.gv_strIPAddress;
					this._KcbChandoanKetluan.TenMaytao = globalVariables.gv_strComputerName;
				}
				else
				{
					this._KcbChandoanKetluan.NgaySua = new DateTime?(this.dtpCreatedDate.Value);
					this._KcbChandoanKetluan.NguoiSua = globalVariables.UserName;
					this._KcbChandoanKetluan.IpMaysua = globalVariables.gv_strIPAddress;
					this._KcbChandoanKetluan.TenMaysua = globalVariables.gv_strComputerName;
				}
				this._KcbChandoanKetluan.NgayChandoan = this.dtpCreatedDate.Value;
				this._KcbChandoanKetluan.IdBacsikham = globalVariables.gv_intIDNhanvien;
				this._KcbChandoanKetluan.Chandoan = Utility.ReplaceString(this.txtChanDoan.Text);
				this._KcbChandoanKetluan.Noitru = (byte)this.noitru;
			}
			else
			{
				this._KcbChandoanKetluan = null;
			}
		}

		// Token: 0x0600112B RID: 4395 RVA: 0x00214AE8 File Offset: 0x00212CE8
		private KcbDonthuocChitiet[] CreateArrayPresDetail()
		{
			this._temp = ActionResult.Success;
			int num = 0;
			KcbDonthuocChitiet[] array = new KcbDonthuocChitiet[this.m_dtDonthuocChitiet.DefaultView.Count];
			try
			{
				foreach (object obj in this.m_dtDonthuocChitiet.DefaultView)
				{
					DataRowView dataRowView = (DataRowView)obj;
					long value = Utility.Int64Dbnull(dataRowView[KcbDonthuocChitiet.Columns.IdThuockho], -1);
					decimal num2 = CommonLoadDuoc.SoLuongTonTrongKho(-1L, Utility.Int32Dbnull(dataRowView[KcbDonthuocChitiet.Columns.IdKho], -1), (int)Utility.Int16Dbnull(dataRowView[KcbDonthuocChitiet.Columns.IdThuoc], -1), Utility.Int64Dbnull(dataRowView[KcbDonthuocChitiet.Columns.IdThuockho], -1), new int?(Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KIEMTRATHUOC_CHOXACNHAN", "1", false), 1)), Utility.ByteDbnull(this.objLuotkham.Noitru, 0));
					if (this.em_Action == action.Update)
					{
						decimal d = 0m;
						KcbDonthuocChitiet kcbDonthuocChitiet = new Select(new TableSchema.TableColumn[]
						{
							KcbDonthuocChitiet.SoLuongColumn
						}).From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.IdChitietdonthuocColumn).IsEqualTo(Utility.Int32Dbnull(dataRowView[KcbDonthuocChitiet.Columns.IdChitietdonthuoc], -1)).ExecuteSingle<KcbDonthuocChitiet>();
						if (kcbDonthuocChitiet != null)
						{
							d = kcbDonthuocChitiet.SoLuong;
						}
						num2 += d;
					}
					if (Utility.Int32Dbnull(dataRowView[KcbDonthuocChitiet.Columns.SoLuong], 0) > num2)
					{
						Utility.ShowMsg(string.Format(string.Concat(new string[]
						{
							"Số lượng ",
							(this.KIEU_THUOC_VT == "THUOC") ? "thuốc" : "vật tư",
							" {0}({1}) vượt quá số lượng tồn trong kho{2}({3}) \nBạn cần chỉnh lại số lượng ",
							(this.KIEU_THUOC_VT == "THUOC") ? "thuốc" : "vật tư",
							"!"
						}), new object[]
						{
							Utility.sDbnull(dataRowView[DmucThuoc.Columns.TenThuoc], "").ToString(),
							Utility.Int32Dbnull(dataRowView[KcbDonthuocChitiet.Columns.SoLuong], 0).ToString(),
							Utility.sDbnull(dataRowView[TDmucKho.Columns.TenKho], "").ToString(),
							num2.ToString()
						}));
						this._temp = ActionResult.NotEnoughDrugInStock;
						return null;
					}
					array[num] = new KcbDonthuocChitiet();
					array[num].IdDonthuoc = this.IdDonthuoc;
					array[num].IdChitietdonthuoc = (long)Utility.Int32Dbnull(dataRowView[KcbDonthuocChitiet.Columns.IdChitietdonthuoc], -1);
					array[num].IdBenhnhan = new long?(this.objLuotkham.IdBenhnhan);
					array[num].MaLuotkham = this.objLuotkham.MaLuotkham;
					array[num].IdKho = new int?(Utility.Int32Dbnull(dataRowView[KcbDonthuocChitiet.Columns.IdKho], -1));
					array[num].IdThuoc = (int)Utility.Int16Dbnull(dataRowView[KcbDonthuocChitiet.Columns.IdThuoc], -1);
					array[num].TrangthaiThanhtoan = new byte?(Utility.ByteDbnull(dataRowView[KcbDonthuocChitiet.Columns.TrangthaiThanhtoan], 0));
					array[num].SttIn = new short?(Utility.Int16Dbnull(dataRowView[KcbDonthuocChitiet.Columns.SttIn], 1));
					array[num].TrangthaiHuy = new byte?(0);
					array[num].IdThuockho = new long?(value);
					array[num].GiaNhap = new decimal?(Utility.DecimaltoDbnull(dataRowView[KcbDonthuocChitiet.Columns.GiaNhap], -1));
					array[num].GiaBan = new decimal?(Utility.DecimaltoDbnull(dataRowView[KcbDonthuocChitiet.Columns.GiaBan], -1));
					array[num].Vat = new decimal?(Utility.DecimaltoDbnull(dataRowView[KcbDonthuocChitiet.Columns.Vat], -1));
					array[num].SoLo = Utility.sDbnull(dataRowView[KcbDonthuocChitiet.Columns.SoLo], -1);
					array[num].MaNhacungcap = Utility.sDbnull(dataRowView[KcbDonthuocChitiet.Columns.MaNhacungcap], -1);
					array[num].NgayHethan = Utility.ConvertDate(dataRowView["sNgayhethan"].ToString()).Date;
					array[num].SoluongHuy = new int?(0);
					array[num].TuTuc = new byte?(Utility.ByteDbnull(dataRowView[KcbDonthuocChitiet.Columns.TuTuc], 0));
					array[num].SoLuong = Utility.Int32Dbnull(dataRowView[KcbDonthuocChitiet.Columns.SoLuong], 0);
					array[num].DonGia = Utility.DecimaltoDbnull(dataRowView[KcbDonthuocChitiet.Columns.DonGia], 0);
					array[num].PhuThu = new decimal?(Utility.Int16Dbnull(dataRowView[KcbDonthuocChitiet.Columns.PhuThu], 0));
					array[num].MotaThem = Utility.sDbnull(dataRowView[KcbDonthuocChitiet.Columns.MotaThem], "");
					array[num].ChidanThem = Utility.sDbnull(dataRowView[KcbDonthuocChitiet.Columns.ChidanThem], "");
					array[num].CachDung = Utility.sDbnull(dataRowView[KcbDonthuocChitiet.Columns.CachDung], "");
					array[num].DonviTinh = Utility.sDbnull(dataRowView[KcbDonthuocChitiet.Columns.DonviTinh], "");
					array[num].SolanDung = Utility.sDbnull(dataRowView[KcbDonthuocChitiet.Columns.SolanDung], null);
					array[num].SoluongDung = Utility.sDbnull(dataRowView[KcbDonthuocChitiet.Columns.SoluongDung], null);
					array[num].SluongMua = new decimal?(0m);
					array[num].SluongLinh = new decimal?(0m);
					array[num].TrangThai = new byte?(0);
					array[num].TrangthaiBhyt = new byte?(1);
					array[num].IdThanhtoan = new int?(-1);
					array[num].IdGoi = new int?(this.id_goidv);
					array[num].TrongGoi = new byte?(this.trong_goi);
					array[num].NgayTao = new DateTime?(globalVariables.SysDate);
					array[num].NguoiTao = globalVariables.UserName;
					array[num].MaDoituongKcb = Utility.sDbnull(this.MaDoiTuong);
					array[num].PtramBhyt = ((this.objLuotkham.TrangthaiNoitru <= 0) ? this.objLuotkham.PtramBhyt : this.objLuotkham.PtramBhytGoc);
					array[num].PtramBhytGoc = this.objLuotkham.PtramBhytGoc;
					if (Utility.Int32Dbnull(dataRowView[KcbDonthuocChitiet.Columns.TuTuc], 0) == 0)
					{
						decimal num3;
						if (this.objLuotkham.DungTuyen == 1)
						{
							num3 = Utility.DecimaltoDbnull(dataRowView[KcbDonthuocChitiet.Columns.DonGia], 0) * (Utility.DecimaltoDbnull(this.objLuotkham.PtramBhyt, 0) / 100m);
						}
						else if (this.objLuotkham.TrangthaiNoitru <= 0)
						{
							num3 = Utility.DecimaltoDbnull(dataRowView[KcbDonthuocChitiet.Columns.DonGia], 0) * (Utility.DecimaltoDbnull(this.objLuotkham.PtramBhyt, 0) / 100m);
						}
						else
						{
							num3 = Utility.DecimaltoDbnull(dataRowView[KcbDonthuocChitiet.Columns.DonGia], 0) * (Utility.DecimaltoDbnull(this.objLuotkham.PtramBhytGoc, 0) / 100m) * (this.BHYT_PTRAM_TRAITUYENNOITRU / 100m);
						}
						decimal value2 = Utility.DecimaltoDbnull(dataRowView[KcbDonthuocChitiet.Columns.DonGia], 0) - num3;
						array[num].BhytChitra = new decimal?(num3);
						array[num].BnhanChitra = new decimal?(value2);
					}
					else
					{
						array[num].BhytChitra = new decimal?(0m);
						array[num].BnhanChitra = new decimal?(Utility.DecimaltoDbnull(dataRowView[KcbDonthuocChitiet.Columns.DonGia], 0));
						array[num].PtramBhyt = new decimal?(0m);
					}
					if (this.objLuotkham.MaDoituongKcb == "BHYT")
					{
					}
					num++;
				}
			}
			catch (Exception)
			{
			}
			return array;
		}

		// Token: 0x0600112C RID: 4396 RVA: 0x0021543C File Offset: 0x0021363C
		private KcbDonthuoc CreateNewPres()
		{
			KcbDonthuoc kcbDonthuoc = new KcbDonthuoc
			{
				MaLuotkham = Utility.sDbnull(this.objLuotkham.MaLuotkham, ""),
				IdBenhnhan = new long?((long)Utility.Int32Dbnull(this.objLuotkham.IdBenhnhan, -1)),
				MaKhoaThuchien = globalVariables.MA_KHOA_THIEN,
				LoidanBacsi = Utility.sDbnull(this.txtLoiDanBS.Text),
				TaiKham = Utility.sDbnull(this.txtKhamLai.Text)
			};
			if (this.chkNgayTaiKham.Checked)
			{
				kcbDonthuoc.NgayTaikham = new DateTime?(this.dtNgayKhamLai.Value);
			}
			else
			{
				kcbDonthuoc.NgayTaikham = null;
			}
			kcbDonthuoc.NgayKedon = this.dtpCreatedDate.Value;
			kcbDonthuoc.MaDoituongKcb = this.MaDoiTuong;
			kcbDonthuoc.IdLichsuDoituongKcb = this.objLuotkham.IdLichsuDoituongKcb;
			kcbDonthuoc.MatheBhyt = this.objLuotkham.MatheBhyt;
			kcbDonthuoc.TenDonthuoc = THU_VIEN_CHUNG.TaoTenDonthuoc(this.objLuotkham.MaLuotkham, Utility.Int32Dbnull(this.objLuotkham.IdBenhnhan, -1));
			this.objRegExam = new Select().From(KcbDangkyKcb.Schema).Where(KcbDangkyKcb.Columns.IdKham).IsEqualTo(this.id_kham).ExecuteSingle<KcbDangkyKcb>();
			if (this.objRegExam != null)
			{
				kcbDonthuoc.IdKhoadieutri = new int?((int)Utility.Int16Dbnull(this.objRegExam.IdKhoakcb));
				kcbDonthuoc.IdPhongkham = new short?(Utility.Int16Dbnull(this.objRegExam.IdPhongkham));
				kcbDonthuoc.IdGiuongNoitru = new short?(-1);
			}
			else
			{
				kcbDonthuoc.IdKhoadieutri = new int?((int)globalVariables.idKhoatheoMay);
				kcbDonthuoc.IdPhongkham = new short?(globalVariables.idKhoatheoMay);
				kcbDonthuoc.IdGiuongNoitru = new short?(-1);
			}
			kcbDonthuoc.IdGoi = new int?(this.id_goidv);
			kcbDonthuoc.TrongGoi = new byte?(this.trong_goi);
			if (this.objPhieudieutriNoitru != null)
			{
				kcbDonthuoc.IdPhieudieutri = new long?(this.objPhieudieutriNoitru.IdPhieudieutri);
				KcbDonthuoc kcbDonthuoc2 = kcbDonthuoc;
				short? idKhoanoitru = this.objPhieudieutriNoitru.IdKhoanoitru;
				kcbDonthuoc2.IdKhoadieutri = ((idKhoanoitru != null) ? new int?((int)idKhoanoitru.GetValueOrDefault()) : null);
				kcbDonthuoc.IdPhongkham = this.objPhieudieutriNoitru.IdKhoanoitru;
				kcbDonthuoc.IdBuongGiuong = this.objPhieudieutriNoitru.IdBuongGiuong;
				kcbDonthuoc.IdBuongNoitru = this.objLuotkham.IdBuong;
				kcbDonthuoc.IdGiuongNoitru = this.objLuotkham.IdGiuong;
			}
			kcbDonthuoc.TrangthaiThanhtoan = 0;
			kcbDonthuoc.IdBacsiChidinh = new short?(Utility.Int16Dbnull(this.txtBacsi.MyID, globalVariables.gv_intIDNhanvien));
			kcbDonthuoc.TrangThai = 0;
			kcbDonthuoc.NguoiTao = globalVariables.UserName;
			kcbDonthuoc.NgayTao = globalVariables.SysDate;
			kcbDonthuoc.IdDonthuocthaythe = new long?(-1L);
			kcbDonthuoc.IdKham = new long?((long)this.id_kham);
			kcbDonthuoc.NgayTao = globalVariables.SysDate;
			kcbDonthuoc.NguoiTao = globalVariables.UserName;
			kcbDonthuoc.Noitru = new byte?((byte)this.noitru);
			kcbDonthuoc.KieuDonthuoc = new byte?(3);
			kcbDonthuoc.KieuThuocvattu = this.KIEU_THUOC_VT;
			if (this.em_Action == action.Update)
			{
				kcbDonthuoc.IdDonthuoc = (long)Utility.Int32Dbnull(this.txtPres_ID.Text, -1);
				kcbDonthuoc.NguoiSua = globalVariables.UserName;
				kcbDonthuoc.NgaySua = new DateTime?(globalVariables.SysDate);
				kcbDonthuoc.IpMaysua = globalVariables.gv_strIPAddress;
				kcbDonthuoc.TenMaysua = globalVariables.gv_strComputerName;
				kcbDonthuoc.IsNew = false;
				kcbDonthuoc.MarkOld();
			}
			else
			{
				kcbDonthuoc.IpMaytao = globalVariables.gv_strIPAddress;
				kcbDonthuoc.TenMaytao = globalVariables.gv_strComputerName;
			}
			return kcbDonthuoc;
		}

		// Token: 0x0600112D RID: 4397 RVA: 0x00215860 File Offset: 0x00213A60
		private void CreateViewTable()
		{
			try
			{
				this.m_dtDonthuocChitiet_View = this.m_dtDonthuocChitiet.Clone();
				foreach (object obj in this.m_dtDonthuocChitiet.Rows)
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
						Utility.sDbnull(dataRow[KcbDonthuocChitiet.Columns.DonGia], "-1")
					}));
					if (array.Length <= 0)
					{
						dataRow["TT_KHONG_PHUTHU"] = Utility.Int32Dbnull(dataRow[KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.DonGia]);
						dataRow["TT"] = Utility.Int32Dbnull(dataRow[KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.DonGia]) + Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.PhuThu]));
						dataRow["TT_BHYT"] = Utility.Int32Dbnull(dataRow[KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.BhytChitra]);
						dataRow["TT_BN"] = Utility.Int32Dbnull(dataRow[KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.BnhanChitra], 0) + Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.PhuThu], 0));
						dataRow["TT_PHUTHU"] = Utility.Int32Dbnull(dataRow[KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.PhuThu], 0);
						dataRow["TT_BN_KHONG_PHUTHU"] = Utility.Int32Dbnull(dataRow[KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.BnhanChitra], 0);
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
				this.m_dtDonthuocChitiet_View.AcceptChanges();
				Utility.SetDataSourceForDataGridEx_Basic(this.grdPresDetail, this.m_dtDonthuocChitiet_View, false, true, "1=1", KcbDonthuocChitiet.Columns.SttIn);
			}
			catch
			{
			}
		}

		// Token: 0x0600112E RID: 4398 RVA: 0x00215E1C File Offset: 0x0021401C
		private void DeletefromDatatable(List<int> lstIdChitietDonthuoc)
		{
			try
			{
				Func<DataRow, bool> predicate = (DataRow q) => lstIdChitietDonthuoc.Contains(Utility.Int32Dbnull(q[KcbDonthuocChitiet.Columns.IdChitietdonthuoc]));
				DataRow[] array = this.m_dtDonthuocChitiet.Select("1=1").AsEnumerable<DataRow>().Where(predicate).ToArray<DataRow>();
				for (int i = 0; i <= array.Length - 1; i++)
				{
					this.m_dtDonthuocChitiet.Rows.Remove(array[i]);
				}
				this.m_dtDonthuocChitiet.AcceptChanges();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x0600112F RID: 4399 RVA: 0x00215F4C File Offset: 0x0021414C
		private void DeletefromDatatable(List<int> lstDeleteId, int lastdetailid, int soluong)
		{
			Func<DataRow, bool> func = null;
			Func<DataRow, bool> func2 = null;
			try
			{
				if (func == null)
				{
					func = ((DataRow q) => Utility.Int32Dbnull(q[KcbDonthuocChitiet.Columns.IdChitietdonthuoc]) == lastdetailid);
				}
				DataRow[] array = this.m_dtDonthuocChitiet.Select("1=1").AsEnumerable<DataRow>().Where(func).ToArray<DataRow>();
				for (int i = 0; i <= array.Length - 1; i++)
				{
					if (soluong <= 0)
					{
						this.m_dtDonthuocChitiet.Rows.Remove(array[i]);
					}
					else
					{
						array[i][KcbDonthuocChitiet.Columns.SoLuong] = soluong;
					}
				}
				if (func2 == null)
				{
					func2 = ((DataRow q) => lstDeleteId.Contains(Utility.Int32Dbnull(q[KcbDonthuocChitiet.Columns.IdChitietdonthuoc], 0)));
				}
				array = this.m_dtDonthuocChitiet.Select("1=1").AsEnumerable<DataRow>().Where(func2).ToArray<DataRow>();
				for (int i = 0; i <= array.Length - 1; i++)
				{
					this.m_dtDonthuocChitiet.Rows.Remove(array[i]);
				}
				this.m_dtDonthuocChitiet.AcceptChanges();
			}
			catch
			{
			}
		}

		// Token: 0x06001130 RID: 4400 RVA: 0x002160C0 File Offset: 0x002142C0
		private void DSACH_ICD(EditBox tEditBox, string LOAITIMKIEM, int CP)
		{
			try
			{
				this.Selected = false;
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
					else if (CP == 1)
					{
						this.txtMaBenhphu.Text = Utility.sDbnull(array[0][DmucBenh.Columns.MaBenh], "");
						this.hasMorethanOne = false;
						this.txtMaBenhphu_TextChanged(this.txtMaBenhphu, new EventArgs());
						this.txtMaBenhphu_KeyDown(this.txtMaBenhphu, new KeyEventArgs(Keys.Return));
						this.Selected = false;
					}
				}
				else if (array.Length > 1)
				{
					frm_DanhSach_ICD frm_DanhSach_ICD = new frm_DanhSach_ICD(CP)
					{
						dt_ICD = array.CopyToDataTable<DataRow>()
					};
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
							this.txtMaBenhChinh_KeyDown(this.txtMaBenhChinh, new KeyEventArgs(Keys.Return));
							this.Selected = false;
						}
						else if (CP == 1)
						{
							if (lstSelectedRows.Count == 1)
							{
								this.isLike = false;
								this.txtMaBenhphu.Text = "";
								this.txtMaBenhphu.Text = Utility.sDbnull(lstSelectedRows[0].Cells[DmucBenh.Columns.MaBenh].Value, "");
								this.hasMorethanOne = false;
								this.txtMaBenhphu_TextChanged(this.txtMaBenhphu, new EventArgs());
								this.txtMaBenhphu_KeyDown(this.txtMaBenhphu, new KeyEventArgs(Keys.Return));
								this.Selected = false;
							}
							else
							{
								foreach (GridEXRow gridEXRow in lstSelectedRows)
								{
									this.isLike = false;
									this.txtMaBenhphu.Text = "";
									this.txtMaBenhphu.Text = Utility.sDbnull(gridEXRow.Cells[DmucBenh.Columns.MaBenh].Value, "");
									this.hasMorethanOne = false;
									this.txtMaBenhphu_TextChanged(this.txtMaBenhphu, new EventArgs());
									this.txtMaBenhphu_KeyDown(this.txtMaBenhphu, new KeyEventArgs(Keys.Return));
									this.Selected = false;
								}
								this.hasMorethanOne = true;
							}
						}
						tEditBox.Focus();
					}
					else
					{
						this.hasMorethanOne = true;
						tEditBox.Focus();
					}
				}
				else
				{
					this.hasMorethanOne = true;
					tEditBox.SelectAll();
				}
			}
			catch
			{
			}
			finally
			{
				this.isLike = true;
			}
		}

		// Token: 0x06001131 RID: 4401 RVA: 0x00216534 File Offset: 0x00214734
		private void frm_KCB_KeVacxin_Tiemchung_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (!this.isSaved)
			{
				List<KcbDonthuocChitiet> changedData = this.GetChangedData();
				if (changedData != null && changedData.Count > 0 && Utility.AcceptQuestion(string.Concat(new string[]
				{
					"Bạn đã thay đổi đơn ",
					(this.KIEU_THUOC_VT == "THUOC") ? "thuốc" : "vật tư",
					" nhưng chưa lưu lại. Bạn Có muốn lưu đơn ",
					(this.KIEU_THUOC_VT == "THUOC") ? "thuốc" : "vật tư",
					" trước khi thoát hay không? Nhấn Yes để lưu đơn ",
					(this.KIEU_THUOC_VT == "THUOC") ? "thuốc" : "vật tư",
					". Nhấn No để không lưu đơn ",
					(this.KIEU_THUOC_VT == "THUOC") ? "thuốc" : "vật tư"
				}), "Cảnh báo", true))
				{
					this.cmdSavePres_Click(this.cmdSavePres, new EventArgs());
				}
			}
		}

		// Token: 0x06001132 RID: 4402 RVA: 0x0021664C File Offset: 0x0021484C
		private void frm_KCB_KeVacxin_Tiemchung_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.Control && e.KeyCode == Keys.F11)
			{
				Utility.ShowMsg(base.ActiveControl.Name);
			}
			if (e.KeyCode == Keys.F4 || (e.Control && e.KeyCode == Keys.P))
			{
				this.cmdPrintPres.PerformClick();
			}
			if (e.KeyCode == Keys.A && e.Control)
			{
				this.cmdAddDetail.PerformClick();
			}
			if (e.KeyCode == Keys.S && e.Control)
			{
				this.cmdSavePres.PerformClick();
			}
			if (e.KeyCode == Keys.F3)
			{
				this.txtdrug.Focus();
				this.txtdrug.SelectAll();
			}
			if ((!e.Shift && !e.Alt) || e.KeyCode != Keys.S)
			{
				if (e.KeyCode == Keys.Return)
				{
					if (this.uiTabPage1.ActiveControl != null && this.uiTabPage1.ActiveControl.Name == this.txtMaBenhphu.Name)
					{
						return;
					}
					SendKeys.Send("{TAB}");
				}
				if (e.KeyCode == Keys.F5)
				{
					this.cboStock_SelectedIndexChanged(this.cboStock, new EventArgs());
				}
				if (e.KeyCode == Keys.Escape)
				{
					this.cmdExit_Click(this.cmdExit, new EventArgs());
				}
			}
		}

		// Token: 0x06001133 RID: 4403 RVA: 0x00216810 File Offset: 0x00214A10
		private void frm_KCB_KeVacxin_Tiemchung_Load(object sender, EventArgs e)
		{
			try
			{
				this.chkAdditional.Checked = this.forced2Add;
				this.chkAdditional.Visible = (!this.forced2Add && this.objLuotkham.TrangthaiNoitru > 0);
				this.txtptramdauthe.Visible = (this.objLuotkham.IdLoaidoituongKcb == 0);
				this.lblphantramdauthe.Visible = (this.objLuotkham.IdLoaidoituongKcb == 0);
				this.pnlChandoanNgoaitru.Visible = (this.objLuotkham.TrangthaiNoitru <= 0);
				this.m_dtDulieuTiemchungBN = KCB_KEDONTHUOC.KcbThamkhamDulieuTiemchungTheoBenhnhan(this.objLuotkham.IdBenhnhan);
				this.m_dtqheCamchidinhChungphieu = new Select().From(QheCamchidinhChungphieu.Schema).Where(QheCamchidinhChungphieu.Columns.Loai).IsEqualTo(1).ExecuteDataSet().Tables[0];
				this.BHYT_PTRAM_TRAITUYENNOITRU = Utility.DecimaltoDbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_PTRAM_TRAITUYENNOITRU", "0", false), 0m);
				this.m_intKieudonthuoc = ((this.KIEU_THUOC_VT == "THUOC") ? 2 : 1);
				this.txtCachDung.LOAI_DANHMUC = ((this.KIEU_THUOC_VT == "THUOC") ? "CDDT" : "CHIDAN_KEVATTU");
				this.AutoloadSaveAndPrintConfig();
				this.LayDanhsachBSKham();
				this.LayDanhsachKhoVacxin();
				this.LoadLaserPrinters();
				this.txtCachDung.Init();
				this.txtVitritiem.Init();
				this.txtLydotiem.Init();
				this.txtMota.Init();
				this.LayCongtiem();
				this.GetData();
				this.GetDataPresDetail();
				this.txtChanDoan.Init();
				this.LoadBenh();
				this.mnuThuoctutuc.Visible = THU_VIEN_CHUNG.IsBaoHiem(this.objLuotkham.IdLoaidoituongKcb);
				this.chkTutuc.Visible = THU_VIEN_CHUNG.IsBaoHiem(this.objLuotkham.IdLoaidoituongKcb);
				if (!this.chkTutuc.Visible)
				{
					this.chkTutuc.Checked = false;
				}
				this.MaDoiTuong = this.objLuotkham.MaDoituongKcb;
				if (this._KcbChandoanKetluan == null)
				{
					this._KcbChandoanKetluan = new KcbChandoanKetluan();
					this._KcbChandoanKetluan.IsNew = true;
				}
				else
				{
					this._KcbChandoanKetluan.IsNew = false;
					this._KcbChandoanKetluan.MarkOld();
				}
				bool flag = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KEDONTHUOC_SUDUNGLUOI", "0", true), 0) == 1;
				if (!flag)
				{
					flag = PropertyLib._AppProperties.GridView;
				}
				this.txtdrug.GridView = flag;
				this.isLoaded = true;
				this.AllowTextChanged = true;
				this.blnHasLoaded = true;
				if (this.em_Action == action.Insert)
				{
					if (this.KIEU_THUOC_VT == "THUOC")
					{
						globalVariables.KHOKEDON = PropertyLib._ThamKhamProperties.IDKho;
					}
					else
					{
						globalVariables.KHOKEDON = PropertyLib._ThamKhamProperties.IDKhoVT;
					}
					if (this.dtStockList.Select(TDmucKho.Columns.IdKho + "= " + globalVariables.KHOKEDON).Length > 0)
					{
						this.cboStock.SelectedIndex = Utility.GetSelectedIndex(this.cboStock, globalVariables.KHOKEDON.ToString());
						this.cboStock_SelectedIndexChanged(this.cboStock, new EventArgs());
					}
					else
					{
						this.cboStock.SelectedIndex = -1;
					}
					if (this.cboStock.Items.Count == 0)
					{
						Utility.ShowMsg(string.Format("Bệnh nhân {0} thuộc đối tượng {1} chưa Có kho " + ((this.KIEU_THUOC_VT == "THUOC") ? "thuốc" : "vật tư") + " để kê đơn", this.txtPatientName.Text.Trim(), this.txtObjectName.Text.Trim()));
						base.Close();
					}
				}
				else if (this.m_dtDonthuocChitiet.Rows.Count > 0)
				{
					int num = Utility.Int32Dbnull(this.m_dtDonthuocChitiet.Rows[0]["id_kho"]);
					this.cboStock.SelectedValue = num;
					this.cboStock_SelectedIndexChanged(this.cboStock, new EventArgs());
				}
				this.grdPresDetail.RootTable.Groups.Clear();
				if (this.chkHienthithuoctheonhom.Checked)
				{
					GridEXColumn column = this.grdPresDetail.RootTable.Columns["ma_loaithuoc"];
					GridEXGroup group = new GridEXGroup(column)
					{
						GroupPrefix = (("Loại " + this.KIEU_THUOC_VT == "THUOC") ? "thuốc" : "vật tư : ")
					};
					this.grdPresDetail.RootTable.Groups.Add(group);
				}
				this.txtdrug.Focus();
				this.txtdrug.Select();
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
			finally
			{
			}
		}

		// Token: 0x06001134 RID: 4404 RVA: 0x00216DB4 File Offset: 0x00214FB4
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

		// Token: 0x06001135 RID: 4405 RVA: 0x00216FB8 File Offset: 0x002151B8
		private List<KcbDonthuocChitiet> GetChangedData()
		{
			List<KcbDonthuocChitiet> list = new List<KcbDonthuocChitiet>();
			this._temp = ActionResult.Success;
			KcbDonthuocChitiet[] array = new KcbDonthuocChitiet[this.m_dtDonthuocChitiet.DefaultView.Count];
			List<KcbDonthuocChitiet> result;
			try
			{
				foreach (object obj in this.m_dtDonthuocChitiet.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					long key = Utility.Int64Dbnull(dataRow[KcbDonthuocChitiet.Columns.IdThuockho], -1);
					if (this.lstChangeData.ContainsKey(key))
					{
						string value = this.lstChangeData[key].ToString();
						if (this.isChanged(value))
						{
							decimal num = CommonLoadDuoc.SoLuongTonTrongKho(-1L, Utility.Int32Dbnull(dataRow[KcbDonthuocChitiet.Columns.IdKho], -1), (int)Utility.Int16Dbnull(dataRow[KcbDonthuocChitiet.Columns.IdThuoc], -1), key, new int?(Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KIEMTRATHUOC_CHOXACNHAN", "1", false), 1)), Utility.ByteDbnull(this.objLuotkham.Noitru, 0));
							if (this.em_Action == action.Update)
							{
								decimal d = 0m;
								KcbDonthuocChitiet kcbDonthuocChitiet = new Select(new TableSchema.TableColumn[]
								{
									KcbDonthuocChitiet.SoLuongColumn
								}).From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.IdChitietdonthuocColumn).IsEqualTo(Utility.Int32Dbnull(dataRow[KcbDonthuocChitiet.Columns.IdChitietdonthuoc], -1)).ExecuteSingle<KcbDonthuocChitiet>();
								if (kcbDonthuocChitiet != null)
								{
									d = kcbDonthuocChitiet.SoLuong;
								}
								num += d;
							}
							if (Utility.Int32Dbnull(dataRow[KcbDonthuocChitiet.Columns.SoLuong], 0) > num)
							{
								Utility.ShowMsg(string.Format(string.Concat(new string[]
								{
									"Số lượng ",
									(this.KIEU_THUOC_VT == "THUOC") ? "thuốc" : "vật tư",
									" {0}({1}) vượt quá số lượng tồn trong kho{2}({3}) \nBạn cần chỉnh lại số lượng ",
									(this.KIEU_THUOC_VT == "THUOC") ? "thuốc" : "vật tư",
									"!"
								}), new object[]
								{
									Utility.sDbnull(dataRow[DmucThuoc.Columns.TenThuoc], "").ToString(),
									Utility.Int32Dbnull(dataRow[KcbDonthuocChitiet.Columns.SoLuong], 0).ToString(),
									Utility.sDbnull(dataRow[TDmucKho.Columns.TenKho], "").ToString(),
									num.ToString()
								}));
								this._temp = ActionResult.NotEnoughDrugInStock;
								return null;
							}
							this.hasChanged = true;
							list.Add(this.getNewItem(dataRow));
						}
					}
				}
				result = list;
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi lấy dữ liệu cập nhật đơn " + ((this.KIEU_THUOC_VT == "THUOC") ? "thuốc" : "vật tư") + ":\n" + ex.Message);
				result = null;
			}
			return result;
		}

		// Token: 0x06001136 RID: 4406 RVA: 0x00217360 File Offset: 0x00215560
		private string GetContainGuide()
		{
			string result;
			try
			{
				string text = "";
				text = text + this.txtCachDung.Text + " ";
				if (!string.IsNullOrEmpty(this.txtSoLuongDung.Text))
				{
					string text2 = text;
					text = string.Concat(new string[]
					{
						text2,
						"Mỗi ngày dùng ",
						this.txtSoLuongDung.Text.Trim(),
						" ",
						this.txtDonViDung.Text
					});
				}
				if (!string.IsNullOrEmpty(this.txtSolan.Text))
				{
					text = text + " chia làm  " + this.txtSolan.Text + " lần";
				}
				if (!string.IsNullOrEmpty(this.txtChiDanThem.Text))
				{
					text = text + ". " + this.txtChiDanThem.Text;
				}
				result = Utility.ReplaceString(text);
			}
			catch (Exception ex)
			{
				result = ex.ToString();
			}
			return result;
		}

		// Token: 0x06001137 RID: 4407 RVA: 0x0021747C File Offset: 0x0021567C
		private string GetDanhsachBenhphu()
		{
			StringBuilder stringBuilder = new StringBuilder("");
			string result;
			try
			{
				int num = 0;
				if (this.dt_ICD.Rows.Count > 0)
				{
					foreach (object obj in this.dt_ICD_PHU.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						if (num > 0)
						{
							stringBuilder.Append(",");
						}
						stringBuilder.Append(Utility.sDbnull(dataRow[DmucBenh.Columns.MaBenh], ""));
						num++;
					}
				}
				result = stringBuilder.ToString();
			}
			catch
			{
				result = "";
			}
			return result;
		}

		// Token: 0x06001138 RID: 4408 RVA: 0x00217578 File Offset: 0x00215778
		private void GetData()
		{
			if (this.objLuotkham != null)
			{
				this.txtSoBHYT.Text = Utility.sDbnull(this.objLuotkham.MatheBhyt);
				this.txtPtramBHYT.Text = ((this.objLuotkham.TrangthaiNoitru <= 0) ? Utility.sDbnull(this.objLuotkham.PtramBhyt, "0") : Utility.sDbnull(this.objLuotkham.PtramBhytGoc, "0")) + " %";
				this.txtptramdauthe.Text = Utility.sDbnull(this.objLuotkham.PtramBhytGoc, "0") + " %";
				this.txtAddress.Text = Utility.sDbnull(this.objLuotkham.DiaChi);
				this.txtdiachiBhyt.Text = Utility.sDbnull(this.objLuotkham.DiachiBhyt);
				DmucDoituongkcb dmucDoituongkcb = ReadOnlyRecord<DmucDoituongkcb>.FetchByID((int)this.objLuotkham.IdDoituongKcb);
				if (dmucDoituongkcb != null)
				{
					this.Giathuoc_quanhe = (Utility.ByteDbnull(dmucDoituongkcb.GiathuocQuanhe, 0) == 1);
					this.txtObjectName.Text = Utility.sDbnull(dmucDoituongkcb.TenDoituongKcb);
					this.chkTutuc.Visible = THU_VIEN_CHUNG.IsBaoHiem(dmucDoituongkcb.IdLoaidoituongKcb);
					this.chkTutuc.Checked = false;
					this.mnuThuoctutuc.Visible = THU_VIEN_CHUNG.IsBaoHiem(dmucDoituongkcb.IdLoaidoituongKcb);
				}
				KcbDanhsachBenhnhan kcbDanhsachBenhnhan = ReadOnlyRecord<KcbDanhsachBenhnhan>.FetchByID(this.objLuotkham.IdBenhnhan);
				if (kcbDanhsachBenhnhan != null)
				{
					this.txtSoDT.Text = Utility.sDbnull(kcbDanhsachBenhnhan.DienThoai);
					this.txtPatientName.Text = Utility.sDbnull(kcbDanhsachBenhnhan.TenBenhnhan);
					this.txtYearBirth.Text = Utility.sDbnull(kcbDanhsachBenhnhan.NamSinh);
					this.txtSex.Text = Utility.sDbnull(kcbDanhsachBenhnhan.GioiTinh);
				}
			}
		}

		// Token: 0x06001139 RID: 4409 RVA: 0x00217780 File Offset: 0x00215980
		private void GetDataPresDetail()
		{
			KcbDonthuoc kcbDonthuoc = ReadOnlyRecord<KcbDonthuoc>.FetchByID(Utility.Int32Dbnull(this.txtPres_ID.Text));
			if (kcbDonthuoc != null)
			{
				this.IdDonthuoc = (long)Utility.Int32Dbnull(kcbDonthuoc.IdDonthuoc);
				this.txtLoiDanBS.Text = Utility.sDbnull(kcbDonthuoc.LoidanBacsi);
				this.txtKhamLai.Text = Utility.sDbnull(kcbDonthuoc.TaiKham);
				this.txtBacsi.SetId(Utility.sDbnull(kcbDonthuoc.IdBacsiChidinh, ""));
				this.dtpCreatedDate.Value = kcbDonthuoc.NgayKedon;
				if (kcbDonthuoc.NgayTaikham != null)
				{
					this.chkNgayTaiKham.Checked = true;
					this.dtNgayKhamLai.Value = kcbDonthuoc.NgayTaikham.Value;
				}
			}
			else if (this.objPhieudieutriNoitru != null)
			{
				this.dtpCreatedDate.Value = this.objPhieudieutriNoitru.NgayDieutri.Value;
			}
			else
			{
				this.dtpCreatedDate.Value = globalVariables.SysDate;
			}
			this.m_dtDonthuocChitiet = this._KEDONTHUOC.Laythongtinchitietdonthuoc(this.IdDonthuoc);
			this.CreateViewTable();
			if (!this.m_dtDonthuocChitiet.Columns.Contains("CHON"))
			{
				this.m_dtDonthuocChitiet.Columns.Add("CHON", typeof(int));
			}
			this.UpdateDataWhenChanged();
		}

		// Token: 0x0600113A RID: 4410 RVA: 0x00217954 File Offset: 0x00215B54
		private List<int> GetIdChitiet(int id_thuoc, decimal don_gia, ref string s)
		{
			DataRow[] array = this.m_dtDonthuocChitiet.Select(string.Concat(new string[]
			{
				KcbDonthuocChitiet.Columns.IdThuoc,
				"=",
				id_thuoc.ToString(),
				"AND ",
				KcbDonthuocChitiet.Columns.DonGia,
				"=",
				don_gia.ToString()
			}));
			List<int> result;
			if (array.Length > 0)
			{
				IEnumerable<string> source = (from q in array.AsEnumerable<DataRow>()
				select Utility.sDbnull(q[KcbDonthuocChitiet.Columns.IdChitietdonthuoc])).Distinct<string>();
				s = string.Join(",", source.ToArray<string>());
				result = (from q in array.AsEnumerable<DataRow>()
				select Utility.Int32Dbnull(q[KcbDonthuocChitiet.Columns.IdChitietdonthuoc])).Distinct<int>().ToList<int>();
			}
			else
			{
				result = new List<int>();
			}
			return result;
		}

		// Token: 0x0600113B RID: 4411 RVA: 0x00217A4C File Offset: 0x00215C4C
		private void getInfor(int id_thuoc, ref string tenthuoc, ref string ten_donvitinh, ref string hoatchat, ref string DonviTinh, ref string ChidanThem, ref string MotaThem, ref string CachDung, ref string SoluongDung, ref string SolanDung)
		{
			try
			{
				DataRow[] array = this.m_dtDonthuocChitiet.Select("id_thuoc=" + id_thuoc.ToString());
				if (array.Length > 0)
				{
					tenthuoc = Utility.sDbnull(array[0][DmucThuoc.Columns.TenThuoc], "");
					ten_donvitinh = Utility.sDbnull(array[0]["ten_donvitinh"], "");
					DonviTinh = Utility.sDbnull(array[0][KcbDonthuocChitiet.Columns.DonviTinh], "");
					ChidanThem = Utility.sDbnull(array[0][KcbDonthuocChitiet.Columns.ChidanThem], "");
					MotaThem = Utility.sDbnull(array[0]["mota_them_chitiet"], "");
					hoatchat = Utility.sDbnull(array[0][DmucThuoc.Columns.HoatChat], "");
					CachDung = Utility.sDbnull(array[0][KcbDonthuocChitiet.Columns.CachDung], "");
					SoluongDung = Utility.sDbnull(array[0][KcbDonthuocChitiet.Columns.SoluongDung], "");
					SolanDung = Utility.sDbnull(array[0][KcbDonthuocChitiet.Columns.SolanDung], "");
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600113C RID: 4412 RVA: 0x00217BB4 File Offset: 0x00215DB4
		private int GetMaxSTT(DataTable dataTable)
		{
			int result;
			try
			{
				result = Utility.Int32Dbnull(dataTable.AsEnumerable().Max((DataRow c) => c.Field(KcbDonthuocChitiet.Columns.SttIn)), 0) + 1;
			}
			catch (Exception)
			{
				result = 1;
			}
			return result;
		}

		// Token: 0x0600113D RID: 4413 RVA: 0x00217C1C File Offset: 0x00215E1C
		private KcbDonthuocChitiet getNewItem(DataRow drv)
		{
			KcbDonthuocChitiet kcbDonthuocChitiet = new KcbDonthuocChitiet
			{
				IdDonthuoc = this.IdDonthuoc,
				IdChitietdonthuoc = (long)Utility.Int32Dbnull(drv[KcbDonthuocChitiet.Columns.IdChitietdonthuoc], -1),
				IdKham = new long?((long)this.id_kham),
				IdKho = new int?(Utility.Int32Dbnull(drv[KcbDonthuocChitiet.Columns.IdKho], -1)),
				IdThuoc = (int)Utility.Int16Dbnull(drv[KcbDonthuocChitiet.Columns.IdThuoc], -1),
				TrangthaiThanhtoan = new byte?(Utility.ByteDbnull(drv[KcbDonthuocChitiet.Columns.TrangthaiThanhtoan], 0)),
				SttIn = new short?(Utility.Int16Dbnull(drv[KcbDonthuocChitiet.Columns.SttIn], 1)),
				TrangthaiHuy = new byte?(0),
				IdThuockho = new long?((long)Utility.Int32Dbnull(drv[KcbDonthuocChitiet.Columns.IdThuockho], -1)),
				GiaNhap = new decimal?(Utility.DecimaltoDbnull(drv[KcbDonthuocChitiet.Columns.GiaNhap], -1)),
				GiaBan = new decimal?(Utility.DecimaltoDbnull(drv[KcbDonthuocChitiet.Columns.GiaBan], -1)),
				GiaBhyt = new decimal?(Utility.DecimaltoDbnull(drv[KcbDonthuocChitiet.Columns.GiaBhyt], -1)),
				Vat = new decimal?(Utility.DecimaltoDbnull(drv[KcbDonthuocChitiet.Columns.Vat], -1)),
				SoLo = Utility.sDbnull(drv[KcbDonthuocChitiet.Columns.SoLo], -1),
				SoDky = Utility.sDbnull(drv[KcbDonthuocChitiet.Columns.SoDky], ""),
				SoQdinhthau = Utility.sDbnull(drv[KcbDonthuocChitiet.Columns.SoQdinhthau], ""),
				MaNhacungcap = Utility.sDbnull(drv[KcbDonthuocChitiet.Columns.MaNhacungcap], -1),
				NgayHethan = Utility.ConvertDate(drv["sngay_hethan"].ToString()).Date,
				NgayNhap = new DateTime?(Utility.ConvertDate(drv["sngay_nhap"].ToString()).Date),
				SoluongHuy = new int?(0),
				SluongLinh = new decimal?(0m),
				SluongMua = new decimal?(Utility.DecimaltoDbnull(drv[KcbDonthuocChitiet.Columns.SluongMua], 0)),
				IdThanhtoan = new int?(-1),
				TrangthaiTonghop = new byte?(0),
				MadoituongGia = Utility.sDbnull(drv[KcbDonthuocChitiet.Columns.MadoituongGia], this.objLuotkham.MadoituongGia),
				TrangthaiChuyen = new byte?(0),
				IdGoi = new int?(-1),
				TrongGoi = new byte?(0),
				NguonThanhtoan = new byte?((this.noitru == 0) ? 0 : 1),
				TuTuc = new byte?(Utility.ByteDbnull(drv[KcbDonthuocChitiet.Columns.TuTuc], 0)),
				SoLuong = Utility.Int32Dbnull(drv[KcbDonthuocChitiet.Columns.SoLuong], 0),
				DonGia = Utility.DecimaltoDbnull(drv[KcbDonthuocChitiet.Columns.DonGia], 0),
				PhuThu = new decimal?(Utility.Int16Dbnull(drv[KcbDonthuocChitiet.Columns.PhuThu], 0)),
				PhuthuDungtuyen = new decimal?(Utility.Int16Dbnull(drv[KcbDonthuocChitiet.Columns.PhuthuDungtuyen], 0)),
				PhuthuTraituyen = new decimal?(Utility.Int16Dbnull(drv[KcbDonthuocChitiet.Columns.PhuthuTraituyen], 0)),
				MotaThem = Utility.sDbnull(drv[KcbDonthuocChitiet.Columns.MotaThem], ""),
				TrangthaiBhyt = new byte?(Utility.ByteDbnull(drv[KcbDonthuocChitiet.Columns.TuTuc], 0)),
				TrangThai = new byte?(0),
				ChidanThem = Utility.sDbnull(drv[KcbDonthuocChitiet.Columns.ChidanThem], ""),
				CachDung = Utility.sDbnull(drv[KcbDonthuocChitiet.Columns.CachDung], ""),
				DonviTinh = Utility.sDbnull(drv[KcbDonthuocChitiet.Columns.DonviTinh], ""),
				SolanDung = Utility.sDbnull(drv[KcbDonthuocChitiet.Columns.SolanDung], null),
				SoluongDung = Utility.sDbnull(drv[KcbDonthuocChitiet.Columns.SoluongDung], null),
				NgayTao = new DateTime?(globalVariables.SysDate),
				NguoiTao = globalVariables.UserName,
				BhytChitra = new decimal?(Utility.DecimaltoDbnull(drv[KcbDonthuocChitiet.Columns.BhytChitra], 0)),
				BnhanChitra = new decimal?(Utility.DecimaltoDbnull(drv[KcbDonthuocChitiet.Columns.BnhanChitra], 0)),
				PtramBhyt = new decimal?(Utility.DecimaltoDbnull(drv[KcbDonthuocChitiet.Columns.PtramBhyt], 0)),
				PtramBhytGoc = this.objLuotkham.PtramBhytGoc,
				MaDoituongKcb = Utility.sDbnull(drv[KcbDonthuocChitiet.Columns.MaDoituongKcb], "DV"),
				KieuBiendong = Utility.sDbnull(drv[KcbDonthuocChitiet.Columns.KieuBiendong], "EXP"),
				DaDung = new byte?(0),
				VitriTiem = Utility.sDbnull(drv[KcbDonthuocChitiet.Columns.VitriTiem], ""),
				NguoiTiem = new short?(Utility.Int16Dbnull(drv[KcbDonthuocChitiet.Columns.NguoiTiem], -1)),
				LydoTiemchung = Utility.sDbnull(drv[KcbDonthuocChitiet.Columns.LydoTiemchung], ""),
				MuiThu = new byte?(Utility.ByteDbnull(drv[KcbDonthuocChitiet.Columns.MuiThu], 1)),
				IpMaytao = globalVariables.gv_strIPAddress,
				TenMaytao = globalVariables.gv_strComputerName,
				IpMaysua = globalVariables.gv_strIPAddress,
				TenMaysua = globalVariables.gv_strComputerName
			};
			if (drv[KcbDonthuocChitiet.Columns.NgayhenMuiketiep] != null && drv[KcbDonthuocChitiet.Columns.NgayhenMuiketiep] != DBNull.Value)
			{
				kcbDonthuocChitiet.NgayhenMuiketiep = new DateTime?(Convert.ToDateTime(drv[KcbDonthuocChitiet.Columns.NgayhenMuiketiep]));
			}
			else
			{
				kcbDonthuocChitiet.NgayhenMuiketiep = null;
			}
			return kcbDonthuocChitiet;
		}

		// Token: 0x0600113E RID: 4414 RVA: 0x002182B4 File Offset: 0x002164B4
		private void LayDanhsachKhoVacxin()
		{
			try
			{
				this.dtStockList = new DataTable();
				if (this.noitru == 0)
				{
					if (this.KIEU_THUOC_VT == "THUOC")
					{
						this.dtStockList = CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_LE_NGOAI_TRU_KEDON(this.objLuotkham.MaDoituongKcb);
					}
					else
					{
						List<string> list = new List<string>
						{
							"TATCA"
						};
						if (this.noitru == 1)
						{
							list.Add("NOITRU");
						}
						else
						{
							list.Add("NGOAITRU");
						}
						this.dtStockList = CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_LE(list);
					}
				}
				else if (this.KIEU_THUOC_VT == "THUOC")
				{
					this.dtStockList = CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_TUTHUOC_NOITRU_THEOKHOA((int)this.objLuotkham.IdKhoanoitru.Value);
				}
				else
				{
					this.dtStockList = CommonLoadDuoc.LAYTHONGTIN_VATTU_KHOA((int)this.objLuotkham.IdKhoanoitru.Value);
				}
				DataBinding.BindDataCombobox(this.cboStock, this.dtStockList, TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho);
				this.cboStock.SelectedIndex = Utility.GetSelectedIndex(this.cboStock, PropertyLib._ThamKhamProperties.IDKho.ToString());
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình lấy thông tin combobox");
			}
		}

		// Token: 0x0600113F RID: 4415 RVA: 0x00218434 File Offset: 0x00216634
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

		// Token: 0x06001140 RID: 4416 RVA: 0x00218498 File Offset: 0x00216698
		private string GetUnitName(string ma)
		{
			string result;
			try
			{
				DmucChung dmucChung = THU_VIEN_CHUNG.LaydoituongDmucChung("DONVITINH", ma);
				if (dmucChung != null)
				{
					result = dmucChung.Ten;
				}
				else
				{
					result = "";
				}
			}
			catch (Exception)
			{
				result = "Lượt";
			}
			return result;
		}

		// Token: 0x06001141 RID: 4417 RVA: 0x002184EC File Offset: 0x002166EC
		private void grdPresDetail_CellEdited(object sender, ColumnActionEventArgs e)
		{
			this.CreateViewTable();
		}

		// Token: 0x06001142 RID: 4418 RVA: 0x002184F8 File Offset: 0x002166F8
		private void grdPresDetail_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Delete)
			{
				this.mnuDelele_Click(this.mnuDelele, new EventArgs());
			}
		}

		// Token: 0x06001143 RID: 4419 RVA: 0x0021852B File Offset: 0x0021672B
		private void grdPresDetail_SelectionChanged(object sender, EventArgs e)
		{
			this.ModifyButton();
		}

		// Token: 0x06001144 RID: 4420 RVA: 0x002185B8 File Offset: 0x002167B8
		private void grdPresDetail_UpdatingCell(object sender, UpdatingCellEventArgs e)
		{
			try
			{
				GridEXRow currentRow = this.grdPresDetail.CurrentRow;
				if (e.Column.Key == "stt_in")
				{
					long num = Utility.Int64Dbnull(currentRow.Cells[KcbDonthuocChitiet.Columns.IdChitietdonthuoc].Value, 0);
					if (num > -1L)
					{
						this._KEDONTHUOC.Capnhatchidanchitiet(num, KcbDonthuocChitiet.Columns.SttIn, e.Value.ToString());
					}
					this.grdPresDetail.UpdateData();
					DataRow[] array = this.m_dtDonthuocChitiet.Select(KcbDonthuocChitiet.Columns.IdChitietdonthuoc + "=" + num.ToString());
					foreach (DataRow dataRow in array)
					{
						dataRow[KcbDonthuocChitiet.Columns.SttIn] = e.Value;
					}
					array = this.m_dtDonthuocChitiet_View.Select(KcbDonthuocChitiet.Columns.IdChitietdonthuoc + "=" + num.ToString());
					foreach (DataRow dataRow in array)
					{
						dataRow[KcbDonthuocChitiet.Columns.SttIn] = e.Value;
					}
					this.m_dtDonthuocChitiet.AcceptChanges();
					this.m_dtDonthuocChitiet_View.AcceptChanges();
				}
				if (e.Column.Key == "mota_them_chitiet")
				{
					long num = Utility.Int64Dbnull(currentRow.Cells[KcbDonthuocChitiet.Columns.IdChitietdonthuoc].Value, 0);
					if (num > -1L)
					{
						this._KEDONTHUOC.Capnhatchidanchitiet(num, KcbDonthuocChitiet.Columns.MotaThem, e.Value.ToString());
					}
					this.grdPresDetail.UpdateData();
					DataRow[] array = this.m_dtDonthuocChitiet.Select(KcbDonthuocChitiet.Columns.IdChitietdonthuoc + "=" + num.ToString());
					foreach (DataRow dataRow in array)
					{
						dataRow["mota_them_chitiet"] = e.Value;
					}
					array = this.m_dtDonthuocChitiet_View.Select(KcbDonthuocChitiet.Columns.IdChitietdonthuoc + "=" + num.ToString());
					foreach (DataRow dataRow in array)
					{
						dataRow["mota_them_chitiet"] = e.Value;
					}
					this.m_dtDonthuocChitiet.AcceptChanges();
					this.m_dtDonthuocChitiet_View.AcceptChanges();
				}
				else if (e.Column.Key != KcbDonthuocChitiet.Columns.TuTuc && e.Column.Key == KcbDonthuocChitiet.Columns.SoLuong)
				{
					Func<DataRow, bool> func = null;
					int id_thuoc = Utility.Int32Dbnull(currentRow.Cells[KcbDonthuocChitiet.Columns.IdThuoc].Value, 0);
					int num2 = Utility.Int32Dbnull(currentRow.Cells[KcbDonthuocChitiet.Columns.IdThuockho].Value, 0);
					decimal don_gia = Utility.DecimaltoDbnull(currentRow.Cells[KcbDonthuocChitiet.Columns.DonGia].Value, 0m);
					this.hasChanged = true;
					int num3 = Utility.Int32Dbnull(e.InitialValue, 0);
					int num4 = Utility.Int32Dbnull(e.Value, 0);
					int num5 = num4 - num3;
					if (num4 != num3)
					{
						if (num4 > num3)
						{
							this.AddQuantity(id_thuoc, num2, num4 - num3);
						}
						else
						{
							if (func == null)
							{
								func = ((DataRow q) => Utility.Int32Dbnull(q[KcbDonthuocChitiet.Columns.IdThuoc], 0) == id_thuoc && Utility.Int32Dbnull(q[KcbDonthuocChitiet.Columns.DonGia], 0) == don_gia);
							}
							DataRow[] array3 = (from q in this.m_dtDonthuocChitiet.Select("1=1").AsEnumerable<DataRow>().Where(func)
							orderby q[KcbDonthuocChitiet.Columns.SttIn] descending
							select q).ToArray<DataRow>();
							int num6 = num3 - num4;
							Dictionary<int, int> dictionary = new Dictionary<int, int>();
							List<int> list = new List<int>();
							int num7 = -1;
							string text = "";
							for (int j = 0; j <= array3.Length - 1; j++)
							{
								if (num6 > 0)
								{
									int num8 = Utility.Int32Dbnull(array3[j][KcbDonthuocChitiet.Columns.SoLuong], 0);
									if (num8 >= num6)
									{
										array3[j][KcbDonthuocChitiet.Columns.SoLuong] = num8 - num6;
										array3[j][KcbDonthuocChitiet.Columns.SluongMua] = num8 - num6;
										num6 = num8 - num6;
										dictionary.Add(Utility.Int32Dbnull(array3[j][KcbDonthuocChitiet.Columns.IdChitietdonthuoc]), num6);
										num7 = Utility.Int32Dbnull(array3[j][KcbDonthuocChitiet.Columns.IdChitietdonthuoc]);
										if (num6 <= 0)
										{
											text = text + Utility.sDbnull(array3[j][KcbDonthuocChitiet.Columns.IdChitietdonthuoc], "-1") + ",";
										}
										break;
									}
									array3[j][KcbDonthuocChitiet.Columns.SoLuong] = 0;
									array3[j][KcbDonthuocChitiet.Columns.SluongMua] = 0;
									text = text + Utility.sDbnull(array3[j][KcbDonthuocChitiet.Columns.IdChitietdonthuoc], "-1") + ",";
									list.Add(Utility.Int32Dbnull(array3[j][KcbDonthuocChitiet.Columns.IdChitietdonthuoc]));
									num6 -= num8;
								}
							}
							this._KEDONTHUOC.XoaChitietDonthuoc(text, num7, num6);
							this.grdPresDetail.UpdateData();
							this.DeletefromDatatable(list, num7, num6);
						}
						int num9 = Utility.Int32Dbnull(this.m_dtDonthuocChitiet_View.Select(string.Concat(new string[]
						{
							KcbDonthuocChitiet.Columns.IdThuoc,
							"=",
							id_thuoc.ToString(),
							" AND ",
							KcbDonthuocChitiet.Columns.DonGia,
							"=",
							don_gia.ToString()
						}))[0][KcbDonthuocChitiet.Columns.SoLuong], 0);
						if (num5 > 0)
						{
							e.Value = num9;
						}
						else
						{
							num9 = Utility.Int32Dbnull(e.Value, 0);
							e.Value = e.Value;
						}
						DataRow[] array4 = this.m_dtDonthuocChitiet_View.Select(KcbDonthuocChitiet.Columns.IdThuoc + "=" + id_thuoc.ToString());
						foreach (DataRow dataRow2 in array4)
						{
							if (dataRow2[KcbDonthuocChitiet.Columns.IdThuoc].ToString() == id_thuoc.ToString() && Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.DonGia], 0m) == don_gia)
							{
								dataRow2[KcbDonthuocChitiet.Columns.SoLuong] = num9;
							}
							int num10 = Utility.Int32Dbnull(dataRow2[KcbDonthuocChitiet.Columns.SoLuong], 0);
							if (num10 > 0)
							{
								dataRow2["TT_KHONG_PHUTHU"] = num10 * Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.DonGia]);
								dataRow2["TT"] = num10 * (Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.DonGia]) + Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.PhuThu]));
								dataRow2["TT_BHYT"] = num10 * Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.BhytChitra]);
								dataRow2["TT_BN"] = num10 * (Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.BnhanChitra], 0) + Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.PhuThu], 0));
								dataRow2["TT_PHUTHU"] = num10 * Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.PhuThu], 0);
								dataRow2["TT_BN_KHONG_PHUTHU"] = num10 * Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.BnhanChitra], 0);
							}
							else
							{
								this.m_dtDonthuocChitiet_View.Rows.Remove(dataRow2);
							}
						}
						this.m_dtDonthuocChitiet_View.AcceptChanges();
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001145 RID: 4421 RVA: 0x00218F28 File Offset: 0x00217128
		private void InitEvents()
		{
			base.Load += this.frm_KCB_KeVacxin_Tiemchung_Load;
			base.KeyDown += this.frm_KCB_KeVacxin_Tiemchung_KeyDown;
			base.FormClosing += this.frm_KCB_KeVacxin_Tiemchung_FormClosing;
			this.grdPresDetail.KeyDown += this.grdPresDetail_KeyDown;
			this.grdPresDetail.UpdatingCell += this.grdPresDetail_UpdatingCell;
			this.grdPresDetail.CellEdited += this.grdPresDetail_CellEdited;
			this.grdPresDetail.SelectionChanged += this.grdPresDetail_SelectionChanged;
			this.txtSoluong.TextChanged += this.txtSoluong_TextChanged;
			this.txtDrugID.TextChanged += this.txtDrugID_TextChanged;
			this.txtSolan.TextChanged += this.txtSolan_TextChanged;
			this.txtSoLuongDung.TextChanged += this.txtSoLuongDung_TextChanged;
			this.txtCachDung._OnSelectionChanged += this.txtCachDung__OnSelectionChanged;
			this.txtCachDung.TextChanged += this.txtCachDung_TextChanged;
			this.chkSaveAndPrint.CheckedChanged += this.chkSaveAndPrint_CheckedChanged;
			this.chkNgayTaiKham.CheckedChanged += this.chkNgayTaiKham_CheckedChanged;
			this.mnuDelele.Click += this.mnuDelele_Click;
			this.cmdSavePres.Click += this.cmdSavePres_Click;
			this.cmdExit.Click += this.cmdExit_Click;
			this.cmdDelete.Click += this.cmdDelete_Click;
			this.cmdDonThuocDaKe.Click += this.cmdDonThuocDaKe_Click;
			this.cmdPrintPres.Click += this.cmdPrintPres_Click;
			this.cmdAddDetail.Click += this.cmdAddDetail_Click;
			this.cmdCauHinh.Click += this.cmdCauHinh_Click;
			this.cboStock.SelectedIndexChanged += this.cboStock_SelectedIndexChanged;
			this.txtdrug._OnGridSelectionChanged += this.txtdrug__OnGridSelectionChanged;
			this.cboPrintPreview.SelectedIndexChanged += this.cboPrintPreview_SelectedIndexChanged;
			this.cboA4.SelectedIndexChanged += this.cboA4_SelectedIndexChanged;
			this.cboLaserPrinters.SelectedIndexChanged += this.cboLaserPrinters_SelectedIndexChanged;
			this.chkHienthithuoctheonhom.CheckedChanged += this.chkHienthithuoctheonhom_CheckedChanged;
			this.chkAskbeforeDeletedrug.CheckedChanged += this.chkAskbeforeDeletedrug_CheckedChanged;
			this.txtMaBenhChinh.KeyDown += this.txtMaBenhChinh_KeyDown;
			this.txtMaBenhChinh.TextChanged += this.txtMaBenhChinh_TextChanged;
			this.txtMaBenhphu.GotFocus += this.txtMaBenhphu_GotFocus;
			this.txtMaBenhphu.KeyDown += this.txtMaBenhphu_KeyDown;
			this.txtMaBenhphu.TextChanged += this.txtMaBenhphu_TextChanged;
			this.mnuThuoctutuc.Click += this.mnuThuoctutuc_Click;
			this.txtCachDung._OnShowData += this.txtCachDung__OnShowData;
			this.txtCachDung._OnSaveAs += this.txtCachDung__OnSaveAs;
			this.txtdrug._OnChangedView += this.txtdrug__OnChangedView;
			this.txtdrug._OnEnterMe += this.txtdrug__OnEnterMe;
			this.grd_ICD.ColumnButtonClick += this.grd_ICD_ColumnButtonClick;
			this.cmdSearchBenhChinh.Click += this.cmdSearchBenhChinh_Click;
			this.cmdSearchBenhPhu.Click += this.cmdSearchBenhPhu_Click;
			this.chkHennhaclai.CheckedChanged += this.chkHennhaclai_CheckedChanged;
			this.txtLydotiem._OnShowData += this.txtLydotiem__OnShowData;
			this.txtVitritiem._OnShowData += this.txtVitritiem__OnShowData;
			this.txtMota._OnShowData += this.txtMota__OnShowData;
			this.chkMuithu.CheckedChanged += this.chkMuithu_CheckedChanged;
			this.cmdKecongtiem.Click += this.cmdKecongtiem_Click;
		}

		// Token: 0x06001146 RID: 4422 RVA: 0x002193C0 File Offset: 0x002175C0
		private void LayCongtiem()
		{
			this.m_dtCongtiem = new Select().From(KcbChidinhcl.Schema).Where(KcbChidinhcl.Columns.IdBenhnhan).IsEqualTo(this.objLuotkham.IdBenhnhan).And(KcbChidinhcl.Columns.MaLuotkham).IsEqualTo(this.objLuotkham.MaLuotkham).And(KcbChidinhcl.Columns.KieuChidinh).IsEqualTo(4).ExecuteDataSet().Tables[0];
			if (this.m_dtCongtiem != null && this.m_dtCongtiem.Rows.Count > 0)
			{
				this.errorProvider1.Clear();
			}
			else
			{
				this.errorProvider1.SetError(this.cmdKecongtiem, "Chú ý: Chưa kê khai công tiêm chủng");
			}
		}

		// Token: 0x06001147 RID: 4423 RVA: 0x00219490 File Offset: 0x00217690
		private void cmdKecongtiem_Click(object sender, EventArgs e)
		{
			if (this.m_dtDonthuocChitiet != null && this.m_dtDonthuocChitiet.Rows.Count <= 0)
			{
				Utility.ShowMsg("Chú ý: Bạn nên kê vắc xin tiêm trước khi kê công tiêm chủng");
			}
			DataRow[] array = this.m_dtCongtiem.Select("1=1");
			if (array.Length <= 0)
			{
				this.ThemCongtiem();
			}
			else
			{
				this.CapnhatCongtiem(Utility.Int64Dbnull(array[0]["id_chidinh"], 0));
			}
		}

		// Token: 0x06001148 RID: 4424 RVA: 0x00219514 File Offset: 0x00217714
		private void ThemCongtiem()
		{
			try
			{
				frm_KCB_CHIDINH_CLS frm_KCB_CHIDINH_CLS = new frm_KCB_CHIDINH_CLS("CONGTIEM", 4);
				frm_KCB_CHIDINH_CLS.txtAssign_ID.Text = "-100";
				frm_KCB_CHIDINH_CLS.AutoAddAfterCheck = true;
				frm_KCB_CHIDINH_CLS.Exam_ID = this.id_kham;
				frm_KCB_CHIDINH_CLS.objLuotkham = this.objLuotkham;
				frm_KCB_CHIDINH_CLS.objBenhnhan = this.objBenhnhan;
				frm_KCB_CHIDINH_CLS.objPhieudieutriNoitru = null;
				frm_KCB_CHIDINH_CLS.m_eAction = action.Insert;
				frm_KCB_CHIDINH_CLS.txtAssign_ID.Text = "-1";
				frm_KCB_CHIDINH_CLS.HosStatus = 0;
				frm_KCB_CHIDINH_CLS.ShowDialog();
				if (!frm_KCB_CHIDINH_CLS.m_blnCancel)
				{
					this.LayCongtiem();
				}
			}
			catch (Exception)
			{
			}
			finally
			{
			}
		}

		// Token: 0x06001149 RID: 4425 RVA: 0x002195D8 File Offset: 0x002177D8
		private void CapnhatCongtiem(long idChidinh)
		{
			try
			{
				frm_KCB_CHIDINH_CLS frm_KCB_CHIDINH_CLS = new frm_KCB_CHIDINH_CLS("CONGTIEM", 4);
				frm_KCB_CHIDINH_CLS.txtAssign_ID.Text = "-100";
				frm_KCB_CHIDINH_CLS.AutoAddAfterCheck = true;
				frm_KCB_CHIDINH_CLS.Exam_ID = this.id_kham;
				frm_KCB_CHIDINH_CLS.objLuotkham = this.objLuotkham;
				frm_KCB_CHIDINH_CLS.objBenhnhan = this.objBenhnhan;
				frm_KCB_CHIDINH_CLS.objPhieudieutriNoitru = null;
				frm_KCB_CHIDINH_CLS.m_eAction = action.Update;
				frm_KCB_CHIDINH_CLS.txtAssign_ID.Text = idChidinh.ToString();
				frm_KCB_CHIDINH_CLS.HosStatus = 0;
				frm_KCB_CHIDINH_CLS.ShowDialog();
				if (!frm_KCB_CHIDINH_CLS.m_blnCancel)
				{
					this.LayCongtiem();
				}
			}
			catch (Exception)
			{
			}
			finally
			{
			}
		}

		// Token: 0x0600114A RID: 4426 RVA: 0x002196A0 File Offset: 0x002178A0
		private void chkMuithu_CheckedChanged(object sender, EventArgs e)
		{
			this.txtMuithu.Enabled = !this.chkMuithu.Checked;
		}

		// Token: 0x0600114B RID: 4427 RVA: 0x002196C0 File Offset: 0x002178C0
		private void txtLydotiem__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtLydotiem.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtLydotiem.myCode;
				this.txtLydotiem.Init();
				this.txtLydotiem.SetCode(myCode);
				this.txtLydotiem.Focus();
			}
		}

		// Token: 0x0600114C RID: 4428 RVA: 0x00219724 File Offset: 0x00217924
		private void txtMota__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtMota.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtMota.myCode;
				this.txtMota.Init();
				this.txtMota.SetCode(myCode);
				this.txtMota.Focus();
			}
		}

		// Token: 0x0600114D RID: 4429 RVA: 0x00219788 File Offset: 0x00217988
		private void txtVitritiem__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtVitritiem.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtVitritiem.myCode;
				this.txtVitritiem.Init();
				this.txtVitritiem.SetCode(myCode);
				this.txtVitritiem.Focus();
			}
		}

		// Token: 0x0600114E RID: 4430 RVA: 0x002197EB File Offset: 0x002179EB
		private void chkHennhaclai_CheckedChanged(object sender, EventArgs e)
		{
			this.dtpHennhaclai.Enabled = this.chkHennhaclai.Checked;
		}

		// Token: 0x0600114F RID: 4431 RVA: 0x00219805 File Offset: 0x00217A05
		private void cmdSearchBenhChinh_Click(object sender, EventArgs e)
		{
			this.ShowDiseaseList(this.txtMaBenhphu);
		}

		// Token: 0x06001150 RID: 4432 RVA: 0x00219815 File Offset: 0x00217A15
		private void cmdSearchBenhPhu_Click(object sender, EventArgs e)
		{
			this.ShowDiseaseList(this.txtMaBenhphu);
		}

		// Token: 0x06001151 RID: 4433 RVA: 0x00219828 File Offset: 0x00217A28
		private void ShowDiseaseList(EditBox txt)
		{
			try
			{
				frm_QuickSearchDiseases frm_QuickSearchDiseases = new frm_QuickSearchDiseases();
				frm_QuickSearchDiseases.DiseaseType_ID = -1;
				frm_QuickSearchDiseases.ShowDialog();
				if (frm_QuickSearchDiseases.m_blnCancel)
				{
					txt.Text = frm_QuickSearchDiseases.v_DiseasesCode;
					txt.Focus();
					txt.SelectAll();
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

		// Token: 0x06001152 RID: 4434 RVA: 0x002198A8 File Offset: 0x00217AA8
		private void txtdrug__OnEnterMe()
		{
			this.AllowDrugChanged = true;
			this.txtDrugID_TextChanged(this.txtDrugID, new EventArgs());
			this.txtSoluong.Focus();
			this.txtSoluong.SelectAll();
		}

		// Token: 0x06001153 RID: 4435 RVA: 0x002198DC File Offset: 0x00217ADC
		private void grd_ICD_ColumnButtonClick(object sender, ColumnActionEventArgs e)
		{
			try
			{
				if (e.Column.Key == "XOA")
				{
					this.grd_ICD.CurrentRow.Delete();
					this.dt_ICD_PHU.AcceptChanges();
					this.grd_ICD.Refetch();
					this.grd_ICD.AutoSizeColumns();
				}
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình xóa thông tin Mã ICD");
				throw;
			}
			finally
			{
			}
		}

		// Token: 0x06001154 RID: 4436 RVA: 0x00219974 File Offset: 0x00217B74
		private void InsertPres()
		{
			try
			{
				Dictionary<long, long> lstPresDetail = new Dictionary<long, long>();
				KcbDonthuocChitiet[] array = this.CreateArrayPresDetail();
				if (array != null)
				{
					this._actionResult = this._KEDONTHUOC.ThemDonThuoc(this.objLuotkham, this.CreateNewPres(), array, this._KcbChandoanKetluan, ref this.IdDonthuoc, ref lstPresDetail);
					ActionResult actionResult = this._actionResult;
					if (actionResult != ActionResult.Error)
					{
						if (actionResult == ActionResult.Success)
						{
							this.UpdateChiDanThem();
							this.txtPres_ID.Text = this.IdDonthuoc.ToString();
							this.em_Action = action.Update;
							this.setMsg(this.lblMsg, "Bạn thực hiện lưu đơn " + ((this.KIEU_THUOC_VT == "THUOC") ? "thuốc" : "vật tư") + " thành công", false);
							this.UpdateDetailID(lstPresDetail);
							this.m_blnCancel = false;
						}
					}
					else
					{
						this.setMsg(this.lblMsg, "Lỗi trong quá trình lưu đơn " + ((this.KIEU_THUOC_VT == "THUOC") ? "thuốc" : "vật tư"), true);
					}
				}
			}
			catch (Exception ex)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg(ex.ToString());
				}
			}
			finally
			{
				if (this.Manual)
				{
					this.em_Action = action.Update;
				}
			}
		}

		// Token: 0x06001155 RID: 4437 RVA: 0x00219B00 File Offset: 0x00217D00
		private void InsertPres(KcbDonthuocChitiet[] arrPresDetail)
		{
			try
			{
				Dictionary<long, long> lstPresDetail = new Dictionary<long, long>();
				if (arrPresDetail != null)
				{
					this._actionResult = this._KEDONTHUOC.ThemDonThuoc(this.objLuotkham, this.CreateNewPres(), arrPresDetail, this._KcbChandoanKetluan, ref this.IdDonthuoc, ref lstPresDetail);
					ActionResult actionResult = this._actionResult;
					if (actionResult != ActionResult.Error)
					{
						if (actionResult == ActionResult.Success)
						{
							this.UpdateChiDanThem();
							this.txtPres_ID.Text = this.IdDonthuoc.ToString();
							this.em_Action = action.Update;
							this.setMsg(this.lblMsg, "Bạn thực hiện lưu đơn " + ((this.KIEU_THUOC_VT == "THUOC") ? "thuốc" : "vật tư") + " thành công", false);
							this.UpdateDetailID(lstPresDetail);
							this.m_blnCancel = false;
						}
					}
					else
					{
						this.setMsg(this.lblMsg, "Lỗi trong quá trình lưu đơn " + ((this.KIEU_THUOC_VT == "THUOC") ? "thuốc" : "vật tư"), true);
					}
				}
			}
			catch (Exception ex)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg(ex.ToString());
				}
			}
			finally
			{
				if (this.Manual)
				{
					this.em_Action = action.Update;
				}
			}
		}

		// Token: 0x06001156 RID: 4438 RVA: 0x00219CBC File Offset: 0x00217EBC
		private bool InValiMaBenh(string mabenh)
		{
			return (from benh in globalVariables.gv_dtDmucBenh.AsEnumerable()
			where Utility.sDbnull(benh[DmucBenh.Columns.MaBenh]) == Utility.sDbnull(mabenh)
			select benh).Any<DataRow>();
		}

		// Token: 0x06001157 RID: 4439 RVA: 0x00219CFC File Offset: 0x00217EFC
		private bool isChanged(string value)
		{
			string[] array = value.Split(new char[]
			{
				'-'
			});
			return array.Length == 2 && Utility.Int32Dbnull(array[0], 0) != Utility.Int32Dbnull(array[1], 0);
		}

		// Token: 0x06001158 RID: 4440 RVA: 0x00219D54 File Offset: 0x00217F54
		private void Load_DSach_ICD()
		{
			try
			{
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình lấy danh sách ICD");
			}
		}

		// Token: 0x06001159 RID: 4441 RVA: 0x00219D88 File Offset: 0x00217F88
		private void LoadBenh()
		{
			try
			{
				this.AllowTextChanged = true;
				this.isLike = false;
				this.txtChanDoan._Text = Utility.sDbnull(this._Chandoan);
				this.txtMaBenhChinh.Text = Utility.sDbnull(this._MabenhChinh);
				this.isLike = true;
				this.AllowTextChanged = false;
				this.grd_ICD.DataSource = this.dt_ICD_PHU;
			}
			catch
			{
			}
		}

		// Token: 0x0600115A RID: 4442 RVA: 0x00219E0C File Offset: 0x0021800C
		private void LoadLaserPrinters()
		{
			if (!string.IsNullOrEmpty(PropertyLib._MayInProperties.TenMayInBienlai))
			{
				PropertyLib._MayInProperties.TenMayInBienlai = Utility.GetDefaultPrinter();
			}
			if (PropertyLib._ThamKhamProperties != null)
			{
				try
				{
					this.cboLaserPrinters.Items.Clear();
					for (int i = 0; i < PrinterSettings.InstalledPrinters.Count; i++)
					{
						string item = PrinterSettings.InstalledPrinters[i];
						this.cboLaserPrinters.Items.Add(item);
					}
				}
				catch
				{
				}
				finally
				{
					this.cboLaserPrinters.Text = PropertyLib._MayInProperties.TenMayInBienlai;
				}
			}
		}

		// Token: 0x0600115B RID: 4443 RVA: 0x00219EDC File Offset: 0x002180DC
		private void mnuDelele_Click(object sender, EventArgs e)
		{
			try
			{
				this.setMsg(this.lblMsg, "", false);
				if (this.grdPresDetail.RowCount <= 0 || this.grdPresDetail.CurrentRow.RowType != RowType.Record)
				{
					this.setMsg(this.lblMsg, "Bạn phải chọn " + ((this.KIEU_THUOC_VT == "THUOC") ? "thuốc" : "vật tư") + " để xóa", true);
					this.grdPresDetail.Focus();
				}
				else
				{
					int num = Utility.Int32Dbnull(this.grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.IdChitietdonthuoc].Value, -1);
					int num2 = Utility.Int32Dbnull(this.grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.IdThuoc].Value, -1);
					string lstIdChitietDonthuoc = "";
					List<int> idChitiet = this.GetIdChitiet(Utility.Int32Dbnull(this.grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.IdThuoc].Value, -1), Utility.DecimaltoDbnull(this.grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.DonGia].Value, -1), ref lstIdChitietDonthuoc);
					if (new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).In(idChitiet).And(KcbDonthuocChitiet.Columns.TrangthaiThanhtoan).IsEqualTo(1).GetRecordCount() > 0)
					{
						this.setMsg(this.lblMsg, "Bản ghi đã thanh toán, bạn không thể xóa", true);
						this.grdPresDetail.Focus();
					}
					else if (!PropertyLib._ThamKhamProperties.Hoitruockhixoathuoc || Utility.AcceptQuestion("Bạn Có muốn xóa các " + ((this.KIEU_THUOC_VT == "THUOC") ? "thuốc" : "vật tư") + " đang chọn hay không?", "thông báo xóa", true))
					{
						this._KEDONTHUOC.XoaChitietDonthuoc(lstIdChitietDonthuoc);
						THU_VIEN_CHUNG.Log(base.Name, globalVariables.UserName, string.Format("Xóa vắc xin có mã {2} của có mã lượt khám là: {0}, và mã bệnh nhân là {1}", this.objLuotkham.MaLuotkham, this.objLuotkham.IdBenhnhan, num2), action.Delete, "UI");
						this.grdPresDetail.CurrentRow.Delete();
						this.grdPresDetail.UpdateData();
						this.DeletefromDatatable(idChitiet);
						this.m_blnCancel = false;
						this.UpdateDataWhenChanged();
					}
				}
			}
			catch (Exception ex)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg(ex.ToString());
				}
			}
			finally
			{
				if (this.grdPresDetail.RowCount <= 0)
				{
					this.em_Action = action.Insert;
				}
			}
		}

		// Token: 0x0600115C RID: 4444 RVA: 0x0021A1F8 File Offset: 0x002183F8
		private void mnuThuoctutuc_Click(object sender, EventArgs e)
		{
			this.Updatethuoctutuc();
		}

		// Token: 0x0600115D RID: 4445 RVA: 0x0021A204 File Offset: 0x00218404
		private void ModifyButton()
		{
			try
			{
				this.cmdSavePres.Enabled = (this.grdPresDetail.RowCount > 0);
				this.cmdPrintPres.Enabled = (Utility.isValidGrid(this.grdPresDetail) && PropertyLib._ThamKhamProperties.ChophepIndonthuoc && this.grdPresDetail.RowCount > 0);
				this.cmdDelete.Enabled = Utility.isValidGrid(this.grdPresDetail);
				this.cmdAddDetail.Enabled = (Utility.Int32Dbnull(this.txtDrugID.Text) > 0);
				this.mnuThuoctutuc.Enabled = Utility.isValidGrid(this.grdPresDetail);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x0600115E RID: 4446 RVA: 0x0021A2CC File Offset: 0x002184CC
		private void PerformAction()
		{
			switch (this.em_Action)
			{
			case action.Insert:
				this.InsertPres();
				break;
			case action.Update:
				this.UpdatePres();
				break;
			}
		}

		// Token: 0x0600115F RID: 4447 RVA: 0x0021A304 File Offset: 0x00218504
		private void PerformAction(KcbDonthuocChitiet[] arrPresDetail)
		{
			this.isSaved = true;
			this.Create_ChandoanKetluan();
			switch (this.em_Action)
			{
			case action.Insert:
				this.InsertPres(arrPresDetail);
				break;
			case action.Update:
				this.UpdatePres(arrPresDetail);
				break;
			}
		}

		// Token: 0x06001160 RID: 4448 RVA: 0x0021A34C File Offset: 0x0021854C
		private void PrintPres(int PresID)
		{
			DataTable dataTable = this._KEDONTHUOC.LaythongtinDonthuoc_In(PresID);
			if (dataTable.Rows.Count <= 0)
			{
				Utility.ShowMsg(string.Concat(new string[]
				{
					"không tìm  thấy ",
					(this.KIEU_THUOC_VT == "THUOC") ? "thuốc" : "vật tư",
					", Có thể bạn chưa lưu được ",
					(this.KIEU_THUOC_VT == "THUOC") ? "thuốc" : "vật tư",
					", \nMời bạn kiểm tra lại"
				}), "thông báo", MessageBoxIcon.Exclamation);
			}
			else
			{
				THU_VIEN_CHUNG.CreateXML(dataTable, "thamkham_InDonthuocA4.xml");
				Utility.CreateBarcodeData(ref dataTable, PresID.ToString());
				string text = "";
				string value = "";
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					this.GetChanDoan(Utility.sDbnull(dataTable.Rows[0]["mabenh_chinh"], ""), Utility.sDbnull(dataTable.Rows[0]["mabenh_phu"], ""), ref text, ref value);
				}
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					dataRow["chan_doan"] = ((Utility.sDbnull(dataRow["chan_doan"]).Trim() == "") ? text : (Utility.sDbnull(dataRow["chan_doan"]) + ";" + text));
					dataRow["ma_icd"] = value;
				}
				dataTable.AcceptChanges();
				Utility.UpdateLogotoDatatable(ref dataTable);
				string text2 = "A5";
				if (PropertyLib._MayInProperties.CoGiayInDonthuoc == Papersize.A4)
				{
					text2 = "A4";
				}
				ReportDocument reportDocument = new ReportDocument();
				string text3 = "";
				string text4 = "";
				string text5 = text2;
				if (text5 != null)
				{
					if (text5 == "A5")
					{
						reportDocument = Utility.GetReport("thamkham_InDonthuocA5", ref text3, ref text4);
						goto IL_29B;
					}
					if (text5 == "A4")
					{
						reportDocument = Utility.GetReport("thamkham_InDonthuocA4", ref text3, ref text4);
						goto IL_29B;
					}
				}
				reportDocument = Utility.GetReport("thamkham_InDonthuocA5", ref text3, ref text4);
				IL_29B:
				if (reportDocument != null)
				{
					Utility.WaitNow(this);
					ReportDocument reportDocument2 = reportDocument;
					frmPrintPreview frmPrintPreview = new frmPrintPreview("IN ĐƠN " + ((this.KIEU_THUOC_VT == "THUOC") ? "thuốc" : "vật tư") + " BỆNH NHÂN", reportDocument2, true, true);
					try
					{
						reportDocument2.SetDataSource(dataTable);
						Utility.SetParameterValue(reportDocument2, "ParentBranchName", globalVariables.ParentBranch_Name);
						Utility.SetParameterValue(reportDocument2, "BranchName", globalVariables.Branch_Name);
						Utility.SetParameterValue(reportDocument2, "Address", globalVariables.Branch_Address);
						Utility.SetParameterValue(reportDocument2, "Phone", globalVariables.Branch_Phone);
						Utility.SetParameterValue(reportDocument2, "ReportTitle", "ĐƠN " + ((this.KIEU_THUOC_VT == "THUOC") ? "THUỐC" : "VẬT TƯ"));
						Utility.SetParameterValue(reportDocument2, "CurrentDate", Utility.FormatDateTime(this.dtNgayIn.Value));
						Utility.SetParameterValue(reportDocument2, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
						frmPrintPreview.crptViewer.ReportSource = reportDocument2;
						if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInBienlai, PropertyLib._MayInProperties.PreviewInDonthuoc))
						{
							frmPrintPreview.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInBienlai, 0);
							frmPrintPreview.ShowDialog();
							this.cboLaserPrinters.Text = PropertyLib._MayInProperties.TenMayInBienlai;
						}
						else
						{
							frmPrintPreview.addTrinhKy_OnFormLoad();
							reportDocument2.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
							reportDocument2.PrintToPrinter(1, false, 0, 0);
						}
						Utility.DefaultNow(this);
					}
					catch (Exception)
					{
						Utility.DefaultNow(this);
					}
				}
			}
		}

		// Token: 0x06001161 RID: 4449 RVA: 0x0021A7E0 File Offset: 0x002189E0
		private void ProcessData()
		{
		}

		// Token: 0x06001162 RID: 4450 RVA: 0x0021A7E4 File Offset: 0x002189E4
		private void SaveDefaultPrinter()
		{
			try
			{
				PropertyLib._MayInProperties.TenMayInBienlai = Utility.sDbnull(this.cboLaserPrinters.Text);
				PropertyLib.SaveProperty(PropertyLib._MayInProperties);
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi lưu trạng thái-->" + ex.Message);
			}
		}

		// Token: 0x06001163 RID: 4451 RVA: 0x0021A848 File Offset: 0x00218A48
		private void SaveMe()
		{
			try
			{
				this.cmdSavePres.Enabled = false;
				if (this.grdPresDetail.RowCount <= 0)
				{
					this.setMsg(this.lblMsg, "Hiện chưa Có bản ghi nào để thực hiện  lưu lại", true);
					this.txtdrug.Focus();
					this.txtdrug.SelectAll();
				}
				else
				{
					this.isSaved = true;
					switch (this.em_CallAction)
					{
					case CallAction.FromMenu:
						if (this.hasChanged)
						{
							this.PerformAction();
						}
						if (this._temp != ActionResult.NotEnoughDrugInStock && !this.Manual)
						{
							base.Close();
						}
						break;
					case CallAction.FromParentFormList:
						this.m_blnCancel = false;
						if (!this.Manual)
						{
							base.Close();
						}
						break;
					case CallAction.FromAnotherForm:
						this.m_blnCancel = false;
						if (this.hasChanged)
						{
							this.PerformAction();
						}
						if (this._temp != ActionResult.NotEnoughDrugInStock && !this.Manual)
						{
							base.Close();
						}
						break;
					}
				}
			}
			catch
			{
			}
			finally
			{
				this.cmdSavePres.Enabled = true;
				this.Manual = false;
				this.hasChanged = false;
			}
		}

		// Token: 0x06001164 RID: 4452 RVA: 0x0021A9C4 File Offset: 0x00218BC4
		private void setMsg(Label item, string msg, bool isError)
		{
			try
			{
				item.Text = msg;
				if (isError)
				{
					item.ForeColor = Color.Red;
				}
				else
				{
					item.ForeColor = Color.DarkBlue;
				}
				Application.DoEvents();
			}
			catch
			{
			}
		}

		// Token: 0x06001165 RID: 4453 RVA: 0x0021AA20 File Offset: 0x00218C20
		private void txtCachDung__OnSaveAs()
		{
		}

		// Token: 0x06001166 RID: 4454 RVA: 0x0021AA23 File Offset: 0x00218C23
		private void txtCachDung__OnSelectionChanged()
		{
			this.ChiDanThuoc();
		}

		// Token: 0x06001167 RID: 4455 RVA: 0x0021AA30 File Offset: 0x00218C30
		private void txtCachDung__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtCachDung.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtCachDung.myCode;
				this.txtCachDung.Init();
				this.txtCachDung.SetCode(myCode);
				this.txtCachDung.Focus();
			}
		}

		// Token: 0x06001168 RID: 4456 RVA: 0x0021AA93 File Offset: 0x00218C93
		private void txtCachDung_TextChanged(object sender, EventArgs e)
		{
			this.ChiDanThuoc();
		}

		// Token: 0x06001169 RID: 4457 RVA: 0x0021AA9D File Offset: 0x00218C9D
		private void txtdrug__OnChangedView(bool gridview)
		{
			PropertyLib._AppProperties.GridView = gridview;
			PropertyLib.SaveProperty(PropertyLib._AppProperties);
		}

		// Token: 0x0600116A RID: 4458 RVA: 0x0021AAB7 File Offset: 0x00218CB7
		private void txtdrug__OnGridSelectionChanged(string ID, int id_thuockho, string _name, string Dongia, string phuthu, int tutuc)
		{
			this.AllowDrugChanged = false;
			this.id_thuockho = id_thuockho;
			this.txtDrugID.Text = ID;
			this.txtPrice.Text = Dongia;
			this.txtSurcharge.Text = phuthu;
		}

		// Token: 0x0600116B RID: 4459 RVA: 0x0021AB10 File Offset: 0x00218D10
		private void txtDrugID_TextChanged(object sender, EventArgs e)
		{
			try
			{
				if (!this.AllowDrugChanged)
				{
					return;
				}
				this.m_decPrice = 0m;
				this.m_Surcharge = 0m;
				this.AllowTextChanged = false;
				Utility.SetMsg(this.lblMsg, "", false);
				if (Utility.DoTrim(this.txtDrugID.Text) == "" || Utility.Int32Dbnull(this.txtDrugID.Text, -1) < 0)
				{
					this.m_decPrice = 0m;
					this.tu_tuc = 0;
					this.txtDrugID.Text = "";
					this.txtDrug_Name.Text = "";
					this.txtBietduoc.Clear();
					this.txtDonViDung.Clear();
					this.txtLieuluong.Clear();
					this.txtLoaivacxin.Clear();
					this.txtMota.Clear();
					this.txtMuithu.Text = "0";
					this.chkHennhaclai.Checked = false;
					this.txtVitritiem.Clear();
					this.txtTinhchat.Text = "0";
					this.txtGioihanke.Text = "";
					this.txtDonvichiaBut.Text = "";
					this.txtMotathem.Clear();
					this.txtSurcharge.Text = "0";
					this.txtPrice.Text = "0";
					this.txtdrugtypeCode.Clear();
					this.cmdAddDetail.Enabled = false;
					return;
				}
				DataRow[] array = this.m_dtDanhmucthuoc.Select(DmucThuoc.Columns.IdThuoc + "=" + this.txtDrugID.Text);
				if (array.Length > 0)
				{
					this.madoituong_gia = array[0]["madoituong_gia"].ToString();
					this.txtTonKho.Text = CommonLoadDuoc.SoLuongTonTrongKho(-1L, Utility.Int32Dbnull(this.cboStock.SelectedValue), Utility.Int32Dbnull(this.txtDrugID.Text, -1), this.txtdrug.GridView ? ((long)this.id_thuockho) : ((long)this.txtdrug.id_thuockho), new int?(Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KIEMTRATHUOC_CHOXACNHAN", "1", false), 1)), Utility.ByteDbnull(this.objLuotkham.Noitru, 0)).ToString();
					this.txtDonViDung.Text = array[0]["ten_donvitinh"].ToString();
					this.txtDrug_Name.Text = array[0][DmucThuoc.Columns.TenThuoc].ToString();
					this.txtBietduoc.Text = array[0][DmucThuoc.Columns.HoatChat].ToString();
					this.txtTinhchat.Text = array[0][DmucThuoc.Columns.TinhChat].ToString();
					this.txtGioihanke.Text = Utility.sDbnull(array[0][DmucThuoc.Columns.GioihanKedon], "");
					this.txtMotathem.Text = array[0][DmucThuoc.Columns.MotaThem].ToString();
					this.txtDonvichiaBut.Text = Utility.sDbnull(array[0][DmucThuoc.Columns.DonviBut], "");
					this.txtPrice.Text = array[0]["GIA_BAN"].ToString();
					this.tu_tuc = Utility.Int32Dbnull(array[0]["tu_tuc"], 0);
					this.txtSurcharge.Text = array[0]["PHU_THU"].ToString();
					this.txtdrugtypeCode.Text = array[0][DmucLoaithuoc.Columns.MaLoaithuoc].ToString();
					this.txtLieuluong.Text = Utility.sDbnull(array[0][DmucThuoc.Columns.HamLuong]);
					this.txtVitritiem.MyCode = Utility.sDbnull(array[0]["cach_sudung"]);
					this.txtVitritiem.Text = Utility.sDbnull(array[0]["ten_cach_sudung"]);
					this.txtVitritiem.Tag = Utility.sDbnull(array[0]["cach_sudung"]);
					this.txtLoaivacxin.Text = Utility.sDbnull(array[0]["ten_loaithuoc"]);
					this.txtMota.Text = Utility.sDbnull(array[0][DmucThuoc.Columns.MotaThem]);
					DataRow[] array2 = this.m_dtDulieuTiemchungBN.Select(KcbDonthuocChitiet.Columns.IdThuoc + "=" + this.txtDrugID.Text);
					if (array2.Length > 0)
					{
						this.txtMuithu.Text = (Utility.Int32Dbnull(array2.AsEnumerable<DataRow>().Max((DataRow c) => c[KcbDonthuocChitiet.Columns.MuiThu]), 0) + 1).ToString();
					}
					else
					{
						this.txtMuithu.Text = "1";
					}
					this.chkHennhaclai.Checked = false;
					if (this.txtTinhchat.Text == "1")
					{
						if (THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_NOIDUNGCANHBAO_THUOCDOCHAI", "0", false) == "1")
						{
							Utility.SetMsg(this.lblMsg, THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_NOIDUNGCANHBAO_THUOCDOCHAI", (Utility.DoTrim(this.txtMotathem.Text) == "") ? "Chú ý: THUỐC CÓ TÍNH CHẤT ĐỘC HẠI" : Utility.DoTrim(this.txtMotathem.Text), false), true);
						}
						else
						{
							Utility.SetMsg(this.lblMsg, "", false);
						}
					}
					this.cmdAddDetail.Enabled = true;
				}
				else
				{
					this.madoituong_gia = "DV";
					this.m_decPrice = 0m;
					this.tu_tuc = 0;
					this.txtDrugID.Text = "";
					this.txtDrug_Name.Text = "";
					this.txtDonViDung.Clear();
					this.txtTinhchat.Text = "0";
					this.txtGioihanke.Text = "";
					this.txtDonvichiaBut.Text = "";
					this.txtLieuluong.Clear();
					this.txtLoaivacxin.Clear();
					this.txtMota.Clear();
					this.txtMuithu.Text = "0";
					this.chkHennhaclai.Checked = false;
					this.txtVitritiem.Clear();
					this.txtMotathem.Clear();
					this.txtSurcharge.Text = "0";
					this.txtPrice.Text = "0";
					this.cmdAddDetail.Enabled = false;
				}
				this.m_blnGetDrugCodeFromList = false;
			}
			catch (Exception ex)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg(ex.ToString());
				}
			}
			finally
			{
				this.chkTutuc.Checked = (this.tu_tuc == 1);
				this.AllowTextChanged = true;
			}
			this.ModifyButton();
		}

		// Token: 0x0600116C RID: 4460 RVA: 0x0021B29C File Offset: 0x0021949C
		private void txtMaBenhChinh_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return && this.hasMorethanOne)
			{
				this.DSACH_ICD(this.txtMaBenhChinh, DmucChung.Columns.Ma, 0);
				this.hasMorethanOne = false;
			}
		}

		// Token: 0x0600116D RID: 4461 RVA: 0x0021B2E4 File Offset: 0x002194E4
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
						this.txtTenBenhChinh.Text = Utility.sDbnull(array[0][DmucBenh.Columns.TenBenh], "");
					}
					else
					{
						this.txtTenBenhChinh.Text = "";
					}
				}
				else
				{
					this.txtTenBenhChinh.Text = "";
				}
			}
			catch
			{
			}
			finally
			{
			}
		}

		// Token: 0x0600116E RID: 4462 RVA: 0x0021B458 File Offset: 0x00219658
		private void txtMaBenhphu_GotFocus(object sender, EventArgs e)
		{
			this.txtMaBenhphu_TextChanged(this.txtMaBenhphu, e);
		}

		// Token: 0x0600116F RID: 4463 RVA: 0x0021B46C File Offset: 0x0021966C
		private void txtMaBenhphu_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				if (e.KeyCode == Keys.Return)
				{
					if (this.hasMorethanOne)
					{
						this.DSACH_ICD(this.txtMaBenhphu, DmucChung.Columns.Ma, 1);
						this.txtMaBenhphu.SelectAll();
					}
					else
					{
						this.AddBenhphu();
						this.txtMaBenhphu.SelectAll();
					}
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001170 RID: 4464 RVA: 0x0021B4EC File Offset: 0x002196EC
		private void txtMaBenhphu_TextChanged(object sender, EventArgs e)
		{
			this.hasMorethanOne = true;
			DataRow[] array;
			if (this.isLike)
			{
				array = globalVariables.gv_dtDmucBenh.Select(DmucBenh.Columns.MaBenh + " like '" + Utility.sDbnull(this.txtMaBenhphu.Text, "") + "%'");
			}
			else
			{
				array = globalVariables.gv_dtDmucBenh.Select(DmucBenh.Columns.MaBenh + " = '" + Utility.sDbnull(this.txtMaBenhphu.Text, "") + "'");
			}
			if (!string.IsNullOrEmpty(this.txtMaBenhphu.Text))
			{
				if (array.GetLength(0) == 1)
				{
					this.hasMorethanOne = false;
					this.txtMaBenhphu.Text = array[0][DmucBenh.Columns.MaBenh].ToString();
					this.txtTenBenhPhu.Text = Utility.sDbnull(array[0][DmucBenh.Columns.TenBenh], "");
					this.TEN_BENHPHU = this.txtTenBenhPhu.Text;
				}
				else
				{
					this.txtTenBenhPhu.Text = "";
					this.TEN_BENHPHU = "";
				}
			}
			else
			{
				this.txtMaBenhphu.Text = "";
				this.TEN_BENHPHU = "";
			}
		}

		// Token: 0x06001171 RID: 4465 RVA: 0x0021B641 File Offset: 0x00219841
		private void txtPrice_TextChanged(object sender, EventArgs e)
		{
			Utility.FormatCurrencyHIS(this.txtPrice);
		}

		// Token: 0x06001172 RID: 4466 RVA: 0x0021B650 File Offset: 0x00219850
		private void txtSoluong_KeyDown(object sender, KeyEventArgs e)
		{
			if (Utility.DecimaltoDbnull(this.txtSoluong.Text, 0) > 0m && e.KeyCode == Keys.Return)
			{
				if (!this._Found)
				{
					if (globalVariables.gv_intChophepChinhgiathuocKhiKedon == 0)
					{
						this.txtSoLuongDung.Focus();
						this.txtSoLuongDung.SelectAll();
					}
					else
					{
						this.txtPrice.Focus();
						this.txtPrice.SelectAll();
					}
				}
				else
				{
					this.cmdAddDetail_Click(this.cmdAddDetail, new EventArgs());
				}
			}
		}

		// Token: 0x06001173 RID: 4467 RVA: 0x0021B700 File Offset: 0x00219900
		private void txtSoluong_TextChanged(object sender, EventArgs e)
		{
			try
			{
				Utility.ResetMessageError(this.errorProvider1);
				if (Utility.DoTrim(this.txtTonKho.Text) != "")
				{
					if (Utility.Int32Dbnull(this.objDKho.KtraTon) == 1 && Utility.DecimaltoDbnull(this.txtSoluong.Text, 0) > Utility.Int32Dbnull(this.txtTonKho.Text, 0))
					{
						Utility.SetMsgError(this.errorProvider1, this.txtSoluong, string.Concat(new string[]
						{
							"Số lượng ",
							(this.KIEU_THUOC_VT == "THUOC") ? "thuốc" : "vật tư",
							" cấp phát vượt quá số lượng ",
							(this.KIEU_THUOC_VT == "THUOC") ? "thuốc" : "vật tư",
							" trong kho. Mời bạn kiểm tra lại"
						}));
						this.txtSoluong.Focus();
					}
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001174 RID: 4468 RVA: 0x0021B84C File Offset: 0x00219A4C
		private void txtSolan_TextChanged(object sender, EventArgs e)
		{
			this.ChiDanThuoc();
		}

		// Token: 0x06001175 RID: 4469 RVA: 0x0021B856 File Offset: 0x00219A56
		private void txtSoLuongDung_TextChanged(object sender, EventArgs e)
		{
			this.ChiDanThuoc();
		}

		// Token: 0x06001176 RID: 4470 RVA: 0x0021B860 File Offset: 0x00219A60
		private void txtSurcharge_TextChanged(object sender, EventArgs e)
		{
			Utility.FormatCurrencyHIS(this.txtSurcharge);
		}

		// Token: 0x06001177 RID: 4471 RVA: 0x0021B870 File Offset: 0x00219A70
		private void txtTenBenhChinh_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				if (!this.InValiMaBenh(this.txtMaBenhChinh.Text))
				{
					this.DSACH_ICD(this.txtTenBenhChinh, DmucChung.Columns.Ten, 0);
					this.txtMaBenhphu.Focus();
				}
				else
				{
					this.txtMaBenhphu.Focus();
				}
			}
		}

		// Token: 0x06001178 RID: 4472 RVA: 0x0021B8D8 File Offset: 0x00219AD8
		private void txtTenBenhChinh_TextChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.txtMaBenhChinh.TextLength <= 0)
				{
					this.txtMaBenhChinh.ResetText();
				}
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình xử lý sự kiện");
			}
		}

		// Token: 0x06001179 RID: 4473 RVA: 0x0021B92C File Offset: 0x00219B2C
		private void txtTenBenhPhu_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				if (this.hasMorethanOne)
				{
					this.DSACH_ICD(this.txtTenBenhPhu, DmucChung.Columns.Ten, 1);
					this.txtTenBenhPhu.Focus();
				}
				else
				{
					this.txtTenBenhPhu.Focus();
				}
			}
		}

		// Token: 0x0600117A RID: 4474 RVA: 0x0021B98C File Offset: 0x00219B8C
		private void txtTenBenhPhu_TextChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.txtTenBenhPhu.TextLength <= 0)
				{
					this.Selected = false;
					this.txtMaBenhphu.ResetText();
				}
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình xử lý sự kiện");
			}
		}

		// Token: 0x0600117B RID: 4475 RVA: 0x0021B9E8 File Offset: 0x00219BE8
		private void UpdateChiDanThem()
		{
			if (!string.IsNullOrEmpty(this.txtChiDanThem.Text))
			{
				new Delete().From(DmucChung.Schema).Where(DmucChung.Columns.Loai).IsEqualTo("CDDT").And(DmucChung.Columns.NguoiTao).IsEqualTo(globalVariables.UserName).And(DmucChung.Columns.Ma).IsEqualTo(Utility.UnSignedCharacter(this.txtChiDanThem.Text.ToUpper())).Execute();
				DmucChung dmucChung = new DmucChung();
				dmucChung.NguoiTao = globalVariables.UserName;
				dmucChung.NgayTao = new DateTime?(globalVariables.SysDate);
				dmucChung.Ten = Utility.sDbnull(Utility.chuanhoachuoi(this.txtChiDanThem.Text.Trim()));
				dmucChung.TrangThai = 1;
				dmucChung.MotaThem = Utility.sDbnull(Utility.chuanhoachuoi(this.txtChiDanThem.Text.Trim()));
				dmucChung.Ma = Utility.UnSignedCharacter(dmucChung.Ten.ToUpper());
				dmucChung.Loai = "CDDT";
				dmucChung.IsNew = true;
				dmucChung.Save();
			}
		}

		// Token: 0x0600117C RID: 4476 RVA: 0x0021BB10 File Offset: 0x00219D10
		private void UpdateDataWhenChanged()
		{
			try
			{
				decimal num = Utility.DecimaltoDbnull(this.m_dtDonthuocChitiet.Compute("SUM(TT_BN)", "1=1"), "0");
				Utility.SetMsg(this.StatusBar.Panels["Tongtien"], "Tổng tiền BN: " + string.Format(Utility.FormatDecimal(), num));
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600117D RID: 4477 RVA: 0x0021BB90 File Offset: 0x00219D90
		private void UpdateDetailID(Dictionary<long, long> lstPresDetail)
		{
			if (lstPresDetail.Count > 0)
			{
				foreach (object obj in this.m_dtDonthuocChitiet.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (lstPresDetail.ContainsKey(Utility.Int64Dbnull(dataRow[KcbDonthuocChitiet.Columns.IdThuockho])))
					{
						dataRow[KcbDonthuocChitiet.Columns.IdChitietdonthuoc] = lstPresDetail[Utility.Int64Dbnull(dataRow[KcbDonthuocChitiet.Columns.IdThuockho])];
					}
				}
				this.m_dtDonthuocChitiet.AcceptChanges();
				this.CreateViewTable();
			}
		}

		// Token: 0x0600117E RID: 4478 RVA: 0x0021BC64 File Offset: 0x00219E64
		private void UpdatePres()
		{
			Dictionary<long, long> lstPresDetail = new Dictionary<long, long>();
			KcbDonthuocChitiet[] array = this.CreateArrayPresDetail();
			if (array != null)
			{
				this._actionResult = this._KEDONTHUOC.CapnhatDonthuoc(this.objLuotkham, this.CreateNewPres(), array, this._KcbChandoanKetluan, ref this.IdDonthuoc, ref lstPresDetail);
				ActionResult actionResult = this._actionResult;
				if (actionResult != ActionResult.Error)
				{
					if (actionResult == ActionResult.Success)
					{
						this.UpdateChiDanThem();
						this.setMsg(this.lblMsg, "Bạn thực hiện lưu đơn " + ((this.KIEU_THUOC_VT == "THUOC") ? "thuốc" : "vật tư") + " thành công", false);
						this.UpdateDetailID(lstPresDetail);
						this.m_blnCancel = false;
					}
				}
				else
				{
					this.setMsg(this.lblMsg, "Lỗi trong quá trình lưu đơn " + ((this.KIEU_THUOC_VT == "THUOC") ? "thuốc" : "vật tư"), true);
				}
			}
		}

		// Token: 0x0600117F RID: 4479 RVA: 0x0021BD5C File Offset: 0x00219F5C
		private void UpdatePres(KcbDonthuocChitiet[] arrPresDetail)
		{
			Dictionary<long, long> lstPresDetail = new Dictionary<long, long>();
			if (arrPresDetail != null)
			{
				this._actionResult = this._KEDONTHUOC.CapnhatDonthuoc(this.objLuotkham, this.CreateNewPres(), arrPresDetail, this._KcbChandoanKetluan, ref this.IdDonthuoc, ref lstPresDetail);
				ActionResult actionResult = this._actionResult;
				if (actionResult != ActionResult.Error)
				{
					if (actionResult == ActionResult.Success)
					{
						this.UpdateChiDanThem();
						this.setMsg(this.lblMsg, "Bạn thực hiện lưu đơn " + ((this.KIEU_THUOC_VT == "THUOC") ? "thuốc" : "vật tư") + " thành công", false);
						this.UpdateDetailID(lstPresDetail);
						this.m_blnCancel = false;
					}
				}
				else
				{
					this.setMsg(this.lblMsg, "Lỗi trong quá trình lưu đơn " + ((this.KIEU_THUOC_VT == "THUOC") ? "thuốc" : "vật tư"), true);
				}
			}
		}

		// Token: 0x06001180 RID: 4480 RVA: 0x0021BE4C File Offset: 0x0021A04C
		private void Updatethuoctutuc()
		{
			try
			{
				if (Utility.isValidGrid(this.grdPresDetail))
				{
					int num = Utility.Int32Dbnull(this.grdPresDetail.GetValue(KcbDonthuocChitiet.Columns.IdChitietdonthuoc));
					decimal d = Utility.Int32Dbnull(this.grdPresDetail.GetValue(KcbDonthuocChitiet.Columns.DonGia));
					int num2 = Utility.Int32Dbnull(this.grdPresDetail.GetValue(KcbDonthuocChitiet.Columns.IdThuoc));
					foreach (object obj in this.m_dtDonthuocChitiet.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						if (Utility.Int32Dbnull(dataRow[KcbDonthuocChitiet.Columns.DonGia], -1) == d && Utility.Int32Dbnull(dataRow[KcbDonthuocChitiet.Columns.IdThuoc], -1) == num2)
						{
							dataRow[KcbDonthuocChitiet.Columns.TuTuc] = 1;
							if (this.tu_tuc == 0)
							{
								decimal num3;
								if (this.objLuotkham.DungTuyen == 1)
								{
									num3 = Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.DonGia], 0) * (Utility.DecimaltoDbnull(this.objLuotkham.PtramBhyt, 0) / 100m);
								}
								else if (this.objLuotkham.TrangthaiNoitru <= 0)
								{
									num3 = Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.DonGia], 0) * (Utility.DecimaltoDbnull(this.objLuotkham.PtramBhyt, 0) / 100m);
								}
								else
								{
									num3 = Utility.DecimaltoDbnull(dataRow[KcbChidinhclsChitiet.Columns.DonGia], 0) * (Utility.DecimaltoDbnull(this.objLuotkham.PtramBhytGoc, 0) / 100m) * (this.BHYT_PTRAM_TRAITUYENNOITRU / 100m);
								}
								decimal num4 = Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.DonGia], 0) - num3;
								dataRow[KcbDonthuocChitiet.Columns.BhytChitra] = num3;
								dataRow[KcbDonthuocChitiet.Columns.BnhanChitra] = num4;
							}
							else
							{
								dataRow[KcbDonthuocChitiet.Columns.PtramBhyt] = 0;
								dataRow[KcbDonthuocChitiet.Columns.BhytChitra] = 0;
								dataRow[KcbDonthuocChitiet.Columns.BnhanChitra] = Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.DonGia], 0);
							}
						}
					}
					this.CreateViewTable();
				}
			}
			catch
			{
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06001181 RID: 4481 RVA: 0x0021C198 File Offset: 0x0021A398
		// (set) Token: 0x06001182 RID: 4482 RVA: 0x0021C1B5 File Offset: 0x0021A3B5
		public string _Chandoan
		{
			get
			{
				return this.txtChanDoan.Text;
			}
			set
			{
				this.txtChanDoan._Text = value;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06001183 RID: 4483 RVA: 0x0021C1C8 File Offset: 0x0021A3C8
		// (set) Token: 0x06001184 RID: 4484 RVA: 0x0021C1E5 File Offset: 0x0021A3E5
		public string _MabenhChinh
		{
			get
			{
				return this.txtMaBenhChinh.Text;
			}
			set
			{
				this.txtMaBenhChinh.Text = value;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06001185 RID: 4485 RVA: 0x0021C1F8 File Offset: 0x0021A3F8
		// (set) Token: 0x06001186 RID: 4486 RVA: 0x0021C20F File Offset: 0x0021A40F
		private int ID_Goi_Dvu { get; set; }

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06001187 RID: 4487 RVA: 0x0021C218 File Offset: 0x0021A418
		// (set) Token: 0x06001188 RID: 4488 RVA: 0x0021C22F File Offset: 0x0021A42F
		public string MaDoiTuong { get; set; }

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06001189 RID: 4489 RVA: 0x0021C238 File Offset: 0x0021A438
		// (set) Token: 0x0600118A RID: 4490 RVA: 0x0021C24F File Offset: 0x0021A44F
		public KcbLuotkham objLuotkham { get; set; }

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600118B RID: 4491 RVA: 0x0021C258 File Offset: 0x0021A458
		// (set) Token: 0x0600118C RID: 4492 RVA: 0x0021C26F File Offset: 0x0021A46F
		public KcbDanhsachBenhnhan objBenhnhan { get; set; }

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600118D RID: 4493 RVA: 0x0021C278 File Offset: 0x0021A478
		// (set) Token: 0x0600118E RID: 4494 RVA: 0x0021C28F File Offset: 0x0021A48F
		public KcbDangkyKcb objRegExam { get; set; }

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600118F RID: 4495 RVA: 0x0021C298 File Offset: 0x0021A498
		// (set) Token: 0x06001190 RID: 4496 RVA: 0x0021C2AF File Offset: 0x0021A4AF
		public NoitruPhieudieutri objPhieudieutriNoitru { get; set; }

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06001191 RID: 4497 RVA: 0x0021C2B8 File Offset: 0x0021A4B8
		// (set) Token: 0x06001192 RID: 4498 RVA: 0x0021C2CF File Offset: 0x0021A4CF
		public int m_intKieudonthuoc { get; set; }

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06001193 RID: 4499 RVA: 0x0021C2D8 File Offset: 0x0021A4D8
		// (set) Token: 0x06001194 RID: 4500 RVA: 0x0021C2EF File Offset: 0x0021A4EF
		public int TrongGoi { get; set; }

		// Token: 0x06001195 RID: 4501 RVA: 0x0021C2F8 File Offset: 0x0021A4F8
		private void panel3_Paint(object sender, PaintEventArgs e)
		{
		}

		// Token: 0x04001CA9 RID: 7337
		private decimal BHYT_PTRAM_TRAITUYENNOITRU = 0m;

		// Token: 0x04001CAA RID: 7338
		private ActionResult _actionResult = ActionResult.Error;

		// Token: 0x04001CAB RID: 7339
		private bool _Found = false;

		// Token: 0x04001CAC RID: 7340
		public KcbChandoanKetluan _KcbChandoanKetluan;

		// Token: 0x04001CAD RID: 7341
		private KCB_KEDONTHUOC _KEDONTHUOC = new KCB_KEDONTHUOC();

		// Token: 0x04001CAE RID: 7342
		private MoneyByLetter _moneyByLetter = new MoneyByLetter();

		// Token: 0x04001CAF RID: 7343
		private string _rowFilter = "1=1";

		// Token: 0x04001CB0 RID: 7344
		private ActionResult _temp = ActionResult.Success;

		// Token: 0x04001CB1 RID: 7345
		private bool AllowTextChanged = false;

		// Token: 0x04001CB2 RID: 7346
		private bool APDUNG_GIATHUOC_DOITUONG = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("APDUNG_GIATHUOC_DOITUONG", "0", true), 0) == 1;

		// Token: 0x04001CB3 RID: 7347
		public bool m_blnCancel = true;

		// Token: 0x04001CB4 RID: 7348
		private bool blnHasLoaded = false;

		// Token: 0x04001CB5 RID: 7349
		public CallActionKieuKeDon CallActionKeDon = CallActionKieuKeDon.TheoDoiTuong;

		// Token: 0x04001CB6 RID: 7350
		private long currentIdthuockho = 0L;

		// Token: 0x04001CB7 RID: 7351
		public DataTable dt_ICD = new DataTable();

		// Token: 0x04001CB8 RID: 7352
		public DataTable dt_ICD_PHU = new DataTable();

		// Token: 0x04001CB9 RID: 7353
		private DataTable dtStockList = null;

		// Token: 0x04001CBA RID: 7354
		public action em_Action = action.Insert;

		// Token: 0x04001CBB RID: 7355
		public CallAction em_CallAction = CallAction.FromMenu;

		// Token: 0x04001CBC RID: 7356
		private bool FilterAgain;

		// Token: 0x04001CBD RID: 7357
		private bool Giathuoc_quanhe = false;

		// Token: 0x04001CBE RID: 7358
		private bool hasChanged = false;

		// Token: 0x04001CBF RID: 7359
		private bool hasMorethanOne = true;

		// Token: 0x04001CC0 RID: 7360
		public int id_kham = -1;

		// Token: 0x04001CC1 RID: 7361
		private long IdDonthuoc = -1L;

		// Token: 0x04001CC2 RID: 7362
		private bool isLike = true;

		// Token: 0x04001CC3 RID: 7363
		public bool isLoaded = false;

		// Token: 0x04001CC4 RID: 7364
		private bool isSaved = false;

		// Token: 0x04001CC5 RID: 7365
		private string LOAIKHOTHUOC = "KHO";

		// Token: 0x04001CC6 RID: 7366
		private Dictionary<long, string> lstChangeData = new Dictionary<long, string>();

		// Token: 0x04001CC7 RID: 7367
		private bool m_blnGetDrugCodeFromList = false;

		// Token: 0x04001CC8 RID: 7368
		private decimal m_decPrice = 0m;

		// Token: 0x04001CC9 RID: 7369
		private DataTable m_dtCD_DVD = new DataTable();

		// Token: 0x04001CCA RID: 7370
		public DataTable m_dtDonthuocChitiet = new DataTable();

		// Token: 0x04001CCB RID: 7371
		public DataTable m_dtDonthuocChitiet_View = new DataTable();

		// Token: 0x04001CCC RID: 7372
		public DataTable m_dtDanhmucthuoc = new DataTable();

		// Token: 0x04001CCD RID: 7373
		private decimal m_Surcharge = 0m;

		// Token: 0x04001CCE RID: 7374
		private bool Manual = false;

		// Token: 0x04001CCF RID: 7375
		private QheDoituongThuoc objectPolicy = null;

		// Token: 0x04001CD0 RID: 7376
		private QheDoituongThuoc objectPolicyTutuc = null;

		// Token: 0x04001CD1 RID: 7377
		public short ObjectType_Id = -1;

		// Token: 0x04001CD2 RID: 7378
		private string rowFilter = "1=2";

		// Token: 0x04001CD3 RID: 7379
		private bool Selected;

		// Token: 0x04001CD4 RID: 7380
		private string strSaveandprintPath = Application.StartupPath + "\\CAUHINH\\SaveAndPrintConfigKedonthuoc.txt";

		// Token: 0x04001CD5 RID: 7381
		private string TEN_BENHPHU = "";

		// Token: 0x04001CD6 RID: 7382
		private int tu_tuc = 0;

		// Token: 0x04001CD7 RID: 7383
		public int v_Patient_ID = -1;

		// Token: 0x04001CD8 RID: 7384
		public string v_PatientCode = "";

		// Token: 0x04001CD9 RID: 7385
		public int noitru = 0;

		// Token: 0x04001CDA RID: 7386
		public int departmentID = -1;

		// Token: 0x04001CDB RID: 7387
		public string KIEU_THUOC_VT = "THUOC";

		// Token: 0x04001CDC RID: 7388
		public int id_goidv = -1;

		// Token: 0x04001CDD RID: 7389
		public byte trong_goi = 0;

		// Token: 0x04001CDE RID: 7390
		public bool forced2Add = false;

		// Token: 0x04001CDF RID: 7391
		private TDmucKho objDKho = null;

		// Token: 0x04001CE0 RID: 7392
		private DataTable m_dtqheCamchidinhChungphieu = new DataTable();

		// Token: 0x04001CE1 RID: 7393
		private DataTable m_dtDulieuTiemchungBN = new DataTable();

		// Token: 0x04001CE2 RID: 7394
		private DataTable m_dtCongtiem = new DataTable();

		// Token: 0x04001CE3 RID: 7395
		private bool AllowDrugChanged = false;

		// Token: 0x04001CE4 RID: 7396
		private int id_thuockho = -1;

		// Token: 0x04001CE5 RID: 7397
		private string madoituong_gia = "DV";
	}
}
