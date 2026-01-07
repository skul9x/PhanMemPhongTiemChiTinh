using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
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
using Microsoft.VisualBasic;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.NGHIEPVU.THUOC;
using VNS.HIS.UCs;
using VNS.HIS.UI.DANHMUC;
using VNS.Libs;
using VNS.Libs.AppUI;
using VNS.Properties;
using VNS.UCs;

namespace VNS.HIS.UI.NGOAITRU
{
	// Token: 0x02000116 RID: 278
	public partial class frm_kedonthuoctaiquay : Form
	{
		// Token: 0x06001D23 RID: 7459 RVA: 0x0038E9A8 File Offset: 0x0038CBA8
		public frm_kedonthuoctaiquay()
		{
			this.InitializeComponent();
			this.txtNgheNghiep._OnShowData += this.txtNgheNghiep__OnShowData;
			this.txtChiDanThem._OnShowData += this.txtChiDanThem__OnShowData;
			this.dtpBOD.TextChanged += this.dtpBOD_TextChanged;
			base.KeyPreview = true;
			this.dtpBOD.Value = (this.dtpCreatedDate.Value = (this.dtNgayIn.Value = (this.dtNgayKhamLai.Value = globalVariables.SysDate)));
			this.InitEvents();
			this.CauHinh();
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06001D24 RID: 7460 RVA: 0x0038EC10 File Offset: 0x0038CE10
		// (set) Token: 0x06001D25 RID: 7461 RVA: 0x0038EC27 File Offset: 0x0038CE27
		public byte Noi_tru { get; set; }

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06001D26 RID: 7462 RVA: 0x0038EC30 File Offset: 0x0038CE30
		// (set) Token: 0x06001D27 RID: 7463 RVA: 0x0038EC47 File Offset: 0x0038CE47
		public int PreType { get; set; }

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06001D28 RID: 7464 RVA: 0x0038EC50 File Offset: 0x0038CE50
		// (set) Token: 0x06001D29 RID: 7465 RVA: 0x0038EC67 File Offset: 0x0038CE67
		public int TrongGoi { get; set; }

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x06001D2A RID: 7466 RVA: 0x0038EC70 File Offset: 0x0038CE70
		// (remove) Token: 0x06001D2B RID: 7467 RVA: 0x0038ECAC File Offset: 0x0038CEAC
		public event frm_kedonthuoctaiquay.OnPayment _OnPayment;

		// Token: 0x06001D2C RID: 7468 RVA: 0x0038ED1C File Offset: 0x0038CF1C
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

		// Token: 0x06001D2D RID: 7469 RVA: 0x0038EF2C File Offset: 0x0038D12C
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

		// Token: 0x06001D2E RID: 7470 RVA: 0x0038F048 File Offset: 0x0038D248
		private void AddPreDetail()
		{
			try
			{
				string text = string.Empty;
				string text2 = string.Empty;
				this.setMsg(this.lblMsg, "", false);
				this.tu_tuc = (this.chkTutuc.Checked ? 1 : 0);
				if (Utility.Int32Dbnull(this.txtDrugID.Text) < 0)
				{
					this.txtdrug.Focus();
					this.txtdrug.SelectAll();
				}
				else if (Utility.DecimaltoDbnull(this.txtSoluong.Text) <= 0m)
				{
					this.setMsg(this.lblMsg, "Số lượng thuốc phải lớn hơn 0", true);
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
					if (CommonLoadDuoc.IsKiemTraTonKho(Utility.Int32Dbnull(this.cboStock.SelectedValue, 0)))
					{
						decimal num = CommonLoadDuoc.SoLuongTonTrongKho(-1L, Utility.Int32Dbnull(this.cboStock.SelectedValue), Utility.Int32Dbnull(this.txtDrugID.Text, -1), (long)(this.txtdrug.GridView ? this.id_thuockho : this.txtdrug.id_thuockho), new int?(Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KIEMTRATHUOC_CHOXACNHAN", "1", false), 1)), 0);
						if (Utility.DecimaltoDbnull(this.txtSoluong.Text, 0) > num)
						{
							Utility.ShowMsg(string.Format("Số lượng thuốc cấp phát {0} vượt quá số lượng thuốc trong kho {1}.\nCó thể trong lúc bạn chọn thuốc chưa kịp đưa vào đơn, các Bác sĩ khác hoặc Dược sĩ đã kê hoặc cấp phát mất một lượng thuốc so với thời điểm bạn chọn.\nMời bạn liên hệ phòng Dược kiểm tra lại", this.txtSoluong.Text, num), "Cảnh báo", MessageBoxIcon.Hand);
							this.txtSoluong.Focus();
							return;
						}
					}
					DataTable objThuocKhoCollection = new XuatThuoc().GetObjThuocKhoCollection(Utility.Int32Dbnull(this.cboStock.SelectedValue, 0), Utility.Int32Dbnull(this.txtDrugID.Text, -1), this.txtdrug.GridView ? this.id_thuockho : this.txtdrug.id_thuockho, (int)Utility.DecimaltoDbnull(this.txtSoluong.Text, 0), 1, 0, 0, 0);
					List<KcbDonthuocChitiet> list = new List<KcbDonthuocChitiet>();
					foreach (object obj in objThuocKhoCollection.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						int num2 = Utility.Int32Dbnull(dataRow[TThuockho.Columns.SoLuong], 0);
						if (num2 > 0)
						{
							DataRow[] array = this.m_dtDonthuocChitiet.Select(TThuockho.Columns.IdThuockho + "=" + Utility.sDbnull(dataRow[TThuockho.Columns.IdThuockho]));
							if (array.Length > 0)
							{
								array[0][KcbDonthuocChitiet.Columns.SoLuong] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) + num2;
								array[0][KcbDonthuocChitiet.Columns.SluongMua] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SluongMua]) + num2;
								array[0]["TT_KHONG_PHUTHU"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.DonGia]);
								array[0]["TT"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.DonGia]) + Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu]));
								array[0]["TT_BHYT"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BhytChitra]);
								array[0]["TT_BN"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BnhanChitra], 0) + Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu], 0));
								array[0]["TT_PHUTHU"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu], 0);
								array[0]["TT_BN_KHONG_PHUTHU"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BnhanChitra], 0);
								this.AddtoView(array[0], num2);
								list.Add(this.GetNewItem(array[0]));
							}
							else
							{
								DataRow dataRow2 = this.m_dtDonthuocChitiet.NewRow();
								dataRow2[DmucThuoc.Columns.TenThuoc] = Utility.sDbnull(this.txtDrug_Name.Text, "");
								dataRow2[KcbDonthuocChitiet.Columns.SoLuong] = num2;
								dataRow2[KcbDonthuocChitiet.Columns.SluongMua] = num2;
								dataRow2[KcbDonthuocChitiet.Columns.PhuThu] = 0;
								dataRow2[KcbDonthuocChitiet.Columns.IdThuoc] = Utility.Int32Dbnull(this.txtDrugID.Text, -1);
								dataRow2[KcbDonthuocChitiet.Columns.IdDonthuoc] = this.IdDonthuoc;
								dataRow2["IsNew"] = 1;
								dataRow2[KcbDonthuocChitiet.Columns.IdThuockho] = Utility.Int64Dbnull(dataRow[TThuockho.Columns.IdThuockho], 0);
								dataRow2[KcbDonthuocChitiet.Columns.GiaNhap] = Utility.DecimaltoDbnull(dataRow[TThuockho.Columns.GiaNhap], 0);
								dataRow2[KcbDonthuocChitiet.Columns.GiaBan] = Utility.DecimaltoDbnull(this.txtPrice.Text, 0);
								dataRow2[KcbDonthuocChitiet.Columns.GiaBhyt] = Utility.DecimaltoDbnull(dataRow[TThuockho.Columns.GiaBhyt], 0);
								dataRow2[KcbDonthuocChitiet.Columns.Vat] = Utility.DecimaltoDbnull(dataRow[TThuockho.Columns.Vat], 0);
								dataRow2[KcbDonthuocChitiet.Columns.SoLo] = Utility.sDbnull(dataRow[TThuockho.Columns.SoLo], "");
								dataRow2[KcbDonthuocChitiet.Columns.SoDky] = Utility.sDbnull(dataRow[TThuockho.Columns.SoDky], "");
								dataRow2[KcbDonthuocChitiet.Columns.SoQdinhthau] = Utility.sDbnull(dataRow[TThuockho.Columns.SoQdinhthau], "");
								dataRow2[KcbDonthuocChitiet.Columns.MaNhacungcap] = Utility.sDbnull(dataRow[TThuockho.Columns.MaNhacungcap], "");
								dataRow2["ten_donvitinh"] = this.txtDonViDung.Text;
								dataRow2["sNgay_hethan"] = Utility.sDbnull(dataRow["sNgay_hethan"]);
								dataRow2[KcbDonthuocChitiet.Columns.NgayHethan] = dataRow[TThuockho.Columns.NgayHethan];
								dataRow2[KcbDonthuocChitiet.Columns.IdKho] = Utility.Int32Dbnull(this.cboStock.SelectedValue, -1);
								dataRow2[TDmucKho.Columns.TenKho] = Utility.sDbnull(this.cboStock.Text, -1);
								dataRow2[KcbDonthuocChitiet.Columns.DonviTinh] = this.txtDonViDung.Text;
								dataRow2[DmucThuoc.Columns.HoatChat] = this.txtBietduoc.Text;
								dataRow2[KcbDonthuocChitiet.Columns.ChidanThem] = this.txtChiDanThem.Text;
								dataRow2[KcbDonthuocChitiet.Columns.MotaThem] = Utility.sDbnull(this.txtChiDanThem.Text);
								dataRow2["mota_them_chitiet"] = Utility.sDbnull(this.txtChiDanDungThuoc.Text);
								dataRow2[KcbDonthuocChitiet.Columns.CachDung] = Utility.sDbnull(this.txtCachDung.Text);
								dataRow2[KcbDonthuocChitiet.Columns.SoluongDung] = Utility.sDbnull(this.txtSoLuongDung.Text);
								dataRow2[KcbDonthuocChitiet.Columns.SolanDung] = Utility.sDbnull(this.txtSolan.Text);
								dataRow2["ma_loaithuoc"] = this.txtdrugtypeCode.Text;
								dataRow2[KcbDonthuocChitiet.Columns.TrangthaiThanhtoan] = 0;
								dataRow2[KcbDonthuocChitiet.Columns.SttIn] = this.GetMaxSTT(this.m_dtDonthuocChitiet);
								dataRow2[KcbDonthuocChitiet.Columns.TuTuc] = 0;
								dataRow2[KcbDonthuocChitiet.Columns.DonGia] = Utility.DecimaltoDbnull(this.txtPrice.Text, 0);
								dataRow2[KcbDonthuocChitiet.Columns.PtramBhyt] = 0;
								dataRow2[KcbDonthuocChitiet.Columns.MaDoituongKcb] = "DV";
								dataRow2[KcbDonthuocChitiet.Columns.PhuthuDungtuyen] = 0;
								dataRow2[KcbDonthuocChitiet.Columns.PhuthuTraituyen] = 0;
								dataRow2[KcbDonthuocChitiet.Columns.BhytChitra] = 0;
								dataRow2[KcbDonthuocChitiet.Columns.PtramBhyt] = 0;
								dataRow2[KcbDonthuocChitiet.Columns.BhytChitra] = 0;
								dataRow2[KcbDonthuocChitiet.Columns.BnhanChitra] = Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.DonGia], 0);
								dataRow2[KcbDonthuocChitiet.Columns.KieuBiendong] = dataRow["kieubiendong"];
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
									this.AddtoView(dataRow2, num2);
									list.Add(this.GetNewItem(dataRow2));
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
					if (this.chkAutoSaveSotaydonthuoc.Checked)
					{
						this.cmdLuuchidan_Click(this.cmdLuuchidan, new EventArgs());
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
				Utility.ShowMsg(ex.ToString());
			}
			finally
			{
				this.cboStock.Enabled = false;
			}
		}

		// Token: 0x06001D2F RID: 7471 RVA: 0x0038FF34 File Offset: 0x0038E134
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
			if (array.Length > 0 && this.m_dtDonthuocChitiet.Select(KcbDonthuocChitiet.Columns.IdThuoc + "<>" + id_thuoc).Length > 0)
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
					DataRow[] array2 = this._mDtqheCamchidinhChungphieu.Select(QheCamchidinhChungphieu.Columns.IdDichvu + "=" + id_thuoc);
					DataRow[] array3 = this._mDtqheCamchidinhChungphieu.Select(QheCamchidinhChungphieu.Columns.IdDichvuCamchidinhchung + "=" + id_thuoc);
					foreach (DataRow dataRow in array2)
					{
						DataRow[] array5 = this.m_dtDonthuocChitiet.Select(KcbDonthuocChitiet.Columns.IdThuoc + "=" + Utility.sDbnull(dataRow[QheCamchidinhChungphieu.Columns.IdDichvuCamchidinhchung]));
						if (array5.Length > 0)
						{
							foreach (DataRow dataRow2 in array5)
							{
								string text2 = string.Empty;
								string item = id_thuoc + "-" + Utility.sDbnull(dataRow2[KcbDonthuocChitiet.Columns.IdThuoc], "");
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
								string item = id_thuoc + "-" + Utility.sDbnull(dataRow2[KcbDonthuocChitiet.Columns.IdThuoc], "");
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

		// Token: 0x06001D30 RID: 7472 RVA: 0x00390324 File Offset: 0x0038E524
		private void AddQuantity(int id_thuoc, int id_thuockho, int newQuantity)
		{
			try
			{
				this.tu_tuc = (this.chkTutuc.Checked ? 1 : 0);
				this.setMsg(this.lblMsg, "", false);
				if (CommonLoadDuoc.IsKiemTraTonKho(Utility.Int32Dbnull(this.cboStock.SelectedValue, 0)))
				{
					decimal d = CommonLoadDuoc.SoLuongTonTrongKho(-1L, Utility.Int32Dbnull(this.cboStock.SelectedValue), id_thuoc, (long)id_thuockho, new int?(Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KIEMTRATHUOC_CHOXACNHAN", "1", false), 1)), 0);
					if (newQuantity > d)
					{
						Utility.ShowMsg("Số lượng thuốc cấp phát vượt quá số lượng thuốc trong kho. Mời bạn kiểm tra lại", "Cảnh báo", MessageBoxIcon.Hand);
						this.txtSoluong.Focus();
						return;
					}
				}
				DataTable objThuocKhoCollection = new XuatThuoc().GetObjThuocKhoCollection(Utility.Int32Dbnull(this.cboStock.SelectedValue, 0), id_thuoc, id_thuockho, newQuantity, 1, 0, 0, 0);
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
							newQuantity -= num;
							array[0]["TT_KHONG_PHUTHU"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.DonGia]);
							array[0]["TT"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.DonGia]) + Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu]));
							array[0]["TT_BHYT"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BhytChitra]);
							array[0]["TT_BN"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BnhanChitra], 0) + Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu], 0));
							array[0]["TT_PHUTHU"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu], 0);
							array[0]["TT_BN_KHONG_PHUTHU"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BnhanChitra], 0);
							this.AddtoView(array[0], num);
							list.Add(this.GetNewItem(array[0]));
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
							this.GetInfor(id_thuoc, ref text, ref text2, ref value7, ref value, ref value2, ref value3, ref value4, ref value5, ref value6);
							this.txtDrugID.Text = id_thuoc.ToString();
							this.txtDrugID_TextChanged(this.txtDrugID, new EventArgs());
							dataRow2[DmucThuoc.Columns.TenThuoc] = Utility.sDbnull(this.txtDrug_Name.Text, "");
							dataRow2[KcbDonthuocChitiet.Columns.SoLuong] = num;
							dataRow2[KcbDonthuocChitiet.Columns.PhuThu] = 0;
							dataRow2[KcbDonthuocChitiet.Columns.IdThuoc] = id_thuoc;
							dataRow2[KcbDonthuocChitiet.Columns.IdDonthuoc] = this.IdDonthuoc;
							dataRow2["IsNew"] = 1;
							dataRow2[KcbDonthuocChitiet.Columns.IdThuockho] = Utility.Int64Dbnull(dataRow[TThuockho.Columns.IdThuockho], 0);
							dataRow2[KcbDonthuocChitiet.Columns.GiaNhap] = Utility.DecimaltoDbnull(dataRow[TThuockho.Columns.GiaNhap], 0);
							dataRow2[KcbDonthuocChitiet.Columns.GiaBan] = Utility.DecimaltoDbnull(dataRow[TThuockho.Columns.GiaBan], 0);
							dataRow2[KcbDonthuocChitiet.Columns.GiaBhyt] = Utility.DecimaltoDbnull(dataRow[TThuockho.Columns.GiaBhyt], 0);
							dataRow2[KcbDonthuocChitiet.Columns.Vat] = Utility.DecimaltoDbnull(dataRow[TThuockho.Columns.Vat], 0);
							dataRow2[KcbDonthuocChitiet.Columns.SoLo] = Utility.sDbnull(dataRow[TThuockho.Columns.SoLo], "");
							dataRow2[KcbDonthuocChitiet.Columns.MaNhacungcap] = Utility.sDbnull(dataRow[TThuockho.Columns.MaNhacungcap], "");
							dataRow2["ten_donvitinh"] = this.txtDonViDung.Text;
							dataRow2["sNgay_hethan"] = Utility.sDbnull(dataRow["sNgay_hethan"]);
							dataRow2[KcbDonthuocChitiet.Columns.NgayHethan] = dataRow[TThuockho.Columns.NgayHethan];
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
							dataRow2[KcbDonthuocChitiet.Columns.TuTuc] = 0;
							dataRow2[KcbDonthuocChitiet.Columns.DonGia] = ((this.APDUNG_GIATHUOC_DOITUONG || this.Giathuoc_quanhe) ? Utility.DecimaltoDbnull(this.txtPrice.Text, 0) : Utility.DecimaltoDbnull(dataRow[TThuockho.Columns.GiaBan], 0));
							dataRow2[KcbDonthuocChitiet.Columns.PtramBhyt] = 0;
							dataRow2[KcbDonthuocChitiet.Columns.MaDoituongKcb] = "DV";
							dataRow2[KcbDonthuocChitiet.Columns.PtramBhyt] = 0;
							dataRow2[KcbDonthuocChitiet.Columns.BhytChitra] = 0;
							dataRow2[KcbDonthuocChitiet.Columns.BnhanChitra] = Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.DonGia], 0);
							dataRow2["TT_KHONG_PHUTHU"] = Utility.Int32Dbnull(dataRow2[KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.DonGia]);
							dataRow2["TT"] = Utility.Int32Dbnull(dataRow2[KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.DonGia]) + Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.PhuThu]));
							dataRow2["TT_BHYT"] = Utility.Int32Dbnull(dataRow2[KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.BhytChitra]);
							dataRow2["TT_BN"] = Utility.Int32Dbnull(dataRow2[KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.BnhanChitra], 0) + Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.PhuThu], 0));
							dataRow2["TT_PHUTHU"] = Utility.Int32Dbnull(dataRow2[KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.PhuThu], 0);
							dataRow2["TT_BN_KHONG_PHUTHU"] = Utility.Int32Dbnull(dataRow2[KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.BnhanChitra], 0);
							this.m_dtDonthuocChitiet.Rows.Add(dataRow2);
							int num2 = newQuantity - num;
							this.AddtoView(dataRow2, (num2 > 0) ? num : newQuantity);
							list.Add(this.GetNewItem(dataRow2));
						}
					}
				}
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
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg(ex.ToString());
				}
			}
		}

		// Token: 0x06001D31 RID: 7473 RVA: 0x00390E24 File Offset: 0x0038F024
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
				Utility.sDbnull(newDr[KcbDonthuocChitiet.Columns.DonGia], "-1")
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

		// Token: 0x06001D32 RID: 7474 RVA: 0x003911D8 File Offset: 0x0038F3D8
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

		// Token: 0x06001D33 RID: 7475 RVA: 0x003914C8 File Offset: 0x0038F6C8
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

		// Token: 0x06001D34 RID: 7476 RVA: 0x00391534 File Offset: 0x0038F734
		private void BindDoctorAssignInfo()
		{
			try
			{
				DataTable dataTable = THU_VIEN_CHUNG.LaydanhsachBacsi(-1, 0);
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
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001D35 RID: 7477 RVA: 0x003915D8 File Offset: 0x0038F7D8
		private void CauHinh()
		{
			if (PropertyLib._ThamKhamProperties != null)
			{
				this.cboA4.Text = ((PropertyLib._MayInProperties.CoGiayInDonthuoc == Papersize.A4) ? "A4" : "A5");
			}
			this.chkAutoPaymentAfterSave.Checked = PropertyLib._QuaythuocProperties.Tudongthanhtoan;
			this.chkAutoSaveSotaydonthuoc.Checked = PropertyLib._QuaythuocProperties.TuDongLuusotay;
			this.chkBoquachidanthem.Checked = PropertyLib._QuaythuocProperties.BoquaChidanthem;
			this.chkThoatsaukhiluu.Checked = PropertyLib._QuaythuocProperties.CloseAfterSave;
			this.chkAskbeforeDeletedrug.Checked = PropertyLib._QuaythuocProperties.QuestionDelete;
			this.cboPrintPreview.SelectedIndex = (PropertyLib._MayInProperties.PreviewInDonthuoc ? 0 : 1);
			this.cboLaserPrinters.Text = PropertyLib._MayInProperties.TenMayInBienlai;
			if (PropertyLib._ThamKhamProperties != null)
			{
				this.pnlPrint.Visible = PropertyLib._ThamKhamProperties.ChophepIndonthuoc;
				this.chkSaveAndPrint.Checked = PropertyLib._MayInProperties.InDonthuocsaukhiluu;
				this.chkHienthithuoctheonhom.Checked = PropertyLib._ThamKhamProperties.Hienthinhomthuoc;
				globalVariables.KHOKEDON = PropertyLib._ThamKhamProperties.IDKho;
			}
			this.txtChiDanThem.TabStop = !PropertyLib._QuaythuocProperties.BoquaChidanthem;
			this.ModifyButton();
		}

		// Token: 0x06001D36 RID: 7478 RVA: 0x0039173A File Offset: 0x0038F93A
		private void cboA4_SelectedIndexChanged(object sender, EventArgs e)
		{
			PropertyLib._MayInProperties.CoGiayInDonthuoc = ((this.cboA4.SelectedIndex == 0) ? Papersize.A4 : Papersize.A5);
			PropertyLib.SaveProperty(PropertyLib._MayInProperties);
		}

		// Token: 0x06001D37 RID: 7479 RVA: 0x00391765 File Offset: 0x0038F965
		private void cboLaserPrinters_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.SaveDefaultPrinter();
		}

		// Token: 0x06001D38 RID: 7480 RVA: 0x0039176F File Offset: 0x0038F96F
		private void cboPrintPreview_SelectedIndexChanged(object sender, EventArgs e)
		{
			PropertyLib._MayInProperties.PreviewInDonthuoc = (this.cboPrintPreview.SelectedIndex == 0);
			PropertyLib.SaveProperty(PropertyLib._MayInProperties);
		}

		// Token: 0x06001D39 RID: 7481 RVA: 0x00391798 File Offset: 0x0038F998
		private void cboStock_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.blnHasLoaded && this.cboStock.Items.Count > 0 && (this.cboStock.SelectedValue == null || this.cboStock.SelectedValue.ToString() != "-1"))
				{
					globalVariables.KHOKEDON = Utility.Int32Dbnull(this.cboStock.SelectedValue, -1);
					PropertyLib._ThamKhamProperties.IDKho = globalVariables.KHOKEDON;
					PropertyLib.SaveProperty(PropertyLib._ThamKhamProperties);
					int num = Utility.Int32Dbnull(this.cboStock.SelectedValue, -1);
					if (num > 0 && this.blnHasLoaded && this.cboStock.Items.Count > 0)
					{
						this.m_dtDanhmucthuoc = this._KEDONTHUOC.LayThuoctrongkhokedon(num, "THUOC", "DV", 0, 0, globalVariables.MA_KHOA_THIEN);
						this.ProcessData();
						TDmucKho tdmucKho = ReadOnlyRecord<TDmucKho>.FetchByID(num);
						this.rowFilter = "1=1";
						this.txtdrug.AllowedSelectPrice = Utility.Byte2Bool(tdmucKho.ChophepChongia.Value);
						this.txtdrug.dtData = this.m_dtDanhmucthuoc;
						this.txtdrug.ChangeDataSource();
						this.txtdrug.Focus();
						this.txtdrug.SelectAll();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06001D3A RID: 7482 RVA: 0x0039193C File Offset: 0x0038FB3C
		private void ChiDanThuoc()
		{
			string containGuide = this.GetContainGuide();
			this.txtChiDanDungThuoc.Text = containGuide;
		}

		// Token: 0x06001D3B RID: 7483 RVA: 0x0039195E File Offset: 0x0038FB5E
		private void chkAskbeforeDeletedrug_CheckedChanged(object sender, EventArgs e)
		{
			PropertyLib._ThamKhamProperties.Hoitruockhixoathuoc = this.chkAskbeforeDeletedrug.Checked;
			PropertyLib.SaveProperty(PropertyLib._ThamKhamProperties);
		}

		// Token: 0x06001D3C RID: 7484 RVA: 0x00391984 File Offset: 0x0038FB84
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
						GroupPrefix = "Loại thuốc: "
					};
					this.grdPresDetail.RootTable.Groups.Add(group);
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001D3D RID: 7485 RVA: 0x00391A40 File Offset: 0x0038FC40
		private void chkNgayTaiKham_CheckedChanged(object sender, EventArgs e)
		{
			this.dtNgayKhamLai.Enabled = this.chkNgayTaiKham.Checked;
		}

		// Token: 0x06001D3E RID: 7486 RVA: 0x00391A5C File Offset: 0x0038FC5C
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

		// Token: 0x06001D3F RID: 7487 RVA: 0x00391ABC File Offset: 0x0038FCBC
		private void ClearControl()
		{
			foreach (object obj in this.pnlKedon.Controls)
			{
				Control control = (Control)obj;
				if (control is EditBox)
				{
					((EditBox)control).Clear();
				}
				if (control is TextBox)
				{
					((TextBox)control).Clear();
				}
				this.txtSoluong.Text = "1";
				this.txtChiDanDungThuoc.Clear();
			}
			this.ModifyButton();
		}

		// Token: 0x06001D40 RID: 7488 RVA: 0x00391B80 File Offset: 0x0038FD80
		private void cmdAddDetail_Click(object sender, EventArgs e)
		{
			this.AddPreDetail();
			this.Manual = true;
		}

		// Token: 0x06001D41 RID: 7489 RVA: 0x00391B91 File Offset: 0x0038FD91
		private void cmdCauHinh_Click(object sender, EventArgs e)
		{
			new frm_Properties(PropertyLib._ThamKhamProperties).ShowDialog();
			this.CauHinh();
		}

		// Token: 0x06001D42 RID: 7490 RVA: 0x00391BAC File Offset: 0x0038FDAC
		private void cmdDelete_Click(object sender, EventArgs e)
		{
			try
			{
				this.setMsg(this.lblMsg, "", false);
				if (this.grdPresDetail.GetCheckedRows().Length <= 0)
				{
					this.setMsg(this.lblMsg, "Bạn phải chọn thuốc để xóa", true);
					this.grdPresDetail.Focus();
				}
				else
				{
					string text = "";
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
					if (!PropertyLib._QuaythuocProperties.QuestionDelete || Utility.AcceptQuestion("Bạn Có muốn xóa các thuốc đang chọn hay không?", "thông báo xóa", true))
					{
						foreach (GridEXRow gridEXRow in this.grdPresDetail.GetCheckedRows())
						{
							List<int> idChitiet = this.GetIdChitiet(Utility.Int32Dbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.IdThuoc].Value, -1), Utility.DecimaltoDbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.DonGia].Value, -1), ref text);
							int num = Utility.Int32Dbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.IdChitietdonthuoc].Value, -1);
							if (num > 0)
							{
								this._KEDONTHUOC.XoaChitietDonthuoc(num);
							}
							gridEXRow.Delete();
							this.deletefromDatatable(idChitiet);
							this.grdPresDetail.UpdateData();
							this.m_dtDonthuocChitiet.AcceptChanges();
						}
						this.m_dtDonthuocChitiet.AcceptChanges();
						this.m_blnCancel = true;
						this.UpdateDataWhenChanged();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.ToString());
			}
		}

		// Token: 0x06001D43 RID: 7491 RVA: 0x00391E40 File Offset: 0x00390040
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

		// Token: 0x06001D44 RID: 7492 RVA: 0x00391E84 File Offset: 0x00390084
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001D45 RID: 7493 RVA: 0x00391E8E File Offset: 0x0039008E
		private void cmdPrintPres_Click(object sender, EventArgs e)
		{
			this.cmdPrintPres.Enabled = false;
			this.cmdSavePres.PerformClick();
			this.PrintPres(Utility.Int32Dbnull(this.txtPres_ID.Text));
			this.cmdPrintPres.Enabled = true;
		}

		// Token: 0x06001D46 RID: 7494 RVA: 0x00391ED0 File Offset: 0x003900D0
		private void cmdSavePres_Click(object sender, EventArgs e)
		{
			try
			{
				this.cmdSavePres.Enabled = false;
				this.isSaved = true;
				if (this.grdPresDetail.RowCount <= 0)
				{
					this.setMsg(this.lblMsg, "Bạn cần kê ít nhất một chi tiết thuốc trong đơn", true);
					this.txtdrug.Focus();
					this.txtdrug.SelectAll();
				}
				else
				{
					List<KcbDonthuocChitiet> changedData = this.GetChangedData();
					if (changedData == null)
					{
						return;
					}
					this.PerformAction(changedData.ToArray());
				}
				if (PropertyLib._QuaythuocProperties.Tudongthanhtoan && this._OnPayment != null)
				{
					this.m_blnCancel = true;
					if (this._OnPayment != null)
					{
						this._OnPayment(this.objBenhnhan.IdBenhnhan);
					}
				}
				this.Manual = false;
				this.hasChanged = false;
				if (PropertyLib._QuaythuocProperties.CloseAfterSave)
				{
					base.Close();
				}
			}
			catch (Exception ex)
			{
				this.cmdSavePres.Enabled = true;
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06001D47 RID: 7495 RVA: 0x0039200C File Offset: 0x0039020C
		private void Prepare4Insert()
		{
			this.m_enAct = action.Insert;
			this.objBenhnhan = null;
			this.txtMaBN.Clear();
			this.txtMaLankham.Clear();
			this.txtTEN_BN.Clear();
			this.txtDiachi.Clear();
			this.txtSoDT.Clear();
			this.m_dtDonthuocChitiet.Rows.Clear();
			this.ModifyButton();
			this.txtTEN_BN.Focus();
		}

		// Token: 0x06001D48 RID: 7496 RVA: 0x00392088 File Offset: 0x00390288
		private void cmdUpdateChiDan_Click(object sender, EventArgs e)
		{
			this.UpdateChiDanThem();
		}

		// Token: 0x06001D49 RID: 7497 RVA: 0x00392094 File Offset: 0x00390294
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
					decimal num2 = CommonLoadDuoc.SoLuongTonTrongKho(-1L, Utility.Int32Dbnull(dataRowView[KcbDonthuocChitiet.Columns.IdKho], -1), (int)Utility.Int16Dbnull(dataRowView[KcbDonthuocChitiet.Columns.IdThuoc], -1), Utility.Int64Dbnull(dataRowView[KcbDonthuocChitiet.Columns.IdThuockho], -1), new int?(Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KIEMTRATHUOC_CHOXACNHAN", "1", false), 1)), 0);
					if (this.m_enAct == action.Update)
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
						Utility.ShowMsg(string.Format("Số lượng thuốc {0}({1}) vượt quá số lượng tồn trong kho{2}({3}) \nBạn cần chỉnh lại số lượng thuốc!", new object[]
						{
							Utility.sDbnull(dataRowView[DmucThuoc.Columns.TenThuoc], ""),
							Utility.Int32Dbnull(dataRowView[KcbDonthuocChitiet.Columns.SoLuong], 0).ToString(),
							Utility.sDbnull(dataRowView[TDmucKho.Columns.TenKho], ""),
							num2.ToString()
						}));
						this._temp = ActionResult.NotEnoughDrugInStock;
						return null;
					}
					array[num] = new KcbDonthuocChitiet();
					array[num].IdDonthuoc = this.IdDonthuoc;
					array[num].IdChitietdonthuoc = (long)Utility.Int32Dbnull(dataRowView[KcbDonthuocChitiet.Columns.IdChitietdonthuoc], -1);
					array[num].IdBenhnhan = new long?(-1L);
					array[num].MaLuotkham = "";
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
					array[num].TuTuc = new byte?(0);
					array[num].SoLuong = Utility.Int32Dbnull(dataRowView[KcbDonthuocChitiet.Columns.SoLuong], 0);
					array[num].DonGia = Utility.DecimaltoDbnull(dataRowView[KcbDonthuocChitiet.Columns.DonGia], 0);
					array[num].PhuThu = new decimal?(Utility.Int16Dbnull(dataRowView[KcbDonthuocChitiet.Columns.PhuThu], 0));
					array[num].MotaThem = Utility.sDbnull(dataRowView[KcbDonthuocChitiet.Columns.MotaThem], "");
					array[num].ChidanThem = Utility.sDbnull(dataRowView[KcbDonthuocChitiet.Columns.ChidanThem], "");
					array[num].CachDung = Utility.sDbnull(dataRowView[KcbDonthuocChitiet.Columns.CachDung], "");
					array[num].DonviTinh = Utility.sDbnull(dataRowView[KcbDonthuocChitiet.Columns.DonviTinh], "");
					array[num].SolanDung = Utility.sDbnull(dataRowView[KcbDonthuocChitiet.Columns.SolanDung], null);
					array[num].SoluongDung = Utility.sDbnull(dataRowView[KcbDonthuocChitiet.Columns.SoluongDung], null);
					array[num].SluongMua = new decimal?(Utility.Int32Dbnull(dataRowView[KcbDonthuocChitiet.Columns.SoLuong], 0));
					array[num].SluongLinh = new decimal?(0m);
					array[num].TrangThai = new byte?(0);
					array[num].TrangthaiBhyt = new byte?(1);
					array[num].IdThanhtoan = new int?(-1);
					array[num].NgayTao = new DateTime?(globalVariables.SysDate);
					array[num].NguoiTao = globalVariables.UserName;
					array[num].MaDoituongKcb = Utility.sDbnull("DV");
					array[num].BhytChitra = new decimal?(0m);
					array[num].BnhanChitra = new decimal?(Utility.DecimaltoDbnull(dataRowView[KcbDonthuocChitiet.Columns.DonGia], 0));
					array[num].PtramBhyt = new decimal?(0m);
					num++;
				}
			}
			catch (Exception)
			{
			}
			return array;
		}

		// Token: 0x06001D4A RID: 7498 RVA: 0x0039271C File Offset: 0x0039091C
		private KcbDonthuoc CreateNewPres()
		{
			KcbDonthuoc kcbDonthuoc = new KcbDonthuoc
			{
				MaLuotkham = "",
				IdBenhnhan = new long?(-1L),
				MaKhoaThuchien = globalVariables.MA_KHOA_THIEN
			};
			if (this.chktaikham.Checked)
			{
				kcbDonthuoc.NgayTaikham = new DateTime?(this.dtpNgaytaikham.Value);
			}
			else
			{
				kcbDonthuoc.NgayTaikham = null;
			}
			kcbDonthuoc.NgayKedon = this.dtpCreatedDate.Value;
			kcbDonthuoc.MaDoituongKcb = "DV";
			kcbDonthuoc.TenDonthuoc = "Đơn thuốc tại quầy";
			kcbDonthuoc.IdPhongkham = new short?(-1);
			kcbDonthuoc.IdGiuongNoitru = new short?(-1);
			kcbDonthuoc.IdKhoadieutri = new int?((int)globalVariables.idKhoatheoMay);
			kcbDonthuoc.TrangthaiThanhtoan = 0;
			kcbDonthuoc.IdBacsiChidinh = new short?(Utility.Int16Dbnull(this.txtBacsi.MyID, -1));
			kcbDonthuoc.TrangThai = 0;
			kcbDonthuoc.NguoiTao = globalVariables.UserName;
			kcbDonthuoc.NgayTao = globalVariables.SysDate;
			kcbDonthuoc.IdDonthuocthaythe = new long?(-1L);
			kcbDonthuoc.IdKham = new long?((long)this.id_kham);
			kcbDonthuoc.NgayTao = globalVariables.SysDate;
			kcbDonthuoc.NguoiTao = globalVariables.UserName;
			kcbDonthuoc.Noitru = new byte?(this.Noi_tru);
			kcbDonthuoc.TaiKham = this.txtdoanbenh.Text;
			kcbDonthuoc.LoidanBacsi = this.txtdando.Text;
			kcbDonthuoc.KieuDonthuoc = new byte?(2);
			kcbDonthuoc.KieuThuocvattu = this.KIEU_THUOC_VT;
			if (this.m_enAct == action.Update)
			{
				kcbDonthuoc.IdDonthuoc = (long)Utility.Int32Dbnull(this.txtPres_ID.Text, -1);
			}
			if (this.m_enAct == action.Update)
			{
				kcbDonthuoc.NguoiSua = globalVariables.UserName;
				kcbDonthuoc.NgaySua = new DateTime?(globalVariables.SysDate);
			}
			return kcbDonthuoc;
		}

		// Token: 0x06001D4B RID: 7499 RVA: 0x00392924 File Offset: 0x00390B24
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

		// Token: 0x06001D4C RID: 7500 RVA: 0x00392EE0 File Offset: 0x003910E0
		private void deletefromDatatable(List<int> lstIdChitietDonthuoc)
		{
			Func<DataRow, bool> func = null;
			try
			{
				if (func == null)
				{
					func = ((DataRow q) => lstIdChitietDonthuoc.Contains(Utility.Int32Dbnull(q[KcbDonthuocChitiet.Columns.IdChitietdonthuoc])));
				}
				DataRow[] array = this.m_dtDonthuocChitiet.Select("1=1").AsEnumerable<DataRow>().Where(func).ToArray<DataRow>();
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

		// Token: 0x06001D4D RID: 7501 RVA: 0x00393004 File Offset: 0x00391204
		private void deletefromDatatable(List<int> lstDeleteId, int lastdetailid, int soluong)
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

		// Token: 0x06001D4E RID: 7502 RVA: 0x00393178 File Offset: 0x00391378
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

		// Token: 0x06001D4F RID: 7503 RVA: 0x003935EC File Offset: 0x003917EC
		private void frm_KE_DONTHUOC_BN_NEW_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (!this.isSaved)
			{
				List<KcbDonthuocChitiet> changedData = this.GetChangedData();
				if (changedData != null && changedData.Count > 0 && Utility.AcceptQuestion("Bạn đã thay đổi đơn thuốc nhưng chưa lưu lại. Bạn Có muốn lưu đơn thuốc trước khi thoát hay không? Nhấn Yes để lưu đơn thuốc. Nhấn No để không lưu đơn thuốc", "Cảnh báo", true))
				{
					this.cmdSavePres_Click(this.cmdSavePres, new EventArgs());
				}
			}
		}

		// Token: 0x06001D50 RID: 7504 RVA: 0x00393648 File Offset: 0x00391848
		private void frm_KE_DONTHUOC_BN_NEW_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.Control && e.KeyCode == Keys.F11)
			{
				Utility.ShowMsg(base.ActiveControl.Name);
			}
			else if (e.KeyCode == Keys.F4 || (e.Control && e.KeyCode == Keys.P))
			{
				this.cmdPrintPres.PerformClick();
			}
			else if (e.KeyCode == Keys.S && e.Control)
			{
				this.cmdSavePres.PerformClick();
			}
			else if (e.KeyCode == Keys.F3)
			{
				this.txtdrug.Focus();
				this.txtdrug.SelectAll();
			}
			else if (e.KeyCode == Keys.Return)
			{
				if (this.uiTabPage1.ActiveControl != null && this.uiTabPage1.ActiveControl.Name == this.txtdrug.Name)
				{
					if (globalVariables.gv_intChophepChinhgiathuocKhiKedon == 0)
					{
						this.txtSoluong.Focus();
						this.txtSoluong.SelectAll();
					}
					else
					{
						this.txtPrice.Focus();
						this.txtPrice.SelectAll();
					}
				}
				else if (this.uiTabPage1.ActiveControl != null && this.uiTabPage1.ActiveControl.Name == this.txtSoluong.Name)
				{
					if (!this._Found)
					{
						if (Utility.DecimaltoDbnull(this.txtSoluong.Text, 0) > 0m)
						{
							if (PropertyLib._QuaythuocProperties.BoquaChidanthem)
							{
								this.cmdAddDetail_Click(this.cmdAddDetail, new EventArgs());
							}
							else
							{
								this.txtChiDanThem.Focus();
								this.txtChiDanThem.SelectAll();
							}
						}
						else
						{
							this.txtSoluong.Focus();
							this.txtSoluong.SelectAll();
						}
					}
					else
					{
						this.cmdAddDetail_Click(this.cmdAddDetail, new EventArgs());
					}
				}
				else
				{
					SendKeys.Send("{TAB}");
				}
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

		// Token: 0x06001D51 RID: 7505 RVA: 0x00393905 File Offset: 0x00391B05
		private void LoadDanhSachBenhNhan()
		{
			this.dtBenhnhan = SPs.KcbKedonLayDanhSachBenhNhan().GetDataSet().Tables[0];
			this.txtTEN_BN.Init(this.dtBenhnhan);
		}

		// Token: 0x06001D52 RID: 7506 RVA: 0x00393938 File Offset: 0x00391B38
		private void SinhMaLanKham()
		{
			if (this.m_enAct == action.Insert)
			{
				this.txtMaBN.Text = "Tự sinh";
			}
			this.txtMaLankham.Text = THU_VIEN_CHUNG.KCB_SINH_MALANKHAM(0);
			this.m_strMaluotkham = this.txtMaLankham.Text;
		}

		// Token: 0x06001D53 RID: 7507 RVA: 0x0039398C File Offset: 0x00391B8C
		private void frm_KE_DONTHUOC_BN_NEW_Load(object sender, EventArgs e)
		{
			try
			{
				this.txtMaBN.Text = "-1";
				this.SinhMaLanKham();
				this.cboPatientSex.SelectedIndex = 0;
				this.AutoloadSaveAndPrintConfig();
				this.BindDoctorAssignInfo();
				this.GetStockRelatedToDoctor();
				this.txtNgheNghiep.Init();
				this.txtdando.Init();
				this.txtdoanbenh.Init();
				this.txtChanDoan.Init();
				this.txtCachDung.Init();
				this.txtChiDanThem.Init();
				this.AddAutoCompleteDiaChi();
				this.LoadLaserPrinters();
				this.dtpBOD.CustomFormat = (PropertyLib._KCBProperties.Nhapngaythangnamsinh ? "dd/MM/yyyy" : "yyyy");
				this.txtTuoi.Enabled = (this.dtpBOD.CustomFormat == "yyyy");
				this.lblLoaituoi.Visible = (this.dtpBOD.CustomFormat != "yyyy");
				this.dtpBOD_TextChanged(this.dtpBOD, e);
				this.GetData();
				this.GetDataPresDetail();
				this._mDtqheCamchidinhChungphieu = new Select().From(QheCamchidinhChungphieu.Schema).Where(QheCamchidinhChungphieu.Columns.Loai).IsEqualTo(1).ExecuteDataSet().Tables[0];
				bool flag = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KEDONTHUOC_SUDUNGLUOI", "0", true), 0) == 1;
				if (!flag)
				{
					flag = PropertyLib._AppProperties.GridView;
				}
				this.txtdrug.GridView = flag;
				this.isLoaded = true;
				this.AllowTextChanged = true;
				this.blnHasLoaded = true;
				if (this.m_enAct == action.Insert)
				{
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
						Utility.ShowMsg(string.Format("Bệnh nhân {0} thuộc đối tượng {1} chưa Có kho thuốc để kê đơn", this.txtTEN_BN.Text.Trim(), this.txtObjectName.Text.Trim()));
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
						GroupPrefix = "Loại thuốc: "
					};
					this.grdPresDetail.RootTable.Groups.Add(group);
				}
				if (this.m_enAct == action.Update)
				{
					this.cboStock.Enabled = false;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
			finally
			{
				this.txtTEN_BN.Focus();
			}
		}

		// Token: 0x06001D54 RID: 7508 RVA: 0x00393D88 File Offset: 0x00391F88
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
					long num = Utility.Int64Dbnull(dataRow[KcbDonthuocChitiet.Columns.IdThuockho], -1);
					decimal num2 = CommonLoadDuoc.SoLuongTonTrongKho(-1L, Utility.Int32Dbnull(dataRow[KcbDonthuocChitiet.Columns.IdKho], -1), (int)Utility.Int16Dbnull(dataRow[KcbDonthuocChitiet.Columns.IdThuoc], -1), num, new int?(Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KIEMTRATHUOC_CHOXACNHAN", "1", false), 1)), 0);
					if (this.m_enAct == action.Update)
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
						num2 += d;
					}
					if (Utility.Int32Dbnull(dataRow[KcbDonthuocChitiet.Columns.SoLuong], 0) > num2)
					{
						Utility.ShowMsg(string.Format("Số lượng thuốc {0}({1}) vượt quá số lượng tồn trong kho{2}({3}) \nBạn cần chỉnh lại số lượng thuốc!", new object[]
						{
							Utility.sDbnull(dataRow[DmucThuoc.Columns.TenThuoc], ""),
							Utility.Int32Dbnull(dataRow[KcbDonthuocChitiet.Columns.SoLuong], 0).ToString(),
							Utility.sDbnull(dataRow[TDmucKho.Columns.TenKho], ""),
							num2.ToString()
						}));
						this._temp = ActionResult.NotEnoughDrugInStock;
						return null;
					}
					this.hasChanged = true;
					list.Add(this.GetNewItem(dataRow));
				}
				result = list;
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi lấy dữ liệu cập nhật đơn thuốc:\n" + ex.Message);
				result = null;
			}
			return result;
		}

		// Token: 0x06001D55 RID: 7509 RVA: 0x00394034 File Offset: 0x00392234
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

		// Token: 0x06001D56 RID: 7510 RVA: 0x00394150 File Offset: 0x00392350
		private void GetData()
		{
			if (this.objBenhnhan != null)
			{
				this.txtMaBN.Text = Utility.sDbnull(this.objBenhnhan.IdBenhnhan, -1);
				this.txtMaLankham.Text = Utility.sDbnull(this._objLuotkham.MaLuotkham, -1);
				this.txtDiachi._Text = Utility.sDbnull(this.objBenhnhan.DiaChi, "");
				this.txtObjectName.Text = "Khách hàng mua lẻ";
				this.txtPhone.Text = Utility.sDbnull(this.objBenhnhan.DienThoai, "");
				this.txtTEN_BN.Text = Utility.sDbnull(this.objBenhnhan.TenBenhnhan);
				this.txtYearBirth.Text = Utility.sDbnull(this.objBenhnhan.NamSinh);
				this.txtNgheNghiep._Text = Utility.sDbnull(this.objBenhnhan.NgheNghiep, "");
				this.txtTuoi.Text = Utility.sDbnull(globalVariables.SysDate.Year - (int)Utility.Int16Dbnull(this.objBenhnhan.NamSinh));
			}
			else
			{
				this.txtMaBN.Text = "-1";
			}
		}

		// Token: 0x06001D57 RID: 7511 RVA: 0x003942B8 File Offset: 0x003924B8
		private void GetDataPresDetail()
		{
			KcbDonthuoc kcbDonthuoc = ReadOnlyRecord<KcbDonthuoc>.FetchByID(Utility.Int32Dbnull(this.txtPres_ID.Text));
			if (kcbDonthuoc != null)
			{
				this.IdDonthuoc = (long)Utility.Int32Dbnull(kcbDonthuoc.IdDonthuoc);
				this.txtBacsi.SetId(Utility.Int16Dbnull(kcbDonthuoc.IdBacsiChidinh));
				this.dtpCreatedDate.Value = Convert.ToDateTime(kcbDonthuoc.NgayKedon);
				this.txtLoiDanBS.Text = Utility.sDbnull(kcbDonthuoc.LoidanBacsi);
				this.txtKhamLai.Text = Utility.sDbnull(kcbDonthuoc.TaiKham);
				if (!string.IsNullOrEmpty(Utility.sDbnull(kcbDonthuoc.NgayTaikham)))
				{
					this.chkNgayTaiKham.Checked = true;
					this.dtNgayKhamLai.Value = Convert.ToDateTime(kcbDonthuoc.NgayTaikham);
				}
			}
			this.m_dtDonthuocChitiet = this._KEDONTHUOC.Laythongtinchitietdonthuoc(this.IdDonthuoc);
			this.CreateViewTable();
			if (!this.m_dtDonthuocChitiet.Columns.Contains("CHON"))
			{
				this.m_dtDonthuocChitiet.Columns.Add("CHON", typeof(int));
			}
			this.UpdateDataWhenChanged();
		}

		// Token: 0x06001D58 RID: 7512 RVA: 0x00394454 File Offset: 0x00392654
		private List<int> GetIdChitiet(int id_thuoc, decimal don_gia, ref string s)
		{
			DataRow[] array = this.m_dtDonthuocChitiet.Select(string.Concat(new object[]
			{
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
				result = (from q in array.AsEnumerable<DataRow>()
				select Utility.Int32Dbnull(q[KcbDonthuocChitiet.Columns.IdChitietdonthuoc])).Distinct<int>().ToList<int>();
			}
			else
			{
				result = new List<int>();
			}
			return result;
		}

		// Token: 0x06001D59 RID: 7513 RVA: 0x00394548 File Offset: 0x00392748
		private void GetInfor(int idThuoc, ref string tenthuoc, ref string tenDonvitinh, ref string hoatchat, ref string donviTinh, ref string chidanThem, ref string motaThem, ref string cachDung, ref string soluongDung, ref string solanDung)
		{
			try
			{
				DataRow[] array = this.m_dtDonthuocChitiet.Select("id_thuoc=" + idThuoc);
				if (array.Length > 0)
				{
					tenthuoc = Utility.sDbnull(array[0][DmucThuoc.Columns.TenThuoc], "");
					tenDonvitinh = Utility.sDbnull(array[0]["ten_donvitinh"], "");
					donviTinh = Utility.sDbnull(array[0][KcbDonthuocChitiet.Columns.DonviTinh], "");
					chidanThem = Utility.sDbnull(array[0][KcbDonthuocChitiet.Columns.ChidanThem], "");
					motaThem = Utility.sDbnull(array[0]["mota_them_chitiet"], "");
					hoatchat = Utility.sDbnull(array[0][DmucThuoc.Columns.HoatChat], "");
					cachDung = Utility.sDbnull(array[0][KcbDonthuocChitiet.Columns.CachDung], "");
					soluongDung = Utility.sDbnull(array[0][KcbDonthuocChitiet.Columns.SoluongDung], "");
					solanDung = Utility.sDbnull(array[0][KcbDonthuocChitiet.Columns.SolanDung], "");
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06001D5A RID: 7514 RVA: 0x003946C4 File Offset: 0x003928C4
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

		// Token: 0x06001D5B RID: 7515 RVA: 0x0039472C File Offset: 0x0039292C
		private KcbDonthuocChitiet GetNewItem(DataRow drv)
		{
			return new KcbDonthuocChitiet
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
				MaNhacungcap = Utility.sDbnull(drv[KcbDonthuocChitiet.Columns.MaNhacungcap], -1),
				NgayHethan = Utility.ConvertDate(drv["sngay_hethan"].ToString()).Date,
				SoluongHuy = new int?(0),
				SluongLinh = new decimal?(0m),
				SluongMua = new decimal?(Utility.DecimaltoDbnull(drv[KcbDonthuocChitiet.Columns.SluongMua], 0)),
				IdThanhtoan = new int?(-1),
				TuTuc = new byte?(Utility.ByteDbnull(drv[KcbDonthuocChitiet.Columns.TuTuc], 0)),
				SoLuong = Utility.Int32Dbnull(drv[KcbDonthuocChitiet.Columns.SoLuong], 0),
				DonGia = Utility.DecimaltoDbnull(drv[KcbDonthuocChitiet.Columns.DonGia], 0),
				PhuThu = new decimal?(Utility.Int16Dbnull(drv[KcbDonthuocChitiet.Columns.PhuThu], 0)),
				MotaThem = Utility.sDbnull(drv[KcbDonthuocChitiet.Columns.MotaThem], ""),
				TrangthaiBhyt = new byte?(Utility.ByteDbnull(drv[KcbDonthuocChitiet.Columns.TuTuc], 0)),
				TrangThai = new byte?(0),
				DaDung = new byte?(0),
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
				MaDoituongKcb = Utility.sDbnull(drv[KcbDonthuocChitiet.Columns.MaDoituongKcb], "DV"),
				KieuBiendong = Utility.sDbnull(drv[KcbDonthuocChitiet.Columns.KieuBiendong], "EXP")
			};
		}

		// Token: 0x06001D5C RID: 7516 RVA: 0x00394B8C File Offset: 0x00392D8C
		private void GetStockRelatedToDoctor()
		{
			try
			{
				this.dtStockList = new DataTable();
				this.dtStockList = CommonLoadDuoc.LAYTHONGTIN_QUAYTHUOC();
				DataBinding.BindDataCombobox(this.cboStock, this.dtStockList, TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho);
				this.cboStock.SelectedIndex = Utility.GetSelectedIndex(this.cboStock, PropertyLib._ThamKhamProperties.IDKho.ToString());
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình lấy thông tin combobox");
			}
		}

		// Token: 0x06001D5D RID: 7517 RVA: 0x00394C1C File Offset: 0x00392E1C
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

		// Token: 0x06001D5E RID: 7518 RVA: 0x00394C80 File Offset: 0x00392E80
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

		// Token: 0x06001D5F RID: 7519 RVA: 0x00394CD4 File Offset: 0x00392ED4
		private void grdPresDetail_CellEdited(object sender, ColumnActionEventArgs e)
		{
		}

		// Token: 0x06001D60 RID: 7520 RVA: 0x00394CD7 File Offset: 0x00392ED7
		private void grdPresDetail_CellUpdated(object sender, ColumnActionEventArgs e)
		{
		}

		// Token: 0x06001D61 RID: 7521 RVA: 0x00394CDC File Offset: 0x00392EDC
		private void grdPresDetail_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Delete)
			{
				this.mnuDelele_Click(this.mnuDelele, new EventArgs());
			}
		}

		// Token: 0x06001D62 RID: 7522 RVA: 0x00394D0F File Offset: 0x00392F0F
		private void grdPresDetail_SelectionChanged(object sender, EventArgs e)
		{
			this.ModifyButton();
		}

		// Token: 0x06001D63 RID: 7523 RVA: 0x00394D9C File Offset: 0x00392F9C
		private void grdPresDetail_UpdatingCell(object sender, UpdatingCellEventArgs e)
		{
			try
			{
				if (e.Column.Key != KcbDonthuocChitiet.Columns.TuTuc && e.Column.Key == KcbDonthuocChitiet.Columns.SoLuong)
				{
					Func<DataRow, bool> func = null;
					GridEXRow currentRow = this.grdPresDetail.CurrentRow;
					int id_thuoc = Utility.Int32Dbnull(currentRow.Cells[KcbDonthuocChitiet.Columns.IdThuoc].Value, 0);
					int num = Utility.Int32Dbnull(currentRow.Cells[KcbDonthuocChitiet.Columns.IdThuockho].Value, 0);
					decimal don_gia = Utility.DecimaltoDbnull(currentRow.Cells[KcbDonthuocChitiet.Columns.DonGia].Value, 0m);
					this.hasChanged = true;
					int num2 = Utility.Int32Dbnull(e.InitialValue, 0);
					int num3 = Utility.Int32Dbnull(e.Value, 0);
					int num4 = num3 - num2;
					if (num3 != num2)
					{
						if (num3 > num2)
						{
							this.AddQuantity(id_thuoc, num, num3 - num2);
						}
						else
						{
							if (func == null)
							{
								func = ((DataRow q) => Utility.Int32Dbnull(q[KcbDonthuocChitiet.Columns.IdThuoc], 0) == id_thuoc && Utility.Int32Dbnull(q[KcbDonthuocChitiet.Columns.DonGia], 0) == don_gia);
							}
							DataRow[] array = (from q in this.m_dtDonthuocChitiet.Select("1=1").AsEnumerable<DataRow>().Where(func)
							orderby q[KcbDonthuocChitiet.Columns.SttIn] descending
							select q).ToArray<DataRow>();
							int num5 = num2 - num3;
							Dictionary<int, int> dictionary = new Dictionary<int, int>();
							List<int> list = new List<int>();
							int num6 = -1;
							string text = "";
							for (int i = 0; i <= array.Length - 1; i++)
							{
								if (num5 > 0)
								{
									int num7 = Utility.Int32Dbnull(array[i][KcbDonthuocChitiet.Columns.SoLuong], 0);
									if (num7 >= num5)
									{
										array[i][KcbDonthuocChitiet.Columns.SoLuong] = num7 - num5;
										num5 = num7 - num5;
										dictionary.Add(Utility.Int32Dbnull(array[i][KcbDonthuocChitiet.Columns.IdChitietdonthuoc]), num5);
										num6 = Utility.Int32Dbnull(array[i][KcbDonthuocChitiet.Columns.IdChitietdonthuoc]);
										if (num5 <= 0)
										{
											text = text + Utility.sDbnull(array[i][KcbDonthuocChitiet.Columns.IdChitietdonthuoc], "-1") + ",";
										}
										break;
									}
									array[i][KcbDonthuocChitiet.Columns.SoLuong] = 0;
									text = text + Utility.sDbnull(array[i][KcbDonthuocChitiet.Columns.IdChitietdonthuoc], "-1") + ",";
									list.Add(Utility.Int32Dbnull(array[i][KcbDonthuocChitiet.Columns.IdChitietdonthuoc]));
									num5 -= num7;
								}
							}
							this._KEDONTHUOC.XoaChitietDonthuoc(text, num6, num5);
							this.grdPresDetail.UpdateData();
							this.deletefromDatatable(list, num6, num5);
						}
						int num8 = Utility.Int32Dbnull(this.m_dtDonthuocChitiet_View.Select(string.Concat(new object[]
						{
							KcbDonthuocChitiet.Columns.IdThuoc,
							"=",
							id_thuoc,
							" AND ",
							KcbDonthuocChitiet.Columns.DonGia,
							"=",
							don_gia
						}))[0][KcbDonthuocChitiet.Columns.SoLuong], 0);
						if (num4 > 0)
						{
							e.Value = num8;
						}
						else
						{
							num8 = Utility.Int32Dbnull(e.Value, 0);
							e.Value = e.Value;
						}
						DataRow[] array2 = this.m_dtDonthuocChitiet_View.Select(KcbDonthuocChitiet.Columns.IdThuoc + "=" + id_thuoc);
						foreach (DataRow dataRow in array2)
						{
							if (dataRow[KcbDonthuocChitiet.Columns.IdThuoc].ToString() == id_thuoc.ToString() && Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.DonGia], 0m) == don_gia)
							{
								dataRow[KcbDonthuocChitiet.Columns.SoLuong] = num8;
							}
							int num9 = Utility.Int32Dbnull(dataRow[KcbDonthuocChitiet.Columns.SoLuong], 0);
							if (num9 > 0)
							{
								dataRow["TT_KHONG_PHUTHU"] = num9 * Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.DonGia]);
								dataRow["TT"] = num9 * (Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.DonGia]) + Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.PhuThu]));
								dataRow["TT_BHYT"] = num9 * Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.BhytChitra]);
								dataRow["TT_BN"] = num9 * (Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.BnhanChitra], 0) + Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.PhuThu], 0));
								dataRow["TT_PHUTHU"] = num9 * Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.PhuThu], 0);
								dataRow["TT_BN_KHONG_PHUTHU"] = num9 * Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.BnhanChitra], 0);
							}
							else
							{
								this.m_dtDonthuocChitiet_View.Rows.Remove(dataRow);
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

		// Token: 0x06001D64 RID: 7524 RVA: 0x00395444 File Offset: 0x00393644
		private void grdPresDetail_UpdatingCell_old(object sender, UpdatingCellEventArgs e)
		{
			try
			{
				if (e.Column.Key == KcbDonthuocChitiet.Columns.SoLuong)
				{
					this.hasChanged = true;
					long num = Utility.Int64Dbnull(this.grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.IdThuockho].Value, -1);
					if (this.lstChangeData.ContainsKey(num))
					{
						string text = this.lstChangeData[num];
						text = text.Split(new char[]
						{
							'-'
						})[0] + "-" + e.Value;
						this.lstChangeData[num] = text;
					}
					else
					{
						string text = e.InitialValue + "-" + e.Value;
						this.lstChangeData.Add(num, text);
					}
					DataRow[] array = this.m_dtDonthuocChitiet.Select(KcbDonthuocChitiet.Columns.IdThuockho + "=" + num);
					int num2 = Utility.Int32Dbnull(e.Value, Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]));
					if (array.Length > 0)
					{
						array[0][KcbDonthuocChitiet.Columns.BhytChitra] = num2 * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BhytChitra]);
						array[0][KcbDonthuocChitiet.Columns.BnhanChitra] = num2 * (Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BnhanChitra], 0) + Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu], 0));
						array[0]["TT_KHONG_PHUTHU"] = Utility.Int32Dbnull(num2) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.DonGia]);
						array[0]["TT"] = Utility.Int32Dbnull(num2) * (Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.DonGia]) + Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu]));
						array[0]["TT_BHYT"] = Utility.Int32Dbnull(num2) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BhytChitra]);
						array[0]["TT_BN"] = Utility.Int32Dbnull(num2) * (Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BnhanChitra], 0) + Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu], 0));
						array[0]["TT_PHUTHU"] = Utility.Int32Dbnull(num2) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu], 0);
						array[0]["TT_BN_KHONG_PHUTHU"] = Utility.Int32Dbnull(num2) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BnhanChitra], 0);
					}
					this.m_dtDonthuocChitiet.AcceptChanges();
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001D65 RID: 7525 RVA: 0x003957E0 File Offset: 0x003939E0
		private void InitEvents()
		{
			base.Load += this.frm_KE_DONTHUOC_BN_NEW_Load;
			base.KeyDown += this.frm_KE_DONTHUOC_BN_NEW_KeyDown;
			base.FormClosing += this.frm_KE_DONTHUOC_BN_NEW_FormClosing;
			this.grdPresDetail.KeyDown += this.grdPresDetail_KeyDown;
			this.grdPresDetail.UpdatingCell += this.grdPresDetail_UpdatingCell;
			this.grdPresDetail.CellEdited += this.grdPresDetail_CellEdited;
			this.grdPresDetail.CellUpdated += this.grdPresDetail_CellUpdated;
			this.grdPresDetail.SelectionChanged += this.grdPresDetail_SelectionChanged;
			this.txtSoluong.TextChanged += this.txtSoluong_TextChanged;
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
			this.cmdUpdaeChiDan.Click += this.cmdUpdateChiDan_Click;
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
			this.txtCachDung._OnShowData += this.txtCachDung__OnShowData;
			this.txtCachDung._OnSaveAs += this.txtCachDung__OnSaveAs;
			this.txtdando._OnShowData += this.txtdando__OnShowData;
			this.txtdando._OnSaveAs += this.txtdando__OnSaveAs;
			this.txtdoanbenh._OnShowData += this.txtdoanbenh__OnShowData;
			this.txtdoanbenh._OnSaveAs += this.txtdoanbenh__OnSaveAs;
			this.txtdrug._OnChangedView += this.txtdrug__OnChangedView;
			this.txtdrug._OnEnterMe += this.txtdrug__OnEnterMe;
			this.grd_ICD.ColumnButtonClick += this.grd_ICD_ColumnButtonClick;
			this.cmdSearchBenhChinh.Click += this.cmdSearchBenhChinh_Click;
			this.cmdSearchBenhPhu.Click += this.cmdSearchBenhPhu_Click;
			this.chkAutoPaymentAfterSave.CheckedChanged += this.chkAutoPaymentAfterSave_CheckedChanged;
			this.chkBoquachidanthem.CheckedChanged += this.chkBoquachidanthem_CheckedChanged;
		}

		// Token: 0x06001D66 RID: 7526 RVA: 0x00395C77 File Offset: 0x00393E77
		private void txtCachDung__OnSaveAs()
		{
			this.txtCachDung.Init();
		}

		// Token: 0x06001D67 RID: 7527 RVA: 0x00395C86 File Offset: 0x00393E86
		private void txtdoanbenh__OnSaveAs()
		{
			this.txtdoanbenh.Init();
		}

		// Token: 0x06001D68 RID: 7528 RVA: 0x00395C95 File Offset: 0x00393E95
		private void txtdando__OnSaveAs()
		{
			this.txtdando.Init();
		}

		// Token: 0x06001D69 RID: 7529 RVA: 0x00395CA4 File Offset: 0x00393EA4
		private void chkBoquachidanthem_CheckedChanged(object sender, EventArgs e)
		{
			PropertyLib._QuaythuocProperties.BoquaChidanthem = this.chkBoquachidanthem.Checked;
			PropertyLib.SaveProperty(PropertyLib._QuaythuocProperties);
			this.txtChiDanThem.TabStop = !PropertyLib._QuaythuocProperties.BoquaChidanthem;
		}

		// Token: 0x06001D6A RID: 7530 RVA: 0x00395CE1 File Offset: 0x00393EE1
		private void chkAutoPaymentAfterSave_CheckedChanged(object sender, EventArgs e)
		{
			PropertyLib._QuaythuocProperties.Tudongthanhtoan = this.chkAutoPaymentAfterSave.Checked;
			PropertyLib.SaveProperty(PropertyLib._QuaythuocProperties);
		}

		// Token: 0x06001D6B RID: 7531 RVA: 0x00395D05 File Offset: 0x00393F05
		private void cmdSearchBenhChinh_Click(object sender, EventArgs e)
		{
			this.ShowDiseaseList(this.txtMaBenhphu);
		}

		// Token: 0x06001D6C RID: 7532 RVA: 0x00395D15 File Offset: 0x00393F15
		private void cmdSearchBenhPhu_Click(object sender, EventArgs e)
		{
			this.ShowDiseaseList(this.txtMaBenhphu);
		}

		// Token: 0x06001D6D RID: 7533 RVA: 0x00395D28 File Offset: 0x00393F28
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

		// Token: 0x06001D6E RID: 7534 RVA: 0x00395DA8 File Offset: 0x00393FA8
		private void AutoFill_Chidandungthuoc()
		{
			try
			{
				this._Found = false;
				DmucChidanKedonthuoc dmucChidanKedonthuoc = new Select().From(DmucChidanKedonthuoc.Schema).Where(DmucChidanKedonthuoc.Columns.IdThuoc).IsEqualTo(this.txtDrugID.Text).And(DmucChidanKedonthuoc.Columns.IdBacsi).IsEqualTo(globalVariables.gv_intIDNhanvien).ExecuteSingle<DmucChidanKedonthuoc>();
				if (dmucChidanKedonthuoc != null)
				{
					this._Found = true;
					this.txtSoluong.Text = dmucChidanKedonthuoc.SoLuong.ToString();
					this.txtSoLuongDung.Text = dmucChidanKedonthuoc.SoluongDung;
					this.txtSolan.Text = dmucChidanKedonthuoc.SolanDung;
					this.txtCachDung._Text = dmucChidanKedonthuoc.CachDung;
					this.txtChiDanThem.Text = dmucChidanKedonthuoc.ChidanThem;
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06001D6F RID: 7535 RVA: 0x00395E9C File Offset: 0x0039409C
		private void txtdrug__OnEnterMe()
		{
			if (Utility.Int32Dbnull(this.txtdrug.MyID, -1) > 0)
			{
				this.AllowDrugChanged = true;
				this.txtDrugID_TextChanged(this.txtDrugID, new EventArgs());
				this.AutoFill_Chidandungthuoc();
				this.txtSoluong.Focus();
				this.txtSoluong.SelectAll();
			}
		}

		// Token: 0x06001D70 RID: 7536 RVA: 0x00395F04 File Offset: 0x00394104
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

		// Token: 0x06001D71 RID: 7537 RVA: 0x00395F9C File Offset: 0x0039419C
		private void AddAutoCompleteDiaChi()
		{
			this.txtDiachi.dtData = globalVariables.dtAutocompleteAddress.Copy();
			this.txtDiachi.AutoCompleteList = globalVariables.LstAutocompleteAddressSource;
			this.txtDiachi.CaseSensitive = false;
			this.txtDiachi.MinTypedCharacters = 1;
		}

		// Token: 0x06001D72 RID: 7538 RVA: 0x00395FEC File Offset: 0x003941EC
		private void txtNgheNghiep__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtNgheNghiep.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtNgheNghiep.myCode;
				this.txtNgheNghiep.Init();
				this.txtNgheNghiep.SetCode(myCode);
				this.txtNgheNghiep.Focus();
			}
		}

		// Token: 0x06001D73 RID: 7539 RVA: 0x00396050 File Offset: 0x00394250
		private void txtChiDanThem__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtChiDanThem.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtChiDanThem.myCode;
				this.txtChiDanThem.Init();
				this.txtChiDanThem.SetCode(myCode);
				this.txtChiDanThem.Focus();
			}
		}

		// Token: 0x06001D74 RID: 7540 RVA: 0x003960B4 File Offset: 0x003942B4
		private void txtdando__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtdando.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtdando.myCode;
				this.txtdando.Init();
				this.txtdando.SetCode(myCode);
				this.txtdando.Focus();
			}
		}

		// Token: 0x06001D75 RID: 7541 RVA: 0x00396118 File Offset: 0x00394318
		private void txtdoanbenh__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtdoanbenh.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtdoanbenh.myCode;
				this.txtdoanbenh.Init();
				this.txtdoanbenh.SetCode(myCode);
				this.txtdoanbenh.Focus();
			}
		}

		// Token: 0x06001D76 RID: 7542 RVA: 0x0039617C File Offset: 0x0039437C
		private KcbDanhsachBenhnhan CreatePatientInfo()
		{
			if (this.txtMaBN.Text == "-1")
			{
				this.objBenhnhan = new KcbDanhsachBenhnhan();
				this.objBenhnhan.IdBenhnhan = Utility.Int64Dbnull(this.txtMaBN.Text, -1);
			}
			else
			{
				this.objBenhnhan.IdBenhnhan = Utility.Int64Dbnull(this.txtMaBN.Text, -1);
			}
			this.objBenhnhan.TenBenhnhan = this.txtTEN_BN.Text;
			this.objBenhnhan.KieuBenhnhan = new byte?(1);
			this.objBenhnhan.DiaChi = this.txtDiachi.Text;
			this.objBenhnhan.DiachiBhyt = this.objBenhnhan.DiaChi;
			this.objBenhnhan.DienThoai = this.txtPhone.Text;
			this.objBenhnhan.NgayTao = new DateTime?(globalVariables.SysDate);
			this.objBenhnhan.NguoiTao = globalVariables.UserName;
			this.objBenhnhan.NguonGoc = "QUAYTHUOC";
			this.objBenhnhan.NguoiLienhe = this.txtnguoilienhe.Text.Trim();
			this.objBenhnhan.CoQuan = string.Empty;
			this.objBenhnhan.NgheNghiep = this.txtNgheNghiep.Text;
			this.objBenhnhan.GioiTinh = this.cboPatientSex.Text;
			this.objBenhnhan.IdGioitinh = new byte?(Utility.ByteDbnull(this.cboPatientSex.SelectedValue, 0));
			this.objBenhnhan.NamSinh = new short?(Utility.Int16Dbnull(this.dtpBOD.Value.Year, null));
			this.objBenhnhan.NgaySinh = new DateTime?(this.dtpBOD.Value.Date);
			this.objBenhnhan.NgheNghiep = Utility.sDbnull(this.txtNgheNghiep.myCode, "");
			if (this.txtMaBN.Text == "-1")
			{
				this.objBenhnhan.IsNew = true;
				this.objBenhnhan.NgayTiepdon = this.dtpCreatedDate.Value;
				this.objBenhnhan.NguoiTao = globalVariables.UserName;
			}
			else
			{
				this.objBenhnhan.IsNew = false;
				this.objBenhnhan.MarkOld();
				this.objBenhnhan.NgaySua = new DateTime?(globalVariables.SysDate);
				this.objBenhnhan.NguoiSua = globalVariables.UserName;
				this.objBenhnhan.NgayTiepdon = this.dtpCreatedDate.Value;
			}
			return this.objBenhnhan;
		}

		// Token: 0x06001D77 RID: 7543 RVA: 0x00396450 File Offset: 0x00394650
		private bool Invalidata()
		{
			bool result;
			if (string.IsNullOrEmpty(this.txtTEN_BN.Text))
			{
				Utility.ShowMsg("Tên khách hàng không được bỏ trống");
				this.txtTEN_BN.Focus();
				this.txtTEN_BN.SelectAll();
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06001D78 RID: 7544 RVA: 0x003964A4 File Offset: 0x003946A4
		private void InsertPres(KcbDonthuocChitiet[] arrPresDetail)
		{
			try
			{
				Dictionary<long, long> lstPresDetail = new Dictionary<long, long>();
				if (arrPresDetail != null && arrPresDetail.Count<KcbDonthuocChitiet>() > 0)
				{
					if (this.Invalidata())
					{
						KcbDanhsachBenhnhan kcbDanhsachBenhnhan = this.CreatePatientInfo();
						this.TaoLuotkham();
						this._actionResult = this._KEDONTHUOC.ThemDonThuoc(kcbDanhsachBenhnhan, this._objLuotkham, this.CreateNewPres(), arrPresDetail, ref this.IdDonthuoc, ref lstPresDetail);
						ActionResult actionResult = this._actionResult;
						if (actionResult != ActionResult.Error)
						{
							if (actionResult == ActionResult.Success)
							{
								this.txtMaBN.Text = Utility.sDbnull(kcbDanhsachBenhnhan.IdBenhnhan);
								this.txtMaLankham.Text = Utility.sDbnull(this._objLuotkham.MaLuotkham);
								this.UpdateChiDanThem();
								DataRow dataRow = this.m_dtPatients.NewRow();
								KcbDanhsachBenhnhanCollection kcbDanhsachBenhnhanCollection = new KcbDanhsachBenhnhanCollection();
								kcbDanhsachBenhnhanCollection.Add(kcbDanhsachBenhnhan);
								DataTable dataTable = new DataTable();
								dataTable = kcbDanhsachBenhnhanCollection.ToDataTable();
								Utility.CopyData(dataTable.Rows[0], ref dataRow);
								dataRow[KcbDonthuoc.Columns.IdDonthuoc] = this.IdDonthuoc;
								dataRow[KcbDonthuoc.Columns.MaLuotkham] = this._objLuotkham.MaLuotkham;
								this.m_dtPatients.Rows.Add(dataRow);
								this.txtPres_ID.Text = this.IdDonthuoc.ToString();
								this.m_enAct = action.Update;
								this.setMsg(this.lblMsg, "Bạn thực hiện lưu đơn thuốc thành công", false);
								this.UpdateDetailID(lstPresDetail);
								this.m_blnCancel = false;
							}
						}
						else
						{
							this.setMsg(this.lblMsg, "Lỗi trong quá trình lưu đơn thuốc", true);
						}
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
					this.m_enAct = action.Update;
				}
			}
		}

		// Token: 0x06001D79 RID: 7545 RVA: 0x00396704 File Offset: 0x00394904
		private bool InValiMaBenh(string mabenh)
		{
			return (from benh in globalVariables.gv_dtDmucBenh.AsEnumerable()
			where Utility.sDbnull(benh[DmucBenh.Columns.MaBenh]) == Utility.sDbnull(mabenh)
			select benh).Any<DataRow>();
		}

		// Token: 0x06001D7A RID: 7546 RVA: 0x00396744 File Offset: 0x00394944
		private bool isChanged(string value)
		{
			string[] array = value.Split(new char[]
			{
				'-'
			});
			return array.Length == 2 && Utility.Int32Dbnull(array[0], 0) != Utility.Int32Dbnull(array[1], 0);
		}

		// Token: 0x06001D7B RID: 7547 RVA: 0x0039679C File Offset: 0x0039499C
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

		// Token: 0x06001D7C RID: 7548 RVA: 0x003967D0 File Offset: 0x003949D0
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

		// Token: 0x06001D7D RID: 7549 RVA: 0x003968A0 File Offset: 0x00394AA0
		private void mnuDelele_Click(object sender, EventArgs e)
		{
			try
			{
				this.setMsg(this.lblMsg, "", false);
				if (this.grdPresDetail.RowCount <= 0 || this.grdPresDetail.CurrentRow.RowType != RowType.Record)
				{
					this.setMsg(this.lblMsg, "Bạn phải chọn thuốc để xóa", true);
					this.grdPresDetail.Focus();
				}
				else
				{
					int num = Utility.Int32Dbnull(this.grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.IdChitietdonthuoc].Value, -1);
					string lstIdChitietDonthuoc = "";
					List<int> idChitiet = this.GetIdChitiet(Utility.Int32Dbnull(this.grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.IdThuoc].Value, -1), Utility.DecimaltoDbnull(this.grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.DonGia].Value, -1), ref lstIdChitietDonthuoc);
					if (new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).In(idChitiet).And(KcbDonthuocChitiet.Columns.TrangthaiThanhtoan).IsEqualTo(1).GetRecordCount() > 0)
					{
						this.setMsg(this.lblMsg, "Bản ghi đã thanh toán, bạn không thể xóa", true);
						this.grdPresDetail.Focus();
					}
					else if (!PropertyLib._ThamKhamProperties.Hoitruockhixoathuoc || Utility.AcceptQuestion("Bạn Có muốn xóa các thuốc đang chọn hay không?", "thông báo xóa", true))
					{
						this._KEDONTHUOC.XoaChitietDonthuoc(lstIdChitietDonthuoc);
						this.grdPresDetail.CurrentRow.Delete();
						this.grdPresDetail.UpdateData();
						this.deletefromDatatable(idChitiet);
						this.m_blnCancel = true;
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
					this.m_enAct = action.Insert;
				}
			}
		}

		// Token: 0x06001D7E RID: 7550 RVA: 0x00396AF4 File Offset: 0x00394CF4
		private void ModifyButton()
		{
			try
			{
				this.cmdSavePres.Enabled = (this.grdPresDetail.RowCount > 0);
				this.cmdPrintPres.Enabled = (this.grdPresDetail.RowCount > 0);
				this.cmdDelete.Enabled = (this.grdPresDetail.RowCount > 0);
				this.cmdAddDetail.Enabled = (Utility.Int32Dbnull(this.txtDrugID.Text) > 0);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001D7F RID: 7551 RVA: 0x00396B8C File Offset: 0x00394D8C
		private KcbLuotkham TaoLuotkham()
		{
			KcbLuotkham result;
			try
			{
				if (this.m_enAct == action.Insert || this.m_enAct == action.Add)
				{
					this._objLuotkham = new KcbLuotkham();
					this._objLuotkham.IsNew = true;
				}
				else
				{
					if (this._objLuotkham == null)
					{
						this._objLuotkham = ReadOnlyRecord<KcbLuotkham>.FetchByID(this.m_strMaluotkham);
					}
					this._objLuotkham.MarkOld();
					this._objLuotkham.IsNew = false;
				}
				this._objLuotkham.KieuKham = "QT";
				this._objLuotkham.NhomBenhnhan = this._objLuotkham.KieuKham;
				this._objLuotkham.MaKhoaThuchien = globalVariables.MA_KHOA_THIEN;
				this._objLuotkham.Noitru = new byte?(0);
				DmucDoituongkcb dmucDoituongkcb = new Select().From(DmucDoituongkcb.Schema).Where(DmucDoituongkcb.Columns.MaDoituongKcb).IsEqualTo("DV").ExecuteSingle<DmucDoituongkcb>();
				this._objLuotkham.IdDoituongKcb = dmucDoituongkcb.IdDoituongKcb;
				this._objLuotkham.IdLoaidoituongKcb = new byte?(dmucDoituongkcb.IdLoaidoituongKcb);
				this._objLuotkham.MaDoituongKcb = dmucDoituongkcb.MaDoituongKcb;
				this._objLuotkham.Locked = 0;
				this._objLuotkham.HienthiBaocao = 1;
				this._objLuotkham.TrangthaiCapcuu = new int?(0);
				this._objLuotkham.IdKhoatiepnhan = new short?(globalVariables.idKhoatheoMay);
				this._objLuotkham.NguoiTao = globalVariables.UserName;
				this._objLuotkham.NgayTao = globalVariables.SysDate;
				this._objLuotkham.Cmt = Utility.sDbnull("");
				this._objLuotkham.DiaChi = this.txtDiachi.Text;
				this._objLuotkham.CachTao = new byte?(0);
				this._objLuotkham.SoBenhAn = Utility.sDbnull("-1");
				this._objLuotkham.Email = Utility.sDbnull("");
				this._objLuotkham.NoiGioithieu = "";
				long num = DateAndTime.DateDiff(DateInterval.WeekOfYear, this.dtpBOD.Value, this.dtpCreatedDate.Value, FirstDayOfWeek.Sunday, FirstWeekOfYear.Jan1);
				long num2 = DateAndTime.DateDiff(DateInterval.Month, this.dtpBOD.Value, this.dtpCreatedDate.Value, FirstDayOfWeek.Sunday, FirstWeekOfYear.Jan1);
				long num3 = DateAndTime.DateDiff(DateInterval.Year, this.dtpBOD.Value, this.dtpCreatedDate.Value, FirstDayOfWeek.Sunday, FirstWeekOfYear.Jan1);
				int num4 = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TIEPDON_TINHTUOI_THEOTUAN", "6", false));
				int num5 = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TIEPDON_TINHTUOI_THEOTHANG", "17", false));
				this._objLuotkham.Tuoi = (int)((this.dtpBOD.CustomFormat == "yyyy") ? num3 : ((num2 <= (long)num4) ? num : ((num2 <= (long)num5) ? num2 : num3)));
				this._objLuotkham.LoaiTuoi = ((this.dtpBOD.CustomFormat == "yyyy") ? 0 : ((num2 <= (long)num4) ? 2 : ((num2 <= (long)num5) ? 1 : 0)));
				this._objLuotkham.IdBenhvienDen = new short?(-1);
				this._objLuotkham.TthaiChuyenden = new byte?(0);
				this._objLuotkham.ChandoanChuyenden = "";
				this._objLuotkham.GiayBhyt = new byte?(0);
				this._objLuotkham.MadtuongSinhsong = "";
				this._objLuotkham.MaKcbbd = "";
				this._objLuotkham.NoiDongtrusoKcbbd = "";
				this._objLuotkham.MaNoicapBhyt = "";
				this._objLuotkham.LuongCoban = new decimal?(globalVariables.LUONGCOBAN);
				this._objLuotkham.MatheBhyt = "";
				this._objLuotkham.MaDoituongBhyt = "";
				this._objLuotkham.MaQuyenloi = new int?(-1);
				this._objLuotkham.DungTuyen = new byte?(0);
				this._objLuotkham.NgayketthucBhyt = null;
				this._objLuotkham.NgaybatdauBhyt = null;
				this._objLuotkham.NgayDu5nam = null;
				this._objLuotkham.NoicapBhyt = "";
				this._objLuotkham.DiachiBhyt = "";
				this._objLuotkham.PtramBhytGoc = new decimal?(Utility.DecimaltoDbnull(0));
				this._objLuotkham.PtramBhyt = new decimal?(Utility.DecimaltoDbnull(0));
				this._objLuotkham.SolanKham = new short?(Utility.Int16Dbnull(0));
				this._objLuotkham.TrieuChung = Utility.ReplaceStr(this.txtChanDoan.Text);
				this._objLuotkham.TrangthaiNgoaitru = new byte?(0);
				this._objLuotkham.TrangthaiNoitru = 0;
				if (this.m_enAct == action.Update)
				{
					this.txtMaLankham.Text = this.m_strMaluotkham;
				}
				this._objLuotkham.MaLuotkham = Utility.sDbnull(this.txtMaLankham.Text, "");
				this._objLuotkham.IdBenhnhan = Utility.Int64Dbnull(this.txtMaBN.Text, -1);
				this._objLuotkham.MotaThem = Utility.sDbnull("");
				this._objLuotkham.LastActionName = action.Add.ToString();
				if (this.m_enAct == action.Update)
				{
					this._objLuotkham.NgayTiepdon = this.dtpCreatedDate.Value;
					this._objLuotkham.NguoiSua = globalVariables.UserName;
					this._objLuotkham.NgaySua = new DateTime?(globalVariables.SysDate);
					this._objLuotkham.IpMaysua = globalVariables.gv_strIPAddress;
					this._objLuotkham.TenMaysua = globalVariables.gv_strComputerName;
				}
				if (this.m_enAct == action.Add || this.m_enAct == action.Insert)
				{
					this._objLuotkham.NgayTiepdon = this.dtpCreatedDate.Value;
					this._objLuotkham.NguoiTiepdon = globalVariables.UserName;
					this._objLuotkham.IpMaytao = globalVariables.gv_strIPAddress;
					this._objLuotkham.TenMaytao = globalVariables.gv_strComputerName;
				}
				result = this._objLuotkham;
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi tạo thông tin lượt khám", ex);
				result = null;
			}
			return result;
		}

		// Token: 0x06001D80 RID: 7552 RVA: 0x00397234 File Offset: 0x00395434
		private void PerformAction(KcbDonthuocChitiet[] arrPresDetail)
		{
			this.isSaved = true;
			switch (this.m_enAct)
			{
			case action.Insert:
				this.InsertPres(arrPresDetail);
				break;
			case action.Update:
				this.UpdatePres(arrPresDetail);
				break;
			}
		}

		// Token: 0x06001D81 RID: 7553 RVA: 0x00397274 File Offset: 0x00395474
		private void PrintPres(int presID)
		{
			try
			{
				DataTable dataTable = SPs.QuaythuocLaythongtinDein(new int?(presID)).GetDataSet().Tables[0];
				if (dataTable.Rows.Count <= 0)
				{
					Utility.ShowMsg("không tìm  thấy thuốc, Có thể bạn chưa lưu được thuốc, \nMời bạn kiểm tra lại", "thông báo", MessageBoxIcon.Exclamation);
				}
				else
				{
					Utility.AddColumToDataTable(ref dataTable, "BarCode", typeof(byte[]));
					THU_VIEN_CHUNG.CreateXML(dataTable, "thamkham_InDonthuocA4.xml");
					Utility.CreateBarcodeData(ref dataTable, presID.ToString());
					string text = "";
					string value = "";
					if (dataTable != null && dataTable.Rows.Count > 0)
					{
					}
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						dataRow["chan_doan"] = ((Utility.sDbnull(dataRow["chan_doan"]).Trim() == "") ? text : (Utility.sDbnull(dataRow["chan_doan"]) + ";" + text));
						dataRow["ma_icd"] = value;
					}
					dataTable.AcceptChanges();
					Utility.UpdateLogotoDatatable(ref dataTable);
					string pVal = "";
					string path = "";
					string text2 = "A5";
					if (PropertyLib._MayInProperties.CoGiayInDonthuoc == Papersize.A4)
					{
						text2 = "A4";
					}
					string text3 = text2;
					string mv_sReportCode;
					if (text3 != null)
					{
						if (text3 == "A5")
						{
							mv_sReportCode = "Quaythuoc_indonthuoc_A5";
							goto IL_1D6;
						}
						if (text3 == "A4")
						{
							mv_sReportCode = "Quaythuoc_indonthuoc_A4";
							goto IL_1D6;
						}
					}
					mv_sReportCode = "Quaythuoc_indonthuoc_A5";
					IL_1D6:
					ReportDocument report = Utility.GetReport("Quaythuoc_indonthuoc_A5", ref pVal, ref path);
					if (report != null)
					{
						frmPrintPreview frmPrintPreview = new frmPrintPreview("IN ĐƠN THUỐC", report, true, true);
						try
						{
							frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
							frmPrintPreview.mv_sReportCode = mv_sReportCode;
							report.SetDataSource(dataTable);
							Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
							Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
							Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
							Utility.SetParameterValue(report, "Phone", globalVariables.Branch_Phone);
							Utility.SetParameterValue(report, "ReportTitle", pVal);
							Utility.SetParameterValue(report, "CurrentDate", Utility.FormatDateTime(globalVariables.SysDate));
							Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
							frmPrintPreview.crptViewer.ReportSource = report;
							if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInBienlai, PropertyLib._MayInProperties.PreviewInDonthuoc))
							{
								frmPrintPreview.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInBienlai, 0);
								frmPrintPreview.ShowDialog();
							}
							else
							{
								frmPrintPreview.addTrinhKy_OnFormLoad();
								report.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
								report.PrintToPrinter(1, false, 0, 0);
							}
							Utility.DefaultNow(this);
						}
						catch (Exception ex)
						{
							Utility.DefaultNow(this);
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06001D82 RID: 7554 RVA: 0x00397624 File Offset: 0x00395824
		private void ProcessData()
		{
		}

		// Token: 0x06001D83 RID: 7555 RVA: 0x00397628 File Offset: 0x00395828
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

		// Token: 0x06001D84 RID: 7556 RVA: 0x0039768C File Offset: 0x0039588C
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

		// Token: 0x06001D85 RID: 7557 RVA: 0x003976E8 File Offset: 0x003958E8
		private void txtCachDung__OnSelectionChanged()
		{
			this.ChiDanThuoc();
		}

		// Token: 0x06001D86 RID: 7558 RVA: 0x003976F2 File Offset: 0x003958F2
		private void txtCachDung__OnShowData()
		{
		}

		// Token: 0x06001D87 RID: 7559 RVA: 0x003976F5 File Offset: 0x003958F5
		private void txtCachDung_TextChanged(object sender, EventArgs e)
		{
			this.ChiDanThuoc();
		}

		// Token: 0x06001D88 RID: 7560 RVA: 0x003976FF File Offset: 0x003958FF
		private void txtdrug__OnChangedView(bool gridview)
		{
			PropertyLib._AppProperties.GridView = gridview;
			PropertyLib.SaveProperty(PropertyLib._AppProperties);
		}

		// Token: 0x06001D89 RID: 7561 RVA: 0x0039771C File Offset: 0x0039591C
		private void txtdrug__OnGridSelectionChanged(string ID, int id_thuockho, string _name, string Dongia, string phuthu, int tutuc)
		{
			this.id_thuockho = id_thuockho;
			this.AllowDrugChanged = false;
			this.txtDrugID.Text = ID;
			this.txtIdThuocKho.Text = Utility.sDbnull(id_thuockho);
			this.txtPrice.Text = Dongia;
		}

		// Token: 0x06001D8A RID: 7562 RVA: 0x0039776C File Offset: 0x0039596C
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
				if (Utility.DoTrim(this.txtDrugID.Text) == "" || Utility.Int32Dbnull(this.txtDrugID.Text, -1) < 0)
				{
					this.m_decPrice = 0m;
					this.tu_tuc = 0;
					this.txtDrugID.Text = "";
					this.txtDrug_Name.Text = "";
					this.txtBietduoc.Clear();
					this.txtDonViDung.Clear();
					this.txtPrice.Text = "0";
					this.txtdrugtypeCode.Clear();
					this.cmdAddDetail.Enabled = false;
					return;
				}
				DataRow[] array = this.m_dtDanhmucthuoc.Select(DmucThuoc.Columns.IdThuoc + "=" + this.txtDrugID.Text);
				if (array.Length > 0)
				{
					this.txtTonKho.Text = CommonLoadDuoc.SoLuongTonTrongKho(-1L, Utility.Int32Dbnull(this.cboStock.SelectedValue), Utility.Int32Dbnull(this.txtDrugID.Text, -1), (long)(this.txtdrug.GridView ? this.id_thuockho : this.txtdrug.id_thuockho), new int?(Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KIEMTRATHUOC_CHOXACNHAN", "1", false), 1)), 0).ToString();
					this.txtDonViDung.Text = array[0]["ten_donvitinh"].ToString();
					this.txtDrug_Name.Text = array[0][DmucThuoc.Columns.TenThuoc].ToString();
					this.txtBietduoc.Text = array[0][DmucThuoc.Columns.HoatChat].ToString();
					this.txtPrice.Text = array[0]["GIA_BAN"].ToString();
					this.tu_tuc = Utility.Int32Dbnull(array[0]["tu_tuc"], 0);
					this.txtdrugtypeCode.Text = array[0][DmucLoaithuoc.Columns.MaLoaithuoc].ToString();
					this.cmdAddDetail.Enabled = true;
				}
				else
				{
					this.m_decPrice = 0m;
					this.tu_tuc = 0;
					this.txtDrugID.Text = "";
					this.txtDrug_Name.Text = "";
					this.txtDonViDung.Clear();
					this.txtPrice.Text = "0";
					this.cmdAddDetail.Enabled = false;
				}
				this.m_blnGetDrugCodeFromList = false;
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.ToString());
			}
			finally
			{
				this.AllowTextChanged = true;
			}
			this.ModifyButton();
		}

		// Token: 0x06001D8B RID: 7563 RVA: 0x00397AAC File Offset: 0x00395CAC
		private void txtMaBenhChinh_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return && this.hasMorethanOne)
			{
				this.DSACH_ICD(this.txtMaBenhChinh, DmucChung.Columns.Ma, 0);
				this.hasMorethanOne = false;
			}
		}

		// Token: 0x06001D8C RID: 7564 RVA: 0x00397AF4 File Offset: 0x00395CF4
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

		// Token: 0x06001D8D RID: 7565 RVA: 0x00397C68 File Offset: 0x00395E68
		private void txtMaBenhphu_GotFocus(object sender, EventArgs e)
		{
			this.txtMaBenhphu_TextChanged(this.txtMaBenhphu, e);
		}

		// Token: 0x06001D8E RID: 7566 RVA: 0x00397C7C File Offset: 0x00395E7C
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

		// Token: 0x06001D8F RID: 7567 RVA: 0x00397CFC File Offset: 0x00395EFC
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

		// Token: 0x06001D90 RID: 7568 RVA: 0x00397E54 File Offset: 0x00396054
		private void txtPrice_TextChanged(object sender, EventArgs e)
		{
			Utility.FormatCurrencyHIS(this.txtPrice);
			this.txtThanhtien.Text = Utility.sDbnull(Utility.Int16Dbnull(this.txtSoluong.Text, 0) * Utility.DecimaltoDbnull(this.txtPrice.Text, 0));
		}

		// Token: 0x06001D91 RID: 7569 RVA: 0x00397EBA File Offset: 0x003960BA
		private void txtSoluong_KeyDown(object sender, KeyEventArgs e)
		{
		}

		// Token: 0x06001D92 RID: 7570 RVA: 0x00397EC0 File Offset: 0x003960C0
		private void txtSoluong_TextChanged(object sender, EventArgs e)
		{
			try
			{
				Utility.ResetMessageError(this.errorProvider1);
				if (CommonLoadDuoc.IsKiemTraTonKho(Utility.Int32Dbnull(this.cboStock.SelectedValue, 0)) && Utility.DecimaltoDbnull(this.txtSoluong.Text, 0) > Utility.Int32Dbnull(this.txtTonKho.Text, 0))
				{
					Utility.SetMsgError(this.errorProvider1, this.txtSoluong, "Số lượng thuốc cấp phát vượt quá số lượng thuốc trong kho. Mời bạn kiểm tra lại");
					this.txtSoluong.Focus();
				}
				else
				{
					this.txtThanhtien.Text = Utility.sDbnull(Utility.Int16Dbnull(this.txtSoluong.Text, 0) * Utility.DecimaltoDbnull(this.txtPrice.Text, 0));
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001D93 RID: 7571 RVA: 0x00397FC8 File Offset: 0x003961C8
		private void txtSolan_TextChanged(object sender, EventArgs e)
		{
			this.ChiDanThuoc();
		}

		// Token: 0x06001D94 RID: 7572 RVA: 0x00397FD2 File Offset: 0x003961D2
		private void txtSoLuongDung_TextChanged(object sender, EventArgs e)
		{
			this.ChiDanThuoc();
		}

		// Token: 0x06001D95 RID: 7573 RVA: 0x00397FDC File Offset: 0x003961DC
		private void UpdateChiDanThem()
		{
		}

		// Token: 0x06001D96 RID: 7574 RVA: 0x00397FE0 File Offset: 0x003961E0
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

		// Token: 0x06001D97 RID: 7575 RVA: 0x00398060 File Offset: 0x00396260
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

		// Token: 0x06001D98 RID: 7576 RVA: 0x00398134 File Offset: 0x00396334
		private void UpdatePres()
		{
			Dictionary<long, long> lstPresDetail = new Dictionary<long, long>();
			KcbDonthuocChitiet[] array = this.CreateArrayPresDetail();
			if (array != null)
			{
				this.CreatePatientInfo();
				this._actionResult = this._KEDONTHUOC.CapnhatDonthuoc(this.objBenhnhan, this._objLuotkham, this.CreateNewPres(), array, ref this.IdDonthuoc, ref lstPresDetail);
				ActionResult actionResult = this._actionResult;
				if (actionResult != ActionResult.Error)
				{
					if (actionResult == ActionResult.Success)
					{
						this.UpdateChiDanThem();
						DataRow[] array2 = this.m_dtPatients.Select(KcbDanhsachBenhnhan.Columns.IdBenhnhan + "=" + this.objBenhnhan.IdBenhnhan);
						if (array2 != null && array2.Length > 0)
						{
							KcbDanhsachBenhnhanCollection kcbDanhsachBenhnhanCollection = new KcbDanhsachBenhnhanCollection();
							kcbDanhsachBenhnhanCollection.Add(this.objBenhnhan);
							DataTable dataTable = new DataTable();
							dataTable = kcbDanhsachBenhnhanCollection.ToDataTable();
							Utility.CopyData(dataTable.Rows[0], ref array2[0]);
							this.m_dtPatients.AcceptChanges();
						}
						this.setMsg(this.lblMsg, "Bạn thực hiện lưu đơn thuốc thành công", false);
						this.UpdateDetailID(lstPresDetail);
						this.m_blnCancel = false;
					}
				}
				else
				{
					this.setMsg(this.lblMsg, "Lỗi trong quá trình lưu đơn thuốc", true);
				}
			}
		}

		// Token: 0x06001D99 RID: 7577 RVA: 0x00398278 File Offset: 0x00396478
		private void UpdatePres(KcbDonthuocChitiet[] arrPresDetail)
		{
			Dictionary<long, long> lstPresDetail = new Dictionary<long, long>();
			if (arrPresDetail != null)
			{
				KcbDanhsachBenhnhan kcbDanhsachBenhnhan = this.CreatePatientInfo();
				this.TaoLuotkham();
				this._actionResult = this._KEDONTHUOC.CapnhatDonthuoc(kcbDanhsachBenhnhan, this._objLuotkham, this.CreateNewPres(), arrPresDetail, ref this.IdDonthuoc, ref lstPresDetail);
				ActionResult actionResult = this._actionResult;
				if (actionResult != ActionResult.Error)
				{
					if (actionResult == ActionResult.Success)
					{
						this.UpdateChiDanThem();
						DataRow[] array = this.m_dtPatients.Select(KcbDanhsachBenhnhan.Columns.IdBenhnhan + "=" + this.objBenhnhan.IdBenhnhan);
						if (array != null && array.Length > 0)
						{
							KcbDanhsachBenhnhanCollection kcbDanhsachBenhnhanCollection = new KcbDanhsachBenhnhanCollection();
							kcbDanhsachBenhnhanCollection.Add(this.objBenhnhan);
							DataTable dataTable = new DataTable();
							dataTable = kcbDanhsachBenhnhanCollection.ToDataTable();
							Utility.CopyData(dataTable.Rows[0], ref array[0]);
							this.m_dtPatients.AcceptChanges();
						}
						this.setMsg(this.lblMsg, "Bạn thực hiện lưu đơn thuốc thành công", false);
						this.UpdateDetailID(lstPresDetail);
						this.m_blnCancel = false;
					}
				}
				else
				{
					this.setMsg(this.lblMsg, "Lỗi trong quá trình lưu đơn thuốc", true);
				}
			}
		}

		// Token: 0x06001D9A RID: 7578 RVA: 0x003983B8 File Offset: 0x003965B8
		private void txtTuoi_TextChanged(object sender, EventArgs e)
		{
			try
			{
				if (this._allowAgeChanged)
				{
					if (!string.IsNullOrEmpty(this.txtTuoi.Text))
					{
						if (this.dtpBOD.CustomFormat == "yyyy")
						{
							this.dtpBOD.Value = new DateTime(Utility.Int32Dbnull(globalVariables.SysDate.Year - Utility.Int32Dbnull(this.txtTuoi.Text, 0)), this.dtpBOD.Value.Month, this.dtpBOD.Value.Day, this.dtpBOD.Value.Hour, this.dtpBOD.Value.Minute, 0);
						}
						else if (this.objBenhnhan != null && this._objLuotkham != null)
						{
							this.dtpBOD.Value = Convert.ToDateTime(this.objBenhnhan.NgaySinh);
							UIAction.SetText(this.lblLoaituoi, (this._objLuotkham.LoaiTuoi == 0) ? "" : ((this._objLuotkham.LoaiTuoi == 1) ? "Tháng" : "Tuần"));
						}
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06001D9B RID: 7579 RVA: 0x0039853C File Offset: 0x0039673C
		private void chktaikham_CheckedChanged(object sender, EventArgs e)
		{
			if (this.chktaikham.Checked)
			{
				this.dtpNgaytaikham.Enabled = true;
				this.dtpNgaytaikham.Value = globalVariables.SysDate;
			}
			else
			{
				this.dtpNgaytaikham.Enabled = false;
			}
		}

		// Token: 0x06001D9C RID: 7580 RVA: 0x00398590 File Offset: 0x00396790
		private void txtTEN_BN_Leave(object sender, EventArgs e)
		{
			string[] array = this.txtTEN_BN.Text.Split(new char[]
			{
				','
			});
			if (Utility.Int64Dbnull(array[0]) > 0L)
			{
				this.objBenhnhan = new Select().From(KcbDanhsachBenhnhan.Schema).Where(KcbDanhsachBenhnhan.Columns.IdBenhnhan).IsEqualTo(Utility.Int64Dbnull(array[0])).ExecuteSingle<KcbDanhsachBenhnhan>();
				if (this.objBenhnhan != null)
				{
					this.txtMaBN.Text = Utility.sDbnull(this.objBenhnhan.IdBenhnhan, "-1");
					this.txtTEN_BN.Text = Utility.sDbnull(this.objBenhnhan.TenBenhnhan, "");
					this.cboPatientSex.SelectedValue = Utility.Int16Dbnull(this.objBenhnhan.IdGioitinh, 0);
					this.txtTuoi.Text = Utility.sDbnull(globalVariables.SysDate.Year - (int)this.objBenhnhan.NamSinh);
					this.txtDiachi.Text = Utility.sDbnull(this.objBenhnhan.DiaChi);
					this.txtSoDT.Text = Utility.sDbnull(this.objBenhnhan.DienThoai);
					this.txtNgheNghiep.Text = Utility.sDbnull(this.objBenhnhan.NgheNghiep);
					this.txtdrug.Focus();
					return;
				}
			}
			this.txtTEN_BN.Text = Utility.CapitalizeWords(this.txtTEN_BN.Text.Trim());
		}

		// Token: 0x06001D9D RID: 7581 RVA: 0x00398763 File Offset: 0x00396963
		private void chkAutoSaveSotaydonthuoc_CheckedChanged(object sender, EventArgs e)
		{
			PropertyLib._QuaythuocProperties.TuDongLuusotay = this.chkAutoSaveSotaydonthuoc.Checked;
			PropertyLib.SaveProperty(PropertyLib._QuaythuocProperties);
		}

		// Token: 0x06001D9E RID: 7582 RVA: 0x00398788 File Offset: 0x00396988
		private void cmdLuuchidan_Click(object sender, EventArgs e)
		{
			Utility.SetMsg(this.lblMsg, "", false);
			if (this.txtdrug.MyCode == "-1")
			{
				Utility.SetMsg(this.lblMsg, "Bạn cần chọn thuốc trước khi lưu chỉ dẫn dùng thuốc", true);
				this.txtdrug.Focus();
			}
			else
			{
				try
				{
					DmucChidanKedonthuoc dmucChidanKedonthuoc = new Select().From(DmucChidanKedonthuoc.Schema).Where(DmucChidanKedonthuoc.Columns.IdThuoc).IsEqualTo(this.txtDrugID.Text).And(DmucChidanKedonthuoc.Columns.IdBacsi).IsEqualTo(globalVariables.gv_intIDNhanvien).ExecuteSingle<DmucChidanKedonthuoc>();
					if (dmucChidanKedonthuoc == null)
					{
						dmucChidanKedonthuoc = new DmucChidanKedonthuoc();
						dmucChidanKedonthuoc.IsNew = true;
					}
					else
					{
						dmucChidanKedonthuoc.IsNew = false;
						dmucChidanKedonthuoc.MarkOld();
					}
					dmucChidanKedonthuoc.IdBacsi = globalVariables.gv_intIDNhanvien;
					dmucChidanKedonthuoc.IdThuoc = Utility.Int32Dbnull(this.txtdrug.MyID, -1);
					dmucChidanKedonthuoc.SolanDung = Utility.DoTrim(this.txtSolan.Text);
					dmucChidanKedonthuoc.SoluongDung = Utility.DoTrim(this.txtSoLuongDung.Text);
					dmucChidanKedonthuoc.SoLuong = Utility.Int32Dbnull(Utility.DecimaltoDbnull(this.txtSoluong.Text, 0));
					dmucChidanKedonthuoc.ChidanThem = Utility.DoTrim(this.txtChiDanThem.Text);
					dmucChidanKedonthuoc.CachDung = Utility.DoTrim(this.txtCachDung.Text);
					dmucChidanKedonthuoc.Save();
				}
				catch (Exception ex)
				{
					Utility.CatchException(ex);
				}
			}
		}

		// Token: 0x06001D9F RID: 7583 RVA: 0x00398940 File Offset: 0x00396B40
		private void mnuBOD_Click(object sender, EventArgs e)
		{
			this.dtpBOD.CustomFormat = (this.mnuBOD.Checked ? "dd/MM/yyyy" : "yyyy");
			this.txtTuoi.Enabled = (this.dtpBOD.CustomFormat == "yyyy");
			this.lblLoaituoi.Visible = (this.dtpBOD.CustomFormat != "yyyy");
			this.dtpBOD_TextChanged(this.dtpBOD, e);
		}

		// Token: 0x06001DA0 RID: 7584 RVA: 0x003989C4 File Offset: 0x00396BC4
		private void dtpBOD_TextChanged(object sender, EventArgs e)
		{
			this._allowAgeChanged = false;
			long num = DateAndTime.DateDiff(DateInterval.WeekOfYear, this.dtpBOD.Value, this.dtpCreatedDate.Value, FirstDayOfWeek.Sunday, FirstWeekOfYear.Jan1);
			long num2 = DateAndTime.DateDiff(DateInterval.Month, this.dtpBOD.Value, this.dtpCreatedDate.Value, FirstDayOfWeek.Sunday, FirstWeekOfYear.Jan1);
			long num3 = DateAndTime.DateDiff(DateInterval.Year, this.dtpBOD.Value, this.dtpCreatedDate.Value, FirstDayOfWeek.Sunday, FirstWeekOfYear.Jan1);
			int num4 = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TIEPDON_TINHTUOI_THEOTUAN", "6", false));
			int num5 = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TIEPDON_TINHTUOI_THEOTHANG", "17", false));
			int num6 = (int)((num2 <= (long)num4) ? num : ((num2 <= (long)num5) ? num2 : num3));
			string content = (num2 <= (long)num4) ? "Tuần" : ((num2 <= (long)num5) ? "Tháng" : "");
			if (this.dtpBOD.CustomFormat == "yyyy")
			{
				num6 = (int)num3;
			}
			this.txtTuoi.Text = num6.ToString();
			UIAction.SetText(this.lblLoaituoi, content);
			this._allowAgeChanged = true;
		}

		// Token: 0x06001DA1 RID: 7585 RVA: 0x00398AE8 File Offset: 0x00396CE8
		private void chkThoatsaukhiluu_CheckedChanged(object sender, EventArgs e)
		{
			PropertyLib._QuaythuocProperties.CloseAfterSave = this.chkThoatsaukhiluu.Checked;
			PropertyLib.SaveProperty(PropertyLib._QuaythuocProperties);
		}

		// Token: 0x04002F8F RID: 12175
		private readonly bool APDUNG_GIATHUOC_DOITUONG = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("APDUNG_GIATHUOC_DOITUONG", "0", true), 0) == 1;

		// Token: 0x04002F90 RID: 12176
		private readonly KCB_KEDONTHUOC _KEDONTHUOC = new KCB_KEDONTHUOC();

		// Token: 0x04002F91 RID: 12177
		private readonly Dictionary<long, string> lstChangeData = new Dictionary<long, string>();

		// Token: 0x04002F92 RID: 12178
		private bool AllowDrugChanged;

		// Token: 0x04002F93 RID: 12179
		private bool AllowTextChanged;

		// Token: 0x04002F94 RID: 12180
		public CallActionKieuKeDon CallActionKeDon = CallActionKieuKeDon.TheoDoiTuong;

		// Token: 0x04002F95 RID: 12181
		private bool FilterAgain;

		// Token: 0x04002F96 RID: 12182
		private bool Giathuoc_quanhe = false;

		// Token: 0x04002F97 RID: 12183
		private long IdDonthuoc = -1L;

		// Token: 0x04002F98 RID: 12184
		public string KIEU_THUOC_VT = "THUOC";

		// Token: 0x04002F99 RID: 12185
		private string LOAIKHOTHUOC = "KHO";

		// Token: 0x04002F9A RID: 12186
		private bool Manual;

		// Token: 0x04002F9B RID: 12187
		public short ObjectType_Id = -1;

		// Token: 0x04002F9C RID: 12188
		private bool Selected;

		// Token: 0x04002F9D RID: 12189
		private string TEN_BENHPHU = "";

		// Token: 0x04002F9E RID: 12190
		private bool _Found = false;

		// Token: 0x04002F9F RID: 12191
		private ActionResult _actionResult = ActionResult.Error;

		// Token: 0x04002FA0 RID: 12192
		private DataTable _mDtqheCamchidinhChungphieu = new DataTable();

		// Token: 0x04002FA1 RID: 12193
		private MoneyByLetter _moneyByLetter = new MoneyByLetter();

		// Token: 0x04002FA2 RID: 12194
		public KcbLuotkham _objLuotkham = null;

		// Token: 0x04002FA3 RID: 12195
		private string _rowFilter = "1=1";

		// Token: 0x04002FA4 RID: 12196
		private ActionResult _temp = ActionResult.Success;

		// Token: 0x04002FA5 RID: 12197
		private bool blnHasLoaded;

		// Token: 0x04002FA6 RID: 12198
		private long currentIdthuockho = 0L;

		// Token: 0x04002FA7 RID: 12199
		private DataTable dtBenhnhan = new DataTable();

		// Token: 0x04002FA8 RID: 12200
		private DataTable dtStockList;

		// Token: 0x04002FA9 RID: 12201
		public DataTable dt_ICD = new DataTable();

		// Token: 0x04002FAA RID: 12202
		public DataTable dt_ICD_PHU = new DataTable();

		// Token: 0x04002FAB RID: 12203
		public CallAction em_CallAction = CallAction.FromMenu;

		// Token: 0x04002FAC RID: 12204
		private bool hasChanged;

		// Token: 0x04002FAD RID: 12205
		private bool hasMorethanOne = true;

		// Token: 0x04002FAE RID: 12206
		public int id_kham = -1;

		// Token: 0x04002FAF RID: 12207
		private int id_thuockho = -1;

		// Token: 0x04002FB0 RID: 12208
		private bool isLike = true;

		// Token: 0x04002FB1 RID: 12209
		public bool isLoaded = false;

		// Token: 0x04002FB2 RID: 12210
		private bool isSaved;

		// Token: 0x04002FB3 RID: 12211
		private decimal m_Surcharge;

		// Token: 0x04002FB4 RID: 12212
		public bool m_blnCancel = true;

		// Token: 0x04002FB5 RID: 12213
		private bool m_blnGetDrugCodeFromList;

		// Token: 0x04002FB6 RID: 12214
		private decimal m_decPrice;

		// Token: 0x04002FB7 RID: 12215
		private DataTable m_dtCD_DVD = new DataTable();

		// Token: 0x04002FB8 RID: 12216
		public DataTable m_dtDanhmucthuoc = new DataTable();

		// Token: 0x04002FB9 RID: 12217
		public DataTable m_dtDonthuocChitiet = new DataTable();

		// Token: 0x04002FBA RID: 12218
		public DataTable m_dtDonthuocChitiet_View = new DataTable();

		// Token: 0x04002FBB RID: 12219
		public DataTable m_dtPatients = new DataTable();

		// Token: 0x04002FBC RID: 12220
		public action m_enAct = action.Insert;

		// Token: 0x04002FBD RID: 12221
		private string m_strMaluotkham = "";

		// Token: 0x04002FBE RID: 12222
		public KcbDanhsachBenhnhan objBenhnhan = null;

		// Token: 0x04002FBF RID: 12223
		private QheDoituongThuoc objectPolicy = null;

		// Token: 0x04002FC0 RID: 12224
		private QheDoituongThuoc objectPolicyTutuc = null;

		// Token: 0x04002FC1 RID: 12225
		private string rowFilter = "1=2";

		// Token: 0x04002FC2 RID: 12226
		private string strSaveandprintPath = Application.StartupPath + "\\CAUHINH\\SaveAndPrintConfigKedonthuoc.txt";

		// Token: 0x04002FC3 RID: 12227
		private int tu_tuc;

		// Token: 0x04002FC4 RID: 12228
		public string v_PatientCode = "";

		// Token: 0x04002FC5 RID: 12229
		public int v_Patient_ID = -1;

		// Token: 0x04002FC7 RID: 12231
		private bool _allowAgeChanged = true;

		// Token: 0x02000117 RID: 279
		// (Invoke) Token: 0x06001DAE RID: 7598
		public delegate void OnPayment(long idBn);
	}
}
