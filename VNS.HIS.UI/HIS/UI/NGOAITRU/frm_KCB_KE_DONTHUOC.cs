using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using Janus.Windows.CalendarCombo;
using Janus.Windows.Common.Layouts;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using Janus.Windows.UI.Dock;
using Janus.Windows.UI.StatusBar;
using Janus.Windows.UI.Tab;
using MaskedTextBox;
using NLog;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.NGHIEPVU.THUOC;
using VNS.HIS.UCs;
using VNS.HIS.UI.DANHMUC;
using VNS.HIS.UI.Forms.NGOAITRU;
using VNS.Libs;
using VNS.Libs.AppUI;
using VNS.Properties;
using VNS.UCs;

namespace VNS.HIS.UI.NGOAITRU
{
	// Token: 0x020000F6 RID: 246
	public partial class frm_KCB_KE_DONTHUOC : Form
	{
		// Token: 0x060018E9 RID: 6377 RVA: 0x0030F110 File Offset: 0x0030D310
		public frm_KCB_KE_DONTHUOC(string kieuThuocVt)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.log = LogManager.GetLogger("KCB_KEDONTHUOC");
			this.KIEU_THUOC_VT = kieuThuocVt;
			if (kieuThuocVt == "VT")
			{
				this.Text = "KÊ VẬT TƯ";
			}
			else
			{
				this.Text = "KÊ ĐƠN THUỐC";
			}
			base.KeyPreview = true;
			this.dtpCreatedDate.Value = (this.dtNgayIn.Value = (this.dtNgayKhamLai.Value = globalVariables.SysDate));
			this.InitEvents();
			this.CauHinh();
			this.txtDrugID.Visible = globalVariables.IsAdmin;
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060018EA RID: 6378 RVA: 0x0030F368 File Offset: 0x0030D568
		// (set) Token: 0x060018EB RID: 6379 RVA: 0x0030F385 File Offset: 0x0030D585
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

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060018EC RID: 6380 RVA: 0x0030F398 File Offset: 0x0030D598
		// (set) Token: 0x060018ED RID: 6381 RVA: 0x0030F3B5 File Offset: 0x0030D5B5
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

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060018EE RID: 6382 RVA: 0x0030F3C8 File Offset: 0x0030D5C8
		// (set) Token: 0x060018EF RID: 6383 RVA: 0x0030F3DF File Offset: 0x0030D5DF
		private int ID_Goi_Dvu { get; set; }

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060018F0 RID: 6384 RVA: 0x0030F3E8 File Offset: 0x0030D5E8
		// (set) Token: 0x060018F1 RID: 6385 RVA: 0x0030F3FF File Offset: 0x0030D5FF
		public string MaDoiTuong { get; set; }

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060018F2 RID: 6386 RVA: 0x0030F408 File Offset: 0x0030D608
		// (set) Token: 0x060018F3 RID: 6387 RVA: 0x0030F41F File Offset: 0x0030D61F
		public KcbLuotkham objLuotkham { get; set; }

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060018F4 RID: 6388 RVA: 0x0030F428 File Offset: 0x0030D628
		// (set) Token: 0x060018F5 RID: 6389 RVA: 0x0030F43F File Offset: 0x0030D63F
		public KcbDangkyKcb objRegExam { get; set; }

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060018F6 RID: 6390 RVA: 0x0030F448 File Offset: 0x0030D648
		// (set) Token: 0x060018F7 RID: 6391 RVA: 0x0030F45F File Offset: 0x0030D65F
		public NoitruPhieudieutri objPhieudieutriNoitru { get; set; }

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060018F8 RID: 6392 RVA: 0x0030F468 File Offset: 0x0030D668
		// (set) Token: 0x060018F9 RID: 6393 RVA: 0x0030F47F File Offset: 0x0030D67F
		public int m_intKieudonthuoc { get; set; }

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060018FA RID: 6394 RVA: 0x0030F488 File Offset: 0x0030D688
		// (set) Token: 0x060018FB RID: 6395 RVA: 0x0030F49F File Offset: 0x0030D69F
		public int TrongGoi { get; set; }

		// Token: 0x060018FC RID: 6396 RVA: 0x0030F4DC File Offset: 0x0030D6DC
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

		// Token: 0x060018FD RID: 6397 RVA: 0x0030F6EC File Offset: 0x0030D8EC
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

		// Token: 0x060018FE RID: 6398 RVA: 0x0030F888 File Offset: 0x0030DA88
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

		// Token: 0x060018FF RID: 6399 RVA: 0x0030FC78 File Offset: 0x0030DE78
		private void AddPreDetail()
		{
			try
			{
				if (Utility.Int32Dbnull(this.txtDrugID.Text, -1) > 0)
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
					string text = string.Empty;
					string text2 = string.Empty;
					this.setMsg(this.lblMsg, "", false);
					if (this.chkTutuc.Checked)
					{
						this.tu_tuc = 1;
					}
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
						this.setMsg(this.lblMsg, string.Concat(new object[]
						{
							"Thuốc đã đặt giới hạn kê tối đa 1 lần nhỏ hơn hoặc bằng ",
							Utility.Int32Dbnull(this.txtGioihanke.Text, 0),
							" ",
							this.txtDonViTinh.Text
						}), true);
						this.txtSoluong.Focus();
					}
					else
					{
						this.log.Trace("Bat dau them chi tiet don thuoc.......................................................................................");
						if (Utility.Int32Dbnull(this.objDKho.KtraTon) == 1)
						{
							decimal num = CommonLoadDuoc.SoLuongTonTrongKho(-1L, Utility.Int32Dbnull(this.cboStock.SelectedValue), Utility.Int32Dbnull(this.txtDrugID.Text, -1), (long)(this.txtdrug.GridView ? this.id_thuockho : this.txtdrug.id_thuockho), new int?(Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KIEMTRATHUOC_CHOXACNHAN", "1", false), 1)), Utility.ByteDbnull(this.objLuotkham.Noitru, 0));
							this.log.Trace("1. Lay xong so luong ton kho ke don");
							if (Utility.DecimaltoDbnull(this.txtSoluong.Text, 0) > num)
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
								}), this.txtSoluong.Text, num), "Cảnh báo", MessageBoxIcon.Hand);
								this.txtSoluong.Focus();
								return;
							}
						}
						byte? b = this.objLuotkham.IdLoaidoituongKcb;
						int? num2 = (b != null) ? new int?((int)b.GetValueOrDefault()) : null;
						if (num2 != null)
						{
							b = this.objLuotkham.DungTuyen;
							num2 = ((b != null) ? new int?((int)b.GetValueOrDefault()) : null);
							if (num2 != null)
							{
								DataTable objThuocKhoCollection = new XuatThuoc().GetObjThuocKhoCollection(Utility.Int32Dbnull(this.cboStock.SelectedValue, 0), Utility.Int32Dbnull(this.txtDrugID.Text, -1), this.txtdrug.GridView ? this.id_thuockho : this.txtdrug.id_thuockho, Utility.DecimaltoDbnull(this.txtSoluong.Text, 0), Utility.ByteDbnull(this.objLuotkham.IdLoaidoituongKcb.Value, 0), Utility.ByteDbnull(this.objLuotkham.DungTuyen.Value, 0), (byte)this.noitru, (byte)this.tu_tuc);
								List<KcbDonthuocChitiet> list = new List<KcbDonthuocChitiet>();
								foreach (object obj in objThuocKhoCollection.Rows)
								{
									DataRow dataRow = (DataRow)obj;
									decimal num3 = Utility.DecimaltoDbnull(dataRow[TThuockho.Columns.SoLuong], 0);
									if (num3 > 0m)
									{
										DataRow[] array = this.m_dtDonthuocChitiet.Select(string.Concat(new object[]
										{
											TThuockho.Columns.IdThuockho,
											"=",
											Utility.sDbnull(dataRow[TThuockho.Columns.IdThuockho]),
											" AND tu_tuc=",
											this.tu_tuc
										}));
										if (array.Length > 0)
										{
											array[0][KcbDonthuocChitiet.Columns.SoLuong] = Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) + num3;
											array[0][KcbDonthuocChitiet.Columns.SluongMua] = Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.SluongMua]) + num3;
											array[0]["TT_KHONG_PHUTHU"] = Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.DonGia]);
											array[0]["TT"] = Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.DonGia]) + Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu]));
											array[0]["TT_BHYT"] = Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BhytChitra]);
											array[0]["TT_BN"] = Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BnhanChitra], 0) + Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu], 0));
											array[0]["TT_PHUTHU"] = Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu], 0);
											array[0]["TT_BN_KHONG_PHUTHU"] = Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BnhanChitra], 0);
											this.AddtoView(array[0], num3);
											list.Add(this.GetNewItem(array[0]));
										}
										else
										{
											DataRow dataRow2 = this.m_dtDonthuocChitiet.NewRow();
											dataRow2[DmucThuoc.Columns.TenThuoc] = Utility.sDbnull(this.txtDrug_Name.Text, "");
											dataRow2[KcbDonthuocChitiet.Columns.SoLuong] = num3;
											dataRow2[KcbDonthuocChitiet.Columns.SluongMua] = num3;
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
											dataRow2["ten_donvitinh"] = this.txtDonViTinh.Text;
											dataRow2["sNgay_hethan"] = Utility.sDbnull(dataRow["sNgay_hethan"], "");
											dataRow2["sNgay_nhap"] = Utility.sDbnull(dataRow["sNgay_nhap"], "");
											dataRow2[KcbDonthuocChitiet.Columns.NgayHethan] = dataRow[TThuockho.Columns.NgayHethan];
											dataRow2[KcbDonthuocChitiet.Columns.NgayNhap] = dataRow[TThuockho.Columns.NgayNhap];
											dataRow2[KcbDonthuocChitiet.Columns.IdKho] = Utility.Int32Dbnull(this.cboStock.SelectedValue, -1);
											dataRow2[TDmucKho.Columns.TenKho] = Utility.sDbnull(this.cboStock.Text, -1);
											dataRow2[KcbDonthuocChitiet.Columns.DonviTinh] = this.txtDonViTinh.Text;
											dataRow2[DmucThuoc.Columns.HoatChat] = this.txtBietduoc.Text;
											dataRow2[KcbDonthuocChitiet.Columns.ChidanThem] = this.txtChiDanThem.Text;
											dataRow2[KcbDonthuocChitiet.Columns.MotaThem] = Utility.sDbnull(this.txtChiDanDungThuoc.Text);
											dataRow2["mota_them_chitiet"] = Utility.sDbnull(this.txtChiDanDungThuoc.Text);
											dataRow2[KcbDonthuocChitiet.Columns.CachDung] = Utility.sDbnull(this.txtCachDung.Text);
											dataRow2[KcbDonthuocChitiet.Columns.SoluongDung] = Utility.sDbnull(this.txtSoLuongDung.Text);
											dataRow2[KcbDonthuocChitiet.Columns.SolanDung] = Utility.sDbnull(this.txtSolan.Text);
											dataRow2["ma_loaithuoc"] = this.txtdrugtypeCode.Text;
											dataRow2["ten_loaithuoc"] = this.txttenloaithuoc.Text;
											dataRow2[KcbDonthuocChitiet.Columns.TrangthaiThanhtoan] = 0;
											dataRow2[KcbDonthuocChitiet.Columns.SttIn] = this.GetMaxSTT(this.m_dtDonthuocChitiet);
											dataRow2[KcbDonthuocChitiet.Columns.TuTuc] = this.tu_tuc;
											dataRow2[KcbDonthuocChitiet.Columns.DonGia] = Utility.DecimaltoDbnull(dataRow["GIA_BAN"], 0);
											dataRow2[KcbDonthuocChitiet.Columns.PtramBhyt] = this.objLuotkham.PtramBhyt;
											dataRow2[KcbDonthuocChitiet.Columns.PtramBhytGoc] = this.objLuotkham.PtramBhytGoc;
											dataRow2[KcbDonthuocChitiet.Columns.MaDoituongKcb] = this.MaDoiTuong;
											dataRow2[KcbDonthuocChitiet.Columns.KieuBiendong] = dataRow["kieubiendong"];
											if (this.em_CallAction == CallAction.FromMenu)
											{
												if (this.tu_tuc == 0)
												{
													decimal num4;
													if (this.objLuotkham.DungTuyen == 1)
													{
														num4 = Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.DonGia], 0) * (Utility.DecimaltoDbnull(this.objLuotkham.PtramBhyt, 0) / 100m);
													}
													else if (this.objLuotkham.TrangthaiNoitru <= 0)
													{
														num4 = Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.DonGia], 0) * (Utility.DecimaltoDbnull(this.objLuotkham.PtramBhyt, 0) / 100m);
													}
													else
													{
														num4 = Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.DonGia], 0) * (Utility.DecimaltoDbnull(this.objLuotkham.PtramBhytGoc, 0) / 100m) * (this._bhytPtramTraituyennoitru / 100m);
													}
													decimal num5 = Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.DonGia], 0) - num4;
													dataRow2[KcbDonthuocChitiet.Columns.BhytChitra] = num4;
													dataRow2[KcbDonthuocChitiet.Columns.BnhanChitra] = num5;
												}
												else
												{
													dataRow2[KcbDonthuocChitiet.Columns.PtramBhyt] = 0;
													dataRow2[KcbDonthuocChitiet.Columns.BhytChitra] = 0;
													dataRow2[KcbDonthuocChitiet.Columns.BnhanChitra] = Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.DonGia], 0);
												}
											}
											dataRow2["TT_KHONG_PHUTHU"] = Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.DonGia]);
											dataRow2["TT"] = Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.DonGia]) + Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.PhuThu]));
											dataRow2["TT_BHYT"] = Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.BhytChitra]);
											dataRow2["TT_BN"] = Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.BnhanChitra], 0) + Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.PhuThu], 0));
											dataRow2["TT_PHUTHU"] = Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.PhuThu], 0);
											dataRow2["TT_BN_KHONG_PHUTHU"] = Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.BnhanChitra], 0);
											text2 = this.KiemtraCamchidinhchungphieu(Utility.Int32Dbnull(dataRow2[KcbDonthuocChitiet.Columns.IdThuoc], 0), Utility.sDbnull(dataRow2[DmucThuoc.Columns.TenThuoc], ""));
											this.log.Trace("3. Đã kiểm tra xong cấm chỉ định chung đơn thuốc");
											if (text2 != string.Empty)
											{
												text += text2;
											}
											else
											{
												this.m_dtDonthuocChitiet.Rows.Add(dataRow2);
												this.AddtoView(dataRow2, num3);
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
							}
						}
						this.ClearControl();
						this.txtdrug.Focus();
						this.txtdrug.SelectAll();
						this.m_dtDanhmucthuoc.DefaultView.RowFilter = "1=2";
						this.m_dtDanhmucthuoc.AcceptChanges();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
			finally
			{
				this.log.Trace("KẾT THÚC THÊM CHI TIẾT THUỐC.......................................................................................");
			}
		}

		// Token: 0x06001900 RID: 6400 RVA: 0x003110DC File Offset: 0x0030F2DC
		private void AddQuantity(int id_thuoc, int id_thuockho, decimal newQuantity)
		{
			try
			{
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
					decimal num = Utility.DecimaltoDbnull(dataRow[TThuockho.Columns.SoLuong], 0);
					if (num > 0m)
					{
						DataRow[] array = this.m_dtDonthuocChitiet.Select(string.Concat(new object[]
						{
							TThuockho.Columns.IdThuockho,
							"=",
							Utility.sDbnull(dataRow[TThuockho.Columns.IdThuockho]),
							" AND tu_tuc=",
							this.chkTutuc.Checked ? 1 : this.tu_tuc
						}));
						if (array.Length > 0)
						{
							array[0][KcbDonthuocChitiet.Columns.SoLuong] = Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) + num;
							newQuantity -= num;
							array[0]["TT_KHONG_PHUTHU"] = Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.DonGia]);
							array[0]["TT"] = Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.DonGia]) + Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu]));
							array[0]["TT_BHYT"] = Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BhytChitra]);
							array[0]["TT_BN"] = Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BnhanChitra], 0) + Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu], 0));
							array[0]["TT_PHUTHU"] = Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu], 0);
							array[0]["TT_BN_KHONG_PHUTHU"] = Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BnhanChitra], 0);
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
							dataRow2["ten_donvitinh"] = this.txtDonViTinh.Text;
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
							dataRow2["ten_loaithuoc"] = this.txttenloaithuoc.Text;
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
										num2 = Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.DonGia], 0) * (Utility.DecimaltoDbnull(this.objLuotkham.PtramBhytGoc, 0) / 100m) * (this._bhytPtramTraituyennoitru / 100m);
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
							decimal d2 = newQuantity - num;
							this.AddtoView(dataRow2, (d2 > 0m) ? num : newQuantity);
							list.Add(this.GetNewItem(dataRow2));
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

		// Token: 0x06001901 RID: 6401 RVA: 0x00311FB8 File Offset: 0x003101B8
		private void AddtoView(DataRow newDr, decimal newQuantity)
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
				Utility.sDbnull(newDr[KcbDonthuocChitiet.Columns.PhuThu], "-1"),
				" AND tu_tuc=",
				Utility.sDbnull(newDr[KcbDonthuocChitiet.Columns.TuTuc], "-1")
			}));
			if (array.Length <= 0)
			{
				this.m_dtDonthuocChitiet_View.ImportRow(newDr);
			}
			else
			{
				array[0][KcbDonthuocChitiet.Columns.SoLuong] = Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong], 0) + newQuantity;
				array[0][KcbDonthuocChitiet.Columns.SluongMua] = Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.SluongMua], 0) + newQuantity;
				array[0]["TT_KHONG_PHUTHU"] = Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.DonGia]);
				array[0]["TT"] = Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.DonGia]) + Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu]));
				array[0]["TT_BHYT"] = Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BhytChitra]);
				array[0]["TT_BN"] = Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BnhanChitra], 0) + Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu], 0));
				array[0]["TT_PHUTHU"] = Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu], 0);
				array[0]["TT_BN_KHONG_PHUTHU"] = Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BnhanChitra], 0);
				array[0][KcbDonthuocChitiet.Columns.SttIn] = Math.Min(Utility.Int32Dbnull(newDr[KcbDonthuocChitiet.Columns.SttIn], 0), Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SttIn], 0));
				this.m_dtDonthuocChitiet_View.AcceptChanges();
			}
		}

		// Token: 0x06001902 RID: 6402 RVA: 0x00312398 File Offset: 0x00310598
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

		// Token: 0x06001903 RID: 6403 RVA: 0x00312688 File Offset: 0x00310888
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

		// Token: 0x06001904 RID: 6404 RVA: 0x003126F4 File Offset: 0x003108F4
		private void LaydanhsachBSKedon()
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
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001905 RID: 6405 RVA: 0x00312794 File Offset: 0x00310994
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

		// Token: 0x06001906 RID: 6406 RVA: 0x003127D8 File Offset: 0x003109D8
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

		// Token: 0x06001907 RID: 6407 RVA: 0x003128BB File Offset: 0x00310ABB
		private void cboA4_SelectedIndexChanged(object sender, EventArgs e)
		{
			PropertyLib._MayInProperties.CoGiayInDonthuoc = ((this.cboA4.SelectedIndex == 0) ? Papersize.A4 : Papersize.A5);
			PropertyLib.SaveProperty(PropertyLib._MayInProperties);
		}

		// Token: 0x06001908 RID: 6408 RVA: 0x003128E6 File Offset: 0x00310AE6
		private void cboLaserPrinters_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.SaveDefaultPrinter();
		}

		// Token: 0x06001909 RID: 6409 RVA: 0x003128F0 File Offset: 0x00310AF0
		private void cboPrintPreview_SelectedIndexChanged(object sender, EventArgs e)
		{
			PropertyLib._MayInProperties.PreviewInDonthuoc = (this.cboPrintPreview.SelectedIndex == 0);
			PropertyLib.SaveProperty(PropertyLib._MayInProperties);
		}

		// Token: 0x0600190A RID: 6410 RVA: 0x00312918 File Offset: 0x00310B18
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
					if (num > 0 && this.cboStock.Items.Count > 0)
					{
						byte? dungTuyen = this.objLuotkham.DungTuyen;
						int? num2 = (dungTuyen != null) ? new int?((int)dungTuyen.GetValueOrDefault()) : null;
						if (num2 != null)
						{
							this.m_dtDanhmucthuoc = this._kedonthuoc.LayThuoctrongkhokedon(num, this.KIEU_THUOC_VT, Utility.sDbnull(this.objLuotkham.MaDoituongKcb, "DV"), Utility.Int32Dbnull(this.objLuotkham.DungTuyen.Value, 0), this.noitru, globalVariables.MA_KHOA_THIEN);
						}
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

		// Token: 0x0600190B RID: 6411 RVA: 0x00312B54 File Offset: 0x00310D54
		private void ChiDanThuoc()
		{
			string containGuide = this.GetContainGuide();
			this.txtChiDanDungThuoc.Text = containGuide;
		}

		// Token: 0x0600190C RID: 6412 RVA: 0x00312B76 File Offset: 0x00310D76
		private void chkAskbeforeDeletedrug_CheckedChanged(object sender, EventArgs e)
		{
			PropertyLib._ThamKhamProperties.Hoitruockhixoathuoc = this.chkAskbeforeDeletedrug.Checked;
			PropertyLib.SaveProperty(PropertyLib._ThamKhamProperties);
		}

		// Token: 0x0600190D RID: 6413 RVA: 0x00312B9C File Offset: 0x00310D9C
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

		// Token: 0x0600190E RID: 6414 RVA: 0x00312C80 File Offset: 0x00310E80
		private void chkNgayTaiKham_CheckedChanged(object sender, EventArgs e)
		{
			this.dtNgayKhamLai.Enabled = this.chkNgayTaiKham.Checked;
		}

		// Token: 0x0600190F RID: 6415 RVA: 0x00312C9C File Offset: 0x00310E9C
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

		// Token: 0x06001910 RID: 6416 RVA: 0x00312CFC File Offset: 0x00310EFC
		private void ClearControl()
		{
			foreach (object obj in this.grpkedon.Controls)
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
				this.txtSoluong.Text = "";
				this.txtDrugID.Clear();
				this.txtChiDanDungThuoc.Clear();
			}
			this.txtDrugID.Clear();
			this.ModifyButton();
		}

		// Token: 0x06001911 RID: 6417 RVA: 0x00312DD8 File Offset: 0x00310FD8
		private void cmdAddDetail_Click(object sender, EventArgs e)
		{
			try
			{
				this.cmdAddDetail.Enabled = false;
				if (Utility.Int32Dbnull(this.txtBacsi.MyID, -1) <= 0)
				{
					Utility.SetMsg(this.lblMsg, "Bạn cần chọn bác sĩ chỉ định trước khi thực hiện kê đơn thuốc", true);
					this.txtBacsi.Focus();
				}
				else
				{
					if (this.objPhieudieutriNoitru != null)
					{
						if (this.objPhieudieutriNoitru.NgayDieutri != null && this.dtpCreatedDate.Value.Date > this.objPhieudieutriNoitru.NgayDieutri.Value.Date)
						{
							Utility.ShowMsg("Ngày kê đơn phải <= " + this.objPhieudieutriNoitru.NgayDieutri.Value.ToString("dd/MM/yyyy"));
							return;
						}
					}
					if (Utility.Int32Dbnull(this.txtDrugID.Text, -1) > 0 && !(Utility.sDbnull(this.txtDrug_Name.Text, "") == ""))
					{
						this.AddPreDetail();
						this.Manual = true;
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
			finally
			{
				Thread.Sleep(150);
				this.cmdAddDetail.Enabled = true;
			}
		}

		// Token: 0x06001912 RID: 6418 RVA: 0x00312F98 File Offset: 0x00311198
		private void cmdCauHinh_Click(object sender, EventArgs e)
		{
			new frm_Properties(PropertyLib._ThamKhamProperties).ShowDialog();
			this.CauHinh();
		}

		// Token: 0x06001913 RID: 6419 RVA: 0x00312FB4 File Offset: 0x003111B4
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
					foreach (GridEXRow gridEXRow in this.grdPresDetail.GetCheckedRows())
					{
						List<int> idChitiet = this.GetIdChitiet(Utility.Int32Dbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.IdThuoc].Value, -1), Utility.DecimaltoDbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.DonGia].Value, -1), ref text);
						DataTable dataTable = SPs.SpKcbKiemtraThanhtoanChitietDonthuoc(string.Join<int>(",", idChitiet.ToArray())).GetDataSet().Tables[0];
						if (dataTable != null && dataTable.Rows.Count > 0)
						{
							this.setMsg(this.lblMsg, "Hệ thống phát hiện một số chi tiết đơn thuốc bạn chọn xóa đã được thanh toán nên bạn không thể xóa. Đề nghị kiểm tra lại", true);
							this.grdPresDetail.Focus();
						}
					}
					if (!PropertyLib._ThamKhamProperties.Hoitruockhixoathuoc || Utility.AcceptQuestion("Bạn Có muốn xóa các " + ((this.KIEU_THUOC_VT == "THUOC") ? "thuốc" : "vật tư") + " đang chọn hay không?", "thông báo xóa", true))
					{
						foreach (GridEXRow gridEXRow in this.grdPresDetail.GetCheckedRows())
						{
							List<int> idChitiet = this.GetIdChitiet(Utility.Int32Dbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.IdThuoc].Value, -1), Utility.DecimaltoDbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.DonGia].Value, -1), ref text);
							int num = Utility.Int32Dbnull(gridEXRow.Cells[KcbDonthuocChitiet.Columns.IdChitietdonthuoc].Value, -1);
							if (num > 0)
							{
								this._kedonthuoc.XoaChitietDonthuoc(num);
							}
							gridEXRow.Delete();
							this.grdPresDetail.UpdateData();
							this.deletefromDatatable(idChitiet);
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

		// Token: 0x06001914 RID: 6420 RVA: 0x003132FC File Offset: 0x003114FC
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

		// Token: 0x06001915 RID: 6421 RVA: 0x00313340 File Offset: 0x00311540
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001916 RID: 6422 RVA: 0x0031334A File Offset: 0x0031154A
		private void cmdPrintPres_Click(object sender, EventArgs e)
		{
			this.PrintPres(Utility.Int32Dbnull(this.txtPres_ID.Text), "ĐƠN THUỐC");
		}

		// Token: 0x06001917 RID: 6423 RVA: 0x0031336C File Offset: 0x0031156C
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
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
			finally
			{
				this.cmdSavePres.Enabled = true;
				this.Manual = false;
				this.hasChanged = false;
				base.Close();
			}
		}

		// Token: 0x06001918 RID: 6424 RVA: 0x00313544 File Offset: 0x00311744
		private void cmdUpdateChiDan_Click(object sender, EventArgs e)
		{
			this.UpdateChiDanThem();
		}

		// Token: 0x06001919 RID: 6425 RVA: 0x00313550 File Offset: 0x00311750
		private void Create_ChandoanKetluan()
		{
			if (Utility.DoTrim(this.txtTenBenhChinh.Text) != "" || this.grd_ICD.GetDataRows().Length > 0 || Utility.DoTrim(this.txtChanDoan.Text) != "")
			{
				SqlQuery sqlQuery = new Select().From(KcbChandoanKetluan.Schema).Where(KcbChandoanKetluan.Columns.IdKham).IsEqualTo(Utility.Int64Dbnull(this.id_kham));
				if (this.KcbChandoanKetluan == null || sqlQuery.GetRecordCount() <= 0)
				{
					this.KcbChandoanKetluan = new KcbChandoanKetluan();
				}
				this.KcbChandoanKetluan.IdKham = (long)this.id_kham;
				this.KcbChandoanKetluan.MaLuotkham = this.objLuotkham.MaLuotkham;
				this.KcbChandoanKetluan.IdBenhnhan = this.objLuotkham.IdBenhnhan;
				this.KcbChandoanKetluan.MotaBenhchinh = Utility.sDbnull(this.txtTenBenhChinh.Text);
				this.KcbChandoanKetluan.MabenhChinh = Utility.sDbnull(this.txtMaBenhChinh.Text, "");
				if (Utility.Int16Dbnull(this.txtBacsi.MyID, -1) > 0)
				{
					this.KcbChandoanKetluan.IdBacsikham = Utility.Int16Dbnull(this.txtBacsi.MyID, -1);
				}
				else
				{
					this.KcbChandoanKetluan.IdBacsikham = globalVariables.gv_intIDNhanvien;
				}
				this.KcbChandoanKetluan.MabenhPhu = Utility.sDbnull(this.GetDanhsachBenhphu(), "");
				if (this.KcbChandoanKetluan.IsNew)
				{
					this.KcbChandoanKetluan.NgayTao = this.dtpCreatedDate.Value;
					this.KcbChandoanKetluan.NguoiTao = globalVariables.UserName;
					this.KcbChandoanKetluan.IpMaytao = globalVariables.gv_strIPAddress;
					this.KcbChandoanKetluan.TenMaytao = globalVariables.gv_strComputerName;
				}
				else
				{
					this.KcbChandoanKetluan.NgaySua = new DateTime?(this.dtpCreatedDate.Value);
					this.KcbChandoanKetluan.NguoiSua = globalVariables.UserName;
					this.KcbChandoanKetluan.IpMaysua = globalVariables.gv_strIPAddress;
					this.KcbChandoanKetluan.TenMaysua = globalVariables.gv_strComputerName;
				}
				this.KcbChandoanKetluan.NgayChandoan = this.dtpCreatedDate.Value;
				this.KcbChandoanKetluan.IdBacsikham = globalVariables.gv_intIDNhanvien;
				this.KcbChandoanKetluan.Chandoan = Utility.ReplaceString(this.txtChanDoan.Text);
				this.KcbChandoanKetluan.Noitru = (byte)this.noitru;
			}
		}

		// Token: 0x0600191A RID: 6426 RVA: 0x0031380C File Offset: 0x00311A0C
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
						int value2 = 0;
						DataTable dataTable = SPs.SpKcbLaydulieuChitietDonthuoc(new long?(Utility.Int64Dbnull(dataRowView[KcbDonthuocChitiet.Columns.IdChitietdonthuoc], -1))).GetDataSet().Tables[0];
						if (dataTable != null && dataTable.Rows.Count > 0)
						{
							value2 = Utility.Int32Dbnull(dataTable.Rows[0]["So_Luong"], 0);
						}
						num2 += value2;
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
							num3 = Utility.DecimaltoDbnull(dataRowView[KcbDonthuocChitiet.Columns.DonGia], 0) * (Utility.DecimaltoDbnull(this.objLuotkham.PtramBhytGoc, 0) / 100m) * (this._bhytPtramTraituyennoitru / 100m);
						}
						decimal value3 = Utility.DecimaltoDbnull(dataRowView[KcbDonthuocChitiet.Columns.DonGia], 0) - num3;
						array[num].BhytChitra = new decimal?(num3);
						array[num].BnhanChitra = new decimal?(value3);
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

		// Token: 0x0600191B RID: 6427 RVA: 0x00314168 File Offset: 0x00312368
		private KcbDonthuoc TaoDonthuoc()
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
			kcbDonthuoc.IdLichsuDoituongKcb = this.objLuotkham.IdLichsuDoituongKcb;
			kcbDonthuoc.MatheBhyt = this.objLuotkham.MatheBhyt;
			kcbDonthuoc.NgayKedon = this.dtpCreatedDate.Value;
			kcbDonthuoc.MaDoituongKcb = this.MaDoiTuong;
			kcbDonthuoc.TenDonthuoc = THU_VIEN_CHUNG.TaoTenDonthuoc(this.objLuotkham.MaLuotkham, Utility.Int32Dbnull(this.objLuotkham.IdBenhnhan, -1));
			DataTable dataTable = SPs.SpKcbLaydoituongDangkyKCB(new long?((long)this.id_kham)).GetDataSet().Tables[0];
			if (dataTable != null && dataTable.Rows.Count > 0)
			{
				kcbDonthuoc.IdKhoadieutri = new int?((int)Utility.Int16Dbnull(dataTable.Rows[0]["id_khoakcb"]));
				kcbDonthuoc.IdPhongkham = new short?(Utility.Int16Dbnull(dataTable.Rows[0]["id_phongkham"]));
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
			kcbDonthuoc.KieuDonthuoc = new byte?(this.chkAdditional.Checked ? 1 : 0);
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

		// Token: 0x0600191C RID: 6428 RVA: 0x003145B0 File Offset: 0x003127B0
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
						" AND ",
						KcbDonthuocChitiet.Columns.DonGia,
						"=",
						Utility.sDbnull(dataRow[KcbDonthuocChitiet.Columns.DonGia], "-1"),
						" AND ",
						KcbDonthuocChitiet.Columns.TuTuc,
						"=",
						Utility.sDbnull(dataRow[KcbDonthuocChitiet.Columns.TuTuc], "-1")
					}));
					if (array.Length <= 0)
					{
						dataRow["TT_KHONG_PHUTHU"] = Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.DonGia]);
						dataRow["TT"] = Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.DonGia]) + Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.PhuThu]));
						dataRow["TT_BHYT"] = Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.BhytChitra]);
						dataRow["TT_BN"] = Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.BnhanChitra], 0) + Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.PhuThu], 0));
						dataRow["TT_PHUTHU"] = Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.PhuThu], 0);
						dataRow["TT_BN_KHONG_PHUTHU"] = Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.BnhanChitra], 0);
						this.m_dtDonthuocChitiet_View.ImportRow(dataRow);
					}
					else
					{
						array[0][KcbDonthuocChitiet.Columns.SoLuong] = Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong], 0) + Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.SoLuong], 0);
						array[0]["TT_KHONG_PHUTHU"] = Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.DonGia]);
						array[0]["TT"] = Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.DonGia]) + Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu]));
						array[0]["TT_BHYT"] = Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BhytChitra]);
						array[0]["TT_BN"] = Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BnhanChitra], 0) + Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu], 0));
						array[0]["TT_PHUTHU"] = Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu], 0);
						array[0]["TT_BN_KHONG_PHUTHU"] = Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BnhanChitra], 0);
						array[0][KcbDonthuocChitiet.Columns.SttIn] = Math.Min(Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.SttIn], 0), Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SttIn], 0));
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

		// Token: 0x0600191D RID: 6429 RVA: 0x00314B6C File Offset: 0x00312D6C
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

		// Token: 0x0600191E RID: 6430 RVA: 0x00314C90 File Offset: 0x00312E90
		private void deletefromDatatable(List<int> lstDeleteId, int lastdetailid, decimal soluong)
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
					if (soluong <= 0m)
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

		// Token: 0x0600191F RID: 6431 RVA: 0x00314E10 File Offset: 0x00313010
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
				DataRow[] array = this.DtIcd.Select(filterExpression);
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

		// Token: 0x06001920 RID: 6432 RVA: 0x00315284 File Offset: 0x00313484
		private void frm_KCB_KE_DONTHUOC_FormClosing(object sender, FormClosingEventArgs e)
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

		// Token: 0x06001921 RID: 6433 RVA: 0x0031539C File Offset: 0x0031359C
		private void frm_KCB_KE_DONTHUOC_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.Control && e.KeyCode == Keys.F11)
			{
				Utility.ShowMsg(base.ActiveControl.Name);
			}
			if (e.KeyCode == Keys.F4 || (e.Control && e.KeyCode == Keys.P))
			{
				this.cmdPrintPres_Click(this.cmdPrintPres, new EventArgs());
			}
			if (e.KeyCode == Keys.F2)
			{
				this.txtDonThuocMau.Focus();
				this.txtDonThuocMau.Clear();
			}
			if (e.KeyCode == Keys.A && e.Control)
			{
				this.cmdAddDetail_Click(this.cmdAddDetail, new EventArgs());
			}
			if (e.KeyCode == Keys.S && e.Control)
			{
				this.cmdSavePres_Click(this.cmdSavePres, new EventArgs());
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
					if (this.uiTabPage1.ActiveControl != null && this.uiTabPage1.ActiveControl.Name == this.splitContainer2.Name)
					{
						return;
					}
					if (this.uiTabPage1.ActiveControl != null && this.uiTabPage1.ActiveControl.Name == this.splitContainer4.Name && Utility.DecimaltoDbnull(this.txtSoluong.Text, 0) > 0m)
					{
						if (!this._autoFill)
						{
							if (globalVariables.gv_intChophepChinhgiathuocKhiKedon == 0)
							{
								if (Utility.DecimaltoDbnull(this.txtSoLuongDung.Text, 0) > 0m)
								{
									SendKeys.Send("{TAB}");
								}
								else
								{
									this.txtSoLuongDung.Focus();
									this.txtSoLuongDung.SelectAll();
								}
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
		}

		// Token: 0x06001922 RID: 6434 RVA: 0x003156A8 File Offset: 0x003138A8
		private void frm_KCB_KE_DONTHUOC_Load(object sender, EventArgs e)
		{
			try
			{
				this.chkAdditional.Checked = this.forced2Add;
				this.chkAdditional.Visible = (!this.forced2Add && this.objLuotkham.TrangthaiNoitru > 0);
				this.txtptramdauthe.Visible = (this.objLuotkham.IdLoaidoituongKcb == 0);
				this.lblphantramdauthe.Visible = (this.objLuotkham.IdLoaidoituongKcb == 0);
				this.pnlChandoanNgoaitru.Visible = (this.objLuotkham.TrangthaiNoitru <= 0);
				this.m_dtqheCamchidinhChungphieu = globalVariables.gv_dtDmucQheCamCLSChungPhieu;
				this._bhytPtramTraituyennoitru = Utility.DecimaltoDbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_PTRAM_TRAITUYENNOITRU", "0", false), 0m);
				this.m_intKieudonthuoc = ((this.KIEU_THUOC_VT == "THUOC") ? 2 : 1);
				this.txtCachDung.LOAI_DANHMUC = ((this.KIEU_THUOC_VT == "THUOC") ? "CDDT" : "CHIDAN_KEVATTU");
				this.AutoloadSaveAndPrintConfig();
				this.LaydanhsachBSKedon();
				this.LaydanhsachKhotheoBs();
				this.LaydanhsachMayin();
				this.txtCachDung.Init();
				this.GetData();
				this.GetDataPresDetail();
				this.txtChanDoan.Init();
				this.LoadBenh();
				if (THU_VIEN_CHUNG.Laygiatrithamsohethong("THAMKHAM_SUDUNG_DONTHUOCMAU", "0", false) == "1")
				{
					this.txtDonThuocMau.Visible = (this.lbldonthuocmau.Visible = true);
					this.LoadDonThuocMau();
				}
				else
				{
					this.txtDonThuocMau.Visible = (this.lbldonthuocmau.Visible = false);
					this.prgBar.Visible = false;
				}
				this.mnuThuoctutuc.Visible = (THU_VIEN_CHUNG.IsBaoHiem(this.objLuotkham.IdLoaidoituongKcb) && THU_VIEN_CHUNG.Laygiatrithamsohethong_off("KCB_THAMKHAM_KEDON_TUTUC", "0", false) == "1");
				this.chkTutuc.Visible = (THU_VIEN_CHUNG.IsBaoHiem(this.objLuotkham.IdLoaidoituongKcb) && THU_VIEN_CHUNG.Laygiatrithamsohethong_off("KCB_THAMKHAM_KEDON_TUTUC", "0", false) == "1");
				if (!this.chkTutuc.Visible)
				{
					this.chkTutuc.Checked = false;
				}
				this.MaDoiTuong = this.objLuotkham.MaDoituongKcb;
				SqlQuery sqlQuery;
				if (this.objLuotkham.Noitru == 0)
				{
					sqlQuery = new Select().From(KcbChandoanKetluan.Schema).Where(KcbChandoanKetluan.Columns.IdKham).IsEqualTo(this.objRegExam.IdKham);
				}
				else
				{
					sqlQuery = new Select().From(KcbChandoanKetluan.Schema).Where(KcbChandoanKetluan.Columns.IdPhieudieutri).IsEqualTo(this.objPhieudieutriNoitru.IdPhieudieutri);
				}
				if (this.KcbChandoanKetluan == null || sqlQuery.GetRecordCount() <= 0)
				{
					this.KcbChandoanKetluan = new KcbChandoanKetluan();
					this.KcbChandoanKetluan.IsNew = true;
				}
				else
				{
					this.KcbChandoanKetluan.IsNew = false;
					this.KcbChandoanKetluan.MarkOld();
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
					GridEXColumn column = this.grdPresDetail.RootTable.Columns["ten_loaithuoc"];
					GridEXGroup group = new GridEXGroup(column)
					{
						GroupPrefix = "Loại " + ((this.KIEU_THUOC_VT == "THUOC") ? "Thuốc" : "Vật tư") + ": "
					};
					this.grdPresDetail.RootTable.Groups.Add(group);
				}
				this.txtdrug.Focus();
				this.txtdrug.Select();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06001923 RID: 6435 RVA: 0x00315D24 File Offset: 0x00313F24
		private void txtDonThuocMau__OnEnterMe()
		{
			this.txtDrug_Name.Clear();
			this.AddDetailBySelectGroup();
		}

		// Token: 0x06001924 RID: 6436 RVA: 0x00315D3C File Offset: 0x00313F3C
		private void AddDetailBySelectGroup()
		{
			if (Utility.Int32Dbnull(this.txtDonThuocMau.MyID, -1) > 0)
			{
				DataTable dataTable = this._kedonthuoc.DmucLaychitietDonThuocMau(Utility.Int32Dbnull(this.txtDonThuocMau.MyID, -1));
				if (dataTable.Rows.Count > 0)
				{
					this.prgBar.BringToFront();
					Utility.ResetProgressBar(this.prgBar, dataTable.Rows.Count, true);
					foreach (DataRow dataRow in dataTable.AsEnumerable())
					{
						int num = Utility.Int32Dbnull(dataRow["id_thuoc"]);
						DataRow[] source = this.m_dtDanhmucthuoc.Select("id_thuoc = " + num + " ");
						if (source.Any<DataRow>())
						{
							DataTable source2 = source.Take(1).CopyToDataTable<DataRow>();
							foreach (DataRow dataRow2 in source2.AsEnumerable())
							{
								this._allowDrugChanged = false;
								this.txtDrugID.Text = num.ToString();
								this.txtPrice.Text = dataRow2["GIA_BAN"].ToString();
								this.txtSurcharge.Text = dataRow2["PHU_THU"].ToString();
								this.txtDrug_Name.Text = dataRow[DmucThuoc.Columns.TenThuoc].ToString();
								this.txtDonViTinh.Text = dataRow[DmucDonthuocmauChitiet.Columns.DonviTinh].ToString();
								this.txtSoluong.Text = dataRow[DmucDonthuocmauChitiet.Columns.SoLuong].ToString();
								this.txtSoLuongDung.Text = dataRow[DmucDonthuocmauChitiet.Columns.SoluongDung].ToString();
								this.txtSolan.Text = dataRow[DmucDonthuocmauChitiet.Columns.SolanDung].ToString();
								this.txtCachDung.Text = dataRow[DmucDonthuocmauChitiet.Columns.CachDung].ToString();
							}
							this.cmdAddDetail_Click(this.cmdAddDetail, new EventArgs());
							Thread.Sleep(250);
						}
						else
						{
							Utility.ShowMsg("Thuốc không có trong kho để kê đơn");
						}
						UIAction.SetValue4Prg(this.prgBar, 1);
						Application.DoEvents();
					}
				}
			}
			this.ClearControl();
			this.prgBar.SendToBack();
			this.prgBar.Visible = false;
		}

		// Token: 0x06001925 RID: 6437 RVA: 0x00316040 File Offset: 0x00314240
		private void LoadDonThuocMau()
		{
			DataTable dataTable = new Select().From(DmucDonthuocmau.Schema).ExecuteDataSet().Tables[0];
			this.txtDonThuocMau.Init(dataTable, new List<string>
			{
				DmucDonthuocmau.Columns.Id,
				DmucDonthuocmau.Columns.MaDonthuoc,
				DmucDonthuocmau.Columns.TenDonthuoc
			});
		}

		// Token: 0x06001926 RID: 6438 RVA: 0x003160A8 File Offset: 0x003142A8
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

		// Token: 0x06001927 RID: 6439 RVA: 0x003162AC File Offset: 0x003144AC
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
						string value = this.lstChangeData[key];
						if (this.isChanged(value))
						{
							decimal num = CommonLoadDuoc.SoLuongTonTrongKho(-1L, Utility.Int32Dbnull(dataRow[KcbDonthuocChitiet.Columns.IdKho], -1), (int)Utility.Int16Dbnull(dataRow[KcbDonthuocChitiet.Columns.IdThuoc], -1), key, new int?(Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KIEMTRATHUOC_CHOXACNHAN", "1", false), 1)), Utility.ByteDbnull(this.objLuotkham.Noitru, 0));
							if (this.em_Action == action.Update)
							{
								int value2 = 0;
								DataTable dataTable = SPs.SpKcbLaydulieuChitietDonthuoc(new long?(Utility.Int64Dbnull(dataRow[KcbDonthuocChitiet.Columns.IdChitietdonthuoc], -1))).GetDataSet().Tables[0];
								if (dataTable != null && dataTable.Rows.Count > 0)
								{
									value2 = Utility.Int32Dbnull(dataTable.Rows[0]["So_Luong"], 0);
								}
								num += value2;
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
									Utility.sDbnull(dataRow[DmucThuoc.Columns.TenThuoc], ""),
									Utility.Int32Dbnull(dataRow[KcbDonthuocChitiet.Columns.SoLuong], 0).ToString(),
									Utility.sDbnull(dataRow[TDmucKho.Columns.TenKho], ""),
									num.ToString()
								}));
								this._temp = ActionResult.NotEnoughDrugInStock;
								return null;
							}
							this.hasChanged = true;
							list.Add(this.GetNewItem(dataRow));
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

		// Token: 0x06001928 RID: 6440 RVA: 0x00316654 File Offset: 0x00314854
		private string GetContainGuide()
		{
			string result;
			try
			{
				string text = "";
				if (!string.IsNullOrEmpty(this.txtSoLuongDung.Text))
				{
					text = "Mỗi ngày dùng " + this.txtSoLuongDung.Text.Trim() + " " + this.txtDonViDung.Text;
				}
				if (!string.IsNullOrEmpty(this.txtSolan.Text))
				{
					text = text + " chia làm  " + this.txtSolan.Text + " lần";
				}
				text = text + " " + this.txtCachDung.Text;
				result = Utility.ReplaceString(text);
			}
			catch (Exception ex)
			{
				result = ex.ToString();
			}
			return result;
		}

		// Token: 0x06001929 RID: 6441 RVA: 0x00316720 File Offset: 0x00314920
		private string GetDanhsachBenhphu()
		{
			StringBuilder stringBuilder = new StringBuilder("");
			string result;
			try
			{
				int num = 0;
				if (this.DtIcd.Rows.Count > 0)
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

		// Token: 0x0600192A RID: 6442 RVA: 0x0031681C File Offset: 0x00314A1C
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
					this.chkTutuc.Visible = (THU_VIEN_CHUNG.IsBaoHiem(dmucDoituongkcb.IdLoaidoituongKcb) && THU_VIEN_CHUNG.Laygiatrithamsohethong_off("KCB_THAMKHAM_KEDON_TUTUC", "0", false) == "1");
					this.chkTutuc.Checked = false;
					this.mnuThuoctutuc.Visible = (THU_VIEN_CHUNG.IsBaoHiem(dmucDoituongkcb.IdLoaidoituongKcb) && THU_VIEN_CHUNG.Laygiatrithamsohethong_off("KCB_THAMKHAM_KEDON_TUTUC", "0", false) == "1");
				}
			}
		}

		// Token: 0x0600192B RID: 6443 RVA: 0x003169EC File Offset: 0x00314BEC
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
				if (this.objPhieudieutriNoitru.NgayDieutri != null)
				{
					this.dtpCreatedDate.Value = new DateTime(this.objPhieudieutriNoitru.NgayDieutri.Value.Year, this.objPhieudieutriNoitru.NgayDieutri.Value.Month, this.objPhieudieutriNoitru.NgayDieutri.Value.Day, Utility.Int32Dbnull(this.objPhieudieutriNoitru.GioDieutri.Substring(0, 2), 12), Utility.Int32Dbnull(this.objPhieudieutriNoitru.GioDieutri.Substring(3, 2), 0), Utility.Int32Dbnull(this.objPhieudieutriNoitru.GioDieutri.Substring(6, 2), 0));
				}
			}
			else
			{
				this.dtpCreatedDate.Value = globalVariables.SysDate;
			}
			this.m_dtDonthuocChitiet = this._kedonthuoc.Laythongtinchitietdonthuoc(this.IdDonthuoc);
			this.CreateViewTable();
			if (!this.m_dtDonthuocChitiet.Columns.Contains("CHON"))
			{
				this.m_dtDonthuocChitiet.Columns.Add("CHON", typeof(int));
			}
			this.UpdateDataWhenChanged();
		}

		// Token: 0x0600192C RID: 6444 RVA: 0x00316C80 File Offset: 0x00314E80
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

		// Token: 0x0600192D RID: 6445 RVA: 0x00316D74 File Offset: 0x00314F74
		private void getInfor(int id_thuoc, ref string tenthuoc, ref string ten_donvitinh, ref string hoatchat, ref string DonviTinh, ref string ChidanThem, ref string MotaThem, ref string CachDung, ref string SoluongDung, ref string SolanDung)
		{
			try
			{
				DataRow[] array = this.m_dtDonthuocChitiet.Select("id_thuoc=" + id_thuoc);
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

		// Token: 0x0600192E RID: 6446 RVA: 0x00316EDC File Offset: 0x003150DC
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

		// Token: 0x0600192F RID: 6447 RVA: 0x00316F44 File Offset: 0x00315144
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
				SoLo = Utility.sDbnull(drv[KcbDonthuocChitiet.Columns.SoLo], ""),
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
				SoLuong = Utility.DecimaltoDbnull(drv[KcbDonthuocChitiet.Columns.SoLuong], 0),
				DonGia = Utility.DecimaltoDbnull(drv[KcbDonthuocChitiet.Columns.DonGia], 0),
				PhuThu = new decimal?(Utility.DecimaltoDbnull(drv[KcbDonthuocChitiet.Columns.PhuThu], 0)),
				PhuthuDungtuyen = new decimal?(Utility.DecimaltoDbnull(drv[KcbDonthuocChitiet.Columns.PhuthuDungtuyen], 0)),
				PhuthuTraituyen = new decimal?(Utility.DecimaltoDbnull(drv[KcbDonthuocChitiet.Columns.PhuthuTraituyen], 0)),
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
				IpMaytao = globalVariables.gv_strIPAddress,
				TenMaytao = globalVariables.gv_strComputerName,
				IpMaysua = globalVariables.gv_strIPAddress,
				TenMaysua = globalVariables.gv_strComputerName
			};
		}

		// Token: 0x06001930 RID: 6448 RVA: 0x003174F0 File Offset: 0x003156F0
		private void LaydanhsachKhotheoBs()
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
				DataRow[] source = this.dtStockList.Select("chophep_kedon = 1");
				if (source.Any<DataRow>())
				{
					this.dtStockList = source.CopyToDataTable<DataRow>();
				}
				DataBinding.BindDataCombobox(this.cboStock, this.dtStockList, TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho);
				this.cboStock.SelectedIndex = Utility.GetSelectedIndex(this.cboStock, PropertyLib._ThamKhamProperties.IDKho.ToString());
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình lấy thông tin combobox");
			}
		}

		// Token: 0x06001931 RID: 6449 RVA: 0x003176A0 File Offset: 0x003158A0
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

		// Token: 0x06001932 RID: 6450 RVA: 0x00317704 File Offset: 0x00315904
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

		// Token: 0x06001933 RID: 6451 RVA: 0x00317758 File Offset: 0x00315958
		private void grdPresDetail_CellEdited(object sender, ColumnActionEventArgs e)
		{
			this.CreateViewTable();
		}

		// Token: 0x06001934 RID: 6452 RVA: 0x00317762 File Offset: 0x00315962
		private void grdPresDetail_CellUpdated(object sender, ColumnActionEventArgs e)
		{
		}

		// Token: 0x06001935 RID: 6453 RVA: 0x00317768 File Offset: 0x00315968
		private void grdPresDetail_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Delete)
			{
				this.mnuDelele_Click(this.mnuDelele, new EventArgs());
			}
		}

		// Token: 0x06001936 RID: 6454 RVA: 0x0031779B File Offset: 0x0031599B
		private void grdPresDetail_SelectionChanged(object sender, EventArgs e)
		{
			this.ModifyButton();
		}

		// Token: 0x06001937 RID: 6455 RVA: 0x00317820 File Offset: 0x00315A20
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
						this._kedonthuoc.Capnhatchidanchitiet(num, KcbDonthuocChitiet.Columns.SttIn, e.Value.ToString());
					}
					this.grdPresDetail.UpdateData();
					DataRow[] array = this.m_dtDonthuocChitiet.Select(KcbDonthuocChitiet.Columns.IdChitietdonthuoc + "=" + num);
					foreach (DataRow dataRow in array)
					{
						dataRow[KcbDonthuocChitiet.Columns.SttIn] = e.Value;
					}
					array = this.m_dtDonthuocChitiet_View.Select(KcbDonthuocChitiet.Columns.IdChitietdonthuoc + "=" + num);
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
						this._kedonthuoc.Capnhatchidanchitiet(num, KcbDonthuocChitiet.Columns.MotaThem, e.Value.ToString());
					}
					this.grdPresDetail.UpdateData();
					DataRow[] array = this.m_dtDonthuocChitiet.Select(KcbDonthuocChitiet.Columns.IdChitietdonthuoc + "=" + num);
					foreach (DataRow dataRow in array)
					{
						dataRow["mota_them_chitiet"] = e.Value;
					}
					array = this.m_dtDonthuocChitiet_View.Select(KcbDonthuocChitiet.Columns.IdChitietdonthuoc + "=" + num);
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
					int idThuoc = Utility.Int32Dbnull(currentRow.Cells[KcbDonthuocChitiet.Columns.IdThuoc].Value, 0);
					int num2 = Utility.Int32Dbnull(currentRow.Cells[KcbDonthuocChitiet.Columns.IdThuockho].Value, 0);
					decimal donGia = Utility.DecimaltoDbnull(currentRow.Cells[KcbDonthuocChitiet.Columns.DonGia].Value, 0m);
					this.hasChanged = true;
					decimal num3 = Utility.DecimaltoDbnull(e.InitialValue, 0);
					decimal num4 = Utility.DecimaltoDbnull(e.Value, 0);
					if (num4 <= 0m)
					{
						Utility.ShowMsg("Nhập số lượng =0 hoặc để trống tương đương với việc xóa chi tiết thuốc. Bạn nên nháy chuột phải và chọn Xóa để thực hiện điều này");
						e.Value = num3;
						e.Cancel = true;
						this.grdPresDetail.Invalidate();
					}
					else
					{
						decimal d = num4 - num3;
						if (num4 != num3)
						{
							if (num4 > num3)
							{
								this.AddQuantity(idThuoc, num2, num4 - num3);
							}
							else
							{
								if (func == null)
								{
									func = ((DataRow q) => Utility.Int32Dbnull(q[KcbDonthuocChitiet.Columns.IdThuoc], 0) == idThuoc && Utility.DecimaltoDbnull(q[KcbDonthuocChitiet.Columns.DonGia], 0) == donGia);
								}
								DataRow[] array3 = (from q in this.m_dtDonthuocChitiet.Select("1=1").AsEnumerable<DataRow>().Where(func)
								orderby q[KcbDonthuocChitiet.Columns.SttIn] descending
								select q).ToArray<DataRow>();
								decimal num5 = num3 - num4;
								Dictionary<int, decimal> dictionary = new Dictionary<int, decimal>();
								List<int> list = new List<int>();
								int num6 = -1;
								string text = "";
								for (int j = 0; j <= array3.Length - 1; j++)
								{
									if (num5 > 0m)
									{
										decimal num7 = Utility.DecimaltoDbnull(array3[j][KcbDonthuocChitiet.Columns.SoLuong], 0);
										if (num7 >= num5)
										{
											array3[j][KcbDonthuocChitiet.Columns.SoLuong] = num7 - num5;
											array3[j][KcbDonthuocChitiet.Columns.SluongMua] = num7 - num5;
											num5 = num7 - num5;
											dictionary.Add(Utility.Int32Dbnull(array3[j][KcbDonthuocChitiet.Columns.IdChitietdonthuoc]), num5);
											num6 = Utility.Int32Dbnull(array3[j][KcbDonthuocChitiet.Columns.IdChitietdonthuoc]);
											if (num5 <= 0m)
											{
												text = text + Utility.sDbnull(array3[j][KcbDonthuocChitiet.Columns.IdChitietdonthuoc], "-1") + ",";
											}
											break;
										}
										array3[j][KcbDonthuocChitiet.Columns.SoLuong] = 0;
										array3[j][KcbDonthuocChitiet.Columns.SluongMua] = 0;
										text = text + Utility.sDbnull(array3[j][KcbDonthuocChitiet.Columns.IdChitietdonthuoc], "-1") + ",";
										list.Add(Utility.Int32Dbnull(array3[j][KcbDonthuocChitiet.Columns.IdChitietdonthuoc]));
										num5 -= num7;
									}
								}
								this._kedonthuoc.XoaChitietDonthuoc(text, num6, num5);
								this.grdPresDetail.UpdateData();
								this.deletefromDatatable(list, num6, num5);
							}
							decimal num8 = Utility.DecimaltoDbnull(this.m_dtDonthuocChitiet_View.Select(string.Concat(new object[]
							{
								KcbDonthuocChitiet.Columns.IdThuoc,
								"=",
								idThuoc,
								" AND ",
								KcbDonthuocChitiet.Columns.DonGia,
								"=",
								donGia
							}))[0][KcbDonthuocChitiet.Columns.SoLuong], 0);
							if (d > 0m)
							{
								e.Value = num8;
							}
							else
							{
								num8 = Utility.DecimaltoDbnull(e.Value, 0);
								e.Value = e.Value;
							}
							DataRow[] array4 = this.m_dtDonthuocChitiet_View.Select(KcbDonthuocChitiet.Columns.IdThuoc + "=" + idThuoc);
							foreach (DataRow dataRow2 in array4)
							{
								if (dataRow2[KcbDonthuocChitiet.Columns.IdThuoc].ToString() == idThuoc.ToString() && Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.DonGia], 0m) == donGia)
								{
									dataRow2[KcbDonthuocChitiet.Columns.SoLuong] = num8;
								}
								decimal d2 = Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.SoLuong], 0);
								if (d2 > 0m)
								{
									dataRow2["TT_KHONG_PHUTHU"] = d2 * Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.DonGia]);
									dataRow2["TT"] = d2 * (Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.DonGia]) + Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.PhuThu]));
									dataRow2["TT_BHYT"] = d2 * Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.BhytChitra]);
									dataRow2["TT_BN"] = d2 * (Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.BnhanChitra], 0) + Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.PhuThu], 0));
									dataRow2["TT_PHUTHU"] = d2 * Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.PhuThu], 0);
									dataRow2["TT_BN_KHONG_PHUTHU"] = d2 * Utility.DecimaltoDbnull(dataRow2[KcbDonthuocChitiet.Columns.BnhanChitra], 0);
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
			}
			catch
			{
			}
		}

		// Token: 0x06001938 RID: 6456 RVA: 0x00318200 File Offset: 0x00316400
		private void InitEvents()
		{
			base.Load += this.frm_KCB_KE_DONTHUOC_Load;
			base.KeyDown += this.frm_KCB_KE_DONTHUOC_KeyDown;
			base.FormClosing += this.frm_KCB_KE_DONTHUOC_FormClosing;
			this.grdPresDetail.KeyDown += this.grdPresDetail_KeyDown;
			this.grdPresDetail.UpdatingCell += this.grdPresDetail_UpdatingCell;
			this.grdPresDetail.CellEdited += this.grdPresDetail_CellEdited;
			this.grdPresDetail.CellUpdated += this.grdPresDetail_CellUpdated;
			this.grdPresDetail.SelectionChanged += this.grdPresDetail_SelectionChanged;
			this.txtPres_ID.TextChanged += this.txtPres_ID_TextChanged;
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
			this.cmdLuuchidan.Click += this.cmdLuuchidan_Click;
			this.txtDonThuocMau._OnEnterMe += this.txtDonThuocMau__OnEnterMe;
		}

		// Token: 0x06001939 RID: 6457 RVA: 0x00318668 File Offset: 0x00316868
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

		// Token: 0x0600193A RID: 6458 RVA: 0x00318820 File Offset: 0x00316A20
		private void cmdSearchBenhChinh_Click(object sender, EventArgs e)
		{
			this.ShowDiseaseList(this.txtMaBenhphu);
		}

		// Token: 0x0600193B RID: 6459 RVA: 0x00318830 File Offset: 0x00316A30
		private void cmdSearchBenhPhu_Click(object sender, EventArgs e)
		{
			this.ShowDiseaseList(this.txtMaBenhphu);
		}

		// Token: 0x0600193C RID: 6460 RVA: 0x00318840 File Offset: 0x00316A40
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

		// Token: 0x0600193D RID: 6461 RVA: 0x003188C0 File Offset: 0x00316AC0
		private void txtdrug__OnEnterMe()
		{
			if (Utility.Int32Dbnull(this.txtdrug.MyID, -1) > 0)
			{
				this._allowDrugChanged = true;
				this.txtDrugID_TextChanged(this.txtDrugID, new EventArgs());
				this.AutoFill_Chidandungthuoc();
				this.txtSoluong.Focus();
				this.txtSoluong.SelectAll();
			}
		}

		// Token: 0x0600193E RID: 6462 RVA: 0x00318928 File Offset: 0x00316B28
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

		// Token: 0x0600193F RID: 6463 RVA: 0x003189C0 File Offset: 0x00316BC0
		private void ThemDonthuoc()
		{
			try
			{
				Dictionary<long, long> lstPresDetail = new Dictionary<long, long>();
				KcbDonthuocChitiet[] array = this.CreateArrayPresDetail();
				if (array != null)
				{
					this._actionResult = this._kedonthuoc.ThemDonThuoc(this.objLuotkham, this.TaoDonthuoc(), array, this.KcbChandoanKetluan, ref this.IdDonthuoc, ref lstPresDetail);
					ActionResult actionResult = this._actionResult;
					if (actionResult != ActionResult.Error)
					{
						if (actionResult == ActionResult.Success)
						{
							this.UpdateChiDanThem();
							this.txtPres_ID.Text = this.IdDonthuoc.ToString();
							this.em_Action = action.Update;
							this.setMsg(this.lblMsg, "Bạn thực hiện lưu đơn " + ((this.KIEU_THUOC_VT == "THUOC") ? "thuốc" : "vật tư") + " thành công", false);
							this.UpdateDetailId(lstPresDetail);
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

		// Token: 0x06001940 RID: 6464 RVA: 0x00318B4C File Offset: 0x00316D4C
		private void ThemDonthuoc(KcbDonthuocChitiet[] arrPresDetail)
		{
			try
			{
				Dictionary<long, long> lstPresDetail = new Dictionary<long, long>();
				if (arrPresDetail != null)
				{
					this._actionResult = this._kedonthuoc.ThemDonThuoc(this.objLuotkham, this.TaoDonthuoc(), arrPresDetail, this.KcbChandoanKetluan, ref this.IdDonthuoc, ref lstPresDetail);
					ActionResult actionResult = this._actionResult;
					if (actionResult != ActionResult.Error)
					{
						if (actionResult == ActionResult.Success)
						{
							this.UpdateChiDanThem();
							this.txtPres_ID.Text = this.IdDonthuoc.ToString();
							this.em_Action = action.Update;
							this.setMsg(this.lblMsg, "Bạn thực hiện lưu đơn " + ((this.KIEU_THUOC_VT == "THUOC") ? "Thuốc" : "Vật tư") + " thành công", false);
							this.UpdateDetailId(lstPresDetail);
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

		// Token: 0x06001941 RID: 6465 RVA: 0x00318D08 File Offset: 0x00316F08
		private bool InValiMaBenh(string mabenh)
		{
			return (from benh in globalVariables.gv_dtDmucBenh.AsEnumerable()
			where Utility.sDbnull(benh[DmucBenh.Columns.MaBenh]) == Utility.sDbnull(mabenh)
			select benh).Any<DataRow>();
		}

		// Token: 0x06001942 RID: 6466 RVA: 0x00318D48 File Offset: 0x00316F48
		private bool isChanged(string value)
		{
			string[] array = value.Split(new char[]
			{
				'-'
			});
			return array.Length == 2 && Utility.Int32Dbnull(array[0], 0) != Utility.Int32Dbnull(array[1], 0);
		}

		// Token: 0x06001943 RID: 6467 RVA: 0x00318DA0 File Offset: 0x00316FA0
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

		// Token: 0x06001944 RID: 6468 RVA: 0x00318E24 File Offset: 0x00317024
		private void LaydanhsachMayin()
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

		// Token: 0x06001945 RID: 6469 RVA: 0x00318EF4 File Offset: 0x003170F4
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
					string lstIdChitietDonthuoc = "";
					List<int> idChitiet = this.GetIdChitiet(Utility.Int32Dbnull(this.grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.IdThuoc].Value, -1), Utility.DecimaltoDbnull(this.grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.DonGia].Value, -1), ref lstIdChitietDonthuoc);
					DataTable dataTable = SPs.SpKcbKiemtraThanhtoanChitietDonthuoc(string.Join<int>(",", idChitiet.ToArray())).GetDataSet().Tables[0];
					if (dataTable != null && dataTable.Rows.Count > 0)
					{
						this.setMsg(this.lblMsg, "Hệ thống phát hiện một số chi tiết đơn thuốc bạn chọn xóa đã được thanh toán nên bạn không thể xóa. Đề nghị kiểm tra lại", true);
						this.grdPresDetail.Focus();
					}
					else if (!PropertyLib._ThamKhamProperties.Hoitruockhixoathuoc || Utility.AcceptQuestion("Bạn Có muốn xóa các " + ((this.KIEU_THUOC_VT == "THUOC") ? "thuốc" : "vật tư") + " đang chọn hay không?", "thông báo xóa", true))
					{
						this._kedonthuoc.XoaChitietDonthuoc(lstIdChitietDonthuoc);
						THU_VIEN_CHUNG.Log(base.Name, globalVariables.UserName, string.Format("Xóa thuốc có mã là: {0} - đơn thuôc: {3} của bệnh nhân có mã lần khám: {1} và mã bệnh nhân là: {2}", new object[]
						{
							Utility.Int32Dbnull(this.grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.IdThuoc].Value, -1),
							this.objLuotkham.MaLuotkham,
							this.objLuotkham.IdBenhnhan,
							Utility.Int32Dbnull(this.grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.IdDonthuoc].Value, -1)
						}), action.Delete, "UI");
						this.grdPresDetail.CurrentRow.Delete();
						this.grdPresDetail.UpdateData();
						this.deletefromDatatable(idChitiet);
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

		// Token: 0x06001946 RID: 6470 RVA: 0x00319254 File Offset: 0x00317454
		private void mnuThuoctutuc_Click(object sender, EventArgs e)
		{
			this.Updatethuoctutuc();
		}

		// Token: 0x06001947 RID: 6471 RVA: 0x00319260 File Offset: 0x00317460
		private void ModifyButton()
		{
			try
			{
				this.cmdSavePres.Enabled = (this.grdPresDetail.RowCount > 0);
				this.cboStock.Enabled = (this.grdPresDetail.RowCount <= 0);
				this.cmdPrintPres.Enabled = (Utility.isValidGrid(this.grdPresDetail) && PropertyLib._ThamKhamProperties.ChophepIndonthuoc && this.grdPresDetail.RowCount > 0);
				this.cmdDelete.Enabled = Utility.isValidGrid(this.grdPresDetail);
				this.cmdAddDetail.Enabled = (Utility.Int32Dbnull(this.txtDrugID.Text) > 0);
				this.mnuThuoctutuc.Enabled = Utility.isValidGrid(this.grdPresDetail);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001948 RID: 6472 RVA: 0x00319344 File Offset: 0x00317544
		private void PerformAction()
		{
			switch (this.em_Action)
			{
			case action.Insert:
				this.ThemDonthuoc();
				break;
			case action.Update:
				this.CapnhatDonthuoc();
				break;
			}
		}

		// Token: 0x06001949 RID: 6473 RVA: 0x0031937C File Offset: 0x0031757C
		private void PerformAction(KcbDonthuocChitiet[] arrPresDetail)
		{
			this.isSaved = true;
			this.Create_ChandoanKetluan();
			switch (this.em_Action)
			{
			case action.Insert:
				this.ThemDonthuoc(arrPresDetail);
				break;
			case action.Update:
				this.CapnhatDonthuoc(arrPresDetail);
				break;
			}
		}

		// Token: 0x0600194A RID: 6474 RVA: 0x003193C4 File Offset: 0x003175C4
		private void PrintPres(int presID, string forcedTitle)
		{
			DataTable dataTable = this._kedonthuoc.LaythongtinDonthuoc_In(presID);
			THU_VIEN_CHUNG.CreateXML(dataTable, "thamkham_InDonthuocA5.xml");
			Utility.CreateBarcodeData(ref dataTable, presID.ToString());
			dataTable.AcceptChanges();
			Utility.UpdateLogotoDatatable(ref dataTable);
			string text = "A5";
			if (PropertyLib._MayInProperties.CoGiayInDonthuoc == Papersize.A4)
			{
				text = "A4";
			}
			ReportDocument reportDocument = new ReportDocument();
			string pVal = "";
			string path = "";
			string text2 = "";
			string text3 = text;
			if (text3 != null)
			{
				if (text3 == "A5")
				{
					text2 = "thamkham_InDonthuocA5";
					reportDocument = Utility.GetReport("thamkham_InDonthuocA5", ref pVal, ref path);
					goto IL_E1;
				}
				if (text3 == "A4")
				{
					text2 = "thamkham_InDonthuocA4";
					reportDocument = Utility.GetReport("thamkham_InDonthuocA4", ref pVal, ref path);
					goto IL_E1;
				}
			}
			text2 = "thamkham_InDonthuocA5";
			reportDocument = Utility.GetReport("thamkham_InDonthuocA5", ref pVal, ref path);
			IL_E1:
			List<string> list = new List<string>();
			foreach (DataRow dataRow in dataTable.AsEnumerable())
			{
				if (Utility.Int64Dbnull(dataRow[KcbDonthuoc.Columns.IdDonthuoc]) == (long)presID && !list.Contains(Utility.sDbnull(dataRow["tu_tuc"])))
				{
					list.Add(Utility.sDbnull(dataRow["tu_tuc"]));
				}
			}
			foreach (string obj in list)
			{
				int num = Utility.Int32Dbnull(obj);
				text2 = ((num == 0) ? text2 : string.Format("{0}_tutuc", text2));
				DataRow[] source = dataTable.Select(" tu_tuc = " + num + " ");
				if (source.Any<DataRow>())
				{
					DataTable dataSource = source.CopyToDataTable<DataRow>();
					if (reportDocument == null)
					{
						break;
					}
					if (Utility.DoTrim(forcedTitle).Length > 0)
					{
						pVal = forcedTitle;
					}
					Utility.WaitNow(this);
					ReportDocument reportDocument2 = reportDocument;
					frmPrintPreview frmPrintPreview = new frmPrintPreview("IN ĐƠN THUỐC BỆNH NHÂN", reportDocument2, true, true);
					try
					{
						frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
						frmPrintPreview.mv_sReportCode = text2;
						reportDocument2.SetDataSource(dataSource);
						Utility.SetParameterValue(reportDocument2, "ParentBranchName", globalVariables.ParentBranch_Name);
						Utility.SetParameterValue(reportDocument2, "BranchName", globalVariables.Branch_Name);
						Utility.SetParameterValue(reportDocument2, "Address", globalVariables.Branch_Address);
						Utility.SetParameterValue(reportDocument2, "Phone", globalVariables.Branch_Phone);
						Utility.SetParameterValue(reportDocument2, "ReportTitle", pVal);
						Utility.SetParameterValue(reportDocument2, "CurrentDate", Utility.FormatDateTime(globalVariables.SysDate));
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
					catch (Exception ex)
					{
						Utility.DefaultNow(this);
					}
				}
			}
		}

		// Token: 0x0600194B RID: 6475 RVA: 0x003197C8 File Offset: 0x003179C8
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

		// Token: 0x0600194C RID: 6476 RVA: 0x0031982C File Offset: 0x00317A2C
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

		// Token: 0x0600194D RID: 6477 RVA: 0x003199A8 File Offset: 0x00317BA8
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

		// Token: 0x0600194E RID: 6478 RVA: 0x00319A04 File Offset: 0x00317C04
		private void txtCachDung__OnSaveAs()
		{
		}

		// Token: 0x0600194F RID: 6479 RVA: 0x00319A07 File Offset: 0x00317C07
		private void txtCachDung__OnSelectionChanged()
		{
			this.ChiDanThuoc();
		}

		// Token: 0x06001950 RID: 6480 RVA: 0x00319A14 File Offset: 0x00317C14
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

		// Token: 0x06001951 RID: 6481 RVA: 0x00319A77 File Offset: 0x00317C77
		private void txtCachDung_TextChanged(object sender, EventArgs e)
		{
			this.ChiDanThuoc();
		}

		// Token: 0x06001952 RID: 6482 RVA: 0x00319A81 File Offset: 0x00317C81
		private void txtdrug__OnChangedView(bool gridview)
		{
			PropertyLib._AppProperties.GridView = gridview;
			PropertyLib.SaveProperty(PropertyLib._AppProperties);
		}

		// Token: 0x06001953 RID: 6483 RVA: 0x00319A9C File Offset: 0x00317C9C
		private void txtdrug__OnGridSelectionChanged(string ID, int id_thuockho, string _name, string Dongia, string phuthu, int tutuc)
		{
			this.id_thuockho = id_thuockho;
			this._allowDrugChanged = false;
			this.txtDrugID.Text = ID;
			this.txtPrice.Text = Dongia;
			this.txtSurcharge.Text = phuthu;
			this.tu_tuc = tutuc;
		}

		// Token: 0x06001954 RID: 6484 RVA: 0x00319AEC File Offset: 0x00317CEC
		private void AutoFill_Chidandungthuoc()
		{
			try
			{
				this._autoFill = false;
				DmucChidanKedonthuoc dmucChidanKedonthuoc = new Select().From(DmucChidanKedonthuoc.Schema).Where(DmucChidanKedonthuoc.Columns.IdThuoc).IsEqualTo(this.txtDrugID.Text).And(DmucChidanKedonthuoc.Columns.IdBacsi).IsEqualTo(globalVariables.gv_intIDNhanvien).ExecuteSingle<DmucChidanKedonthuoc>();
				if (dmucChidanKedonthuoc != null)
				{
					this._autoFill = true;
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

		// Token: 0x06001955 RID: 6485 RVA: 0x00319BE0 File Offset: 0x00317DE0
		private void txtDrugID_TextChanged(object sender, EventArgs e)
		{
			try
			{
				if (!this._allowDrugChanged)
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
					this.txtDrugID.Text = "";
					this.txtDrug_Name.Text = "";
					this.txtBietduoc.Clear();
					this.txtDonViTinh.Clear();
					this.txtDonViDung.Clear();
					this.txtTinhchat.Text = "0";
					this.txtGioihanke.Text = "";
					this.txtDonvichiaBut.Text = "";
					this.txtMotathem.Clear();
					this.txtSurcharge.Text = "0";
					this.txtPrice.Text = "0";
					this.txtdrugtypeCode.Clear();
					this.txttenloaithuoc.Clear();
					this.cmdAddDetail.Enabled = false;
					return;
				}
				DataRow[] array = this.m_dtDanhmucthuoc.Select(DmucThuoc.Columns.IdThuoc + "=" + this.txtDrugID.Text);
				if (array.Length > 0)
				{
					this.madoituong_gia = array[0]["madoituong_gia"].ToString();
					this.txtTonKho.Text = CommonLoadDuoc.SoLuongTonTrongKho(-1L, Utility.Int32Dbnull(this.cboStock.SelectedValue), Utility.Int32Dbnull(this.txtDrugID.Text, -1), (long)(this.txtdrug.GridView ? this.id_thuockho : this.txtdrug.id_thuockho), new int?(Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KIEMTRATHUOC_CHOXACNHAN", "1", false), 1)), Utility.ByteDbnull(this.objLuotkham.Noitru, 0)).ToString();
					this.txtDonViTinh.Text = array[0]["ten_donvitinh"].ToString();
					this.txtDonViDung.Text = array[0]["ten_donvidung"].ToString();
					this.txtDrug_Name.Text = array[0][DmucThuoc.Columns.TenThuoc].ToString();
					this.txtBietduoc.Text = array[0][DmucThuoc.Columns.HoatChat].ToString();
					this.txtTinhchat.Text = array[0][DmucThuoc.Columns.TinhChat].ToString();
					if (Utility.Int64Dbnull(this.txtTonKho.Text) <= 500L)
					{
						this.txtTonKho.BackColor = Color.OrangeRed;
					}
					else
					{
						this.txtTonKho.BackColor = Color.SteelBlue;
					}
					this.txtGioihanke.Text = Utility.sDbnull(array[0][DmucThuoc.Columns.GioihanKedon], "");
					this.txtMotathem.Text = array[0][DmucThuoc.Columns.MotaThem].ToString();
					this.dtExpire_Date.Value = Convert.ToDateTime(array[0]["ngay_hethan"]);
					this.txtDonvichiaBut.Text = Utility.sDbnull(array[0][DmucThuoc.Columns.DonviBut], "");
					this.txtPrice.Text = array[0]["GIA_BAN"].ToString();
					this.txtSurcharge.Text = array[0]["PHU_THU"].ToString();
					this.txtdrugtypeCode.Text = array[0][DmucLoaithuoc.Columns.MaLoaithuoc].ToString();
					this.txttenloaithuoc.Text = array[0][DmucLoaithuoc.Columns.TenLoaithuoc].ToString();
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
					if (Utility.Int32Dbnull(this.txtSoluong.Text) > 0)
					{
						this.cmdAddDetail.Enabled = true;
					}
				}
				else
				{
					this.madoituong_gia = "DV";
					this.m_decPrice = 0m;
					this.txtDrugID.Text = "";
					this.txtDrug_Name.Text = "";
					this.txtDonViTinh.Clear();
					this.txtDonViDung.Clear();
					this.txtTinhchat.Text = "0";
					this.txtGioihanke.Text = "";
					this.txtDonvichiaBut.Text = "";
					this.txtMotathem.Clear();
					this.txtSurcharge.Text = "0";
					this.txtPrice.Text = "0";
					this.cmdAddDetail.Enabled = false;
				}
				this.m_blnGetDrugCodeFromList = false;
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
			finally
			{
				this.AllowTextChanged = true;
			}
			this.ModifyButton();
		}

		// Token: 0x06001956 RID: 6486 RVA: 0x0031A1FC File Offset: 0x003183FC
		private void txtMaBenhChinh_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return && this.hasMorethanOne)
			{
				this.DSACH_ICD(this.txtMaBenhChinh, DmucChung.Columns.Ma, 0);
				this.hasMorethanOne = false;
			}
		}

		// Token: 0x06001957 RID: 6487 RVA: 0x0031A244 File Offset: 0x00318444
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

		// Token: 0x06001958 RID: 6488 RVA: 0x0031A3B8 File Offset: 0x003185B8
		private void txtMaBenhphu_GotFocus(object sender, EventArgs e)
		{
			this.txtMaBenhphu_TextChanged(this.txtMaBenhphu, e);
		}

		// Token: 0x06001959 RID: 6489 RVA: 0x0031A3CC File Offset: 0x003185CC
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

		// Token: 0x0600195A RID: 6490 RVA: 0x0031A44C File Offset: 0x0031864C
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

		// Token: 0x0600195B RID: 6491 RVA: 0x0031A5A1 File Offset: 0x003187A1
		private void txtPres_ID_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x0600195C RID: 6492 RVA: 0x0031A5A4 File Offset: 0x003187A4
		private void txtPrice_TextChanged(object sender, EventArgs e)
		{
			Utility.FormatCurrencyHIS(this.txtPrice);
		}

		// Token: 0x0600195D RID: 6493 RVA: 0x0031A5B4 File Offset: 0x003187B4
		private void txtSoluong_KeyDown(object sender, KeyEventArgs e)
		{
			if (Utility.DecimaltoDbnull(this.txtSoluong.Text, 0) > 0m && e.KeyCode == Keys.Return)
			{
				if (!this._autoFill)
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

		// Token: 0x0600195E RID: 6494 RVA: 0x0031A664 File Offset: 0x00318864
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

		// Token: 0x0600195F RID: 6495 RVA: 0x0031A7B0 File Offset: 0x003189B0
		private void txtSolan_TextChanged(object sender, EventArgs e)
		{
			this.ChiDanThuoc();
		}

		// Token: 0x06001960 RID: 6496 RVA: 0x0031A7BA File Offset: 0x003189BA
		private void txtSoLuongDung_TextChanged(object sender, EventArgs e)
		{
			this.ChiDanThuoc();
		}

		// Token: 0x06001961 RID: 6497 RVA: 0x0031A7C4 File Offset: 0x003189C4
		private void txtSurcharge_TextChanged(object sender, EventArgs e)
		{
			Utility.FormatCurrencyHIS(this.txtSurcharge);
		}

		// Token: 0x06001962 RID: 6498 RVA: 0x0031A7D3 File Offset: 0x003189D3
		private void txtTenBenhChinh_KeyDown(object sender, KeyEventArgs e)
		{
		}

		// Token: 0x06001963 RID: 6499 RVA: 0x0031A7D8 File Offset: 0x003189D8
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

		// Token: 0x06001964 RID: 6500 RVA: 0x0031A82C File Offset: 0x00318A2C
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

		// Token: 0x06001965 RID: 6501 RVA: 0x0031A88C File Offset: 0x00318A8C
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

		// Token: 0x06001966 RID: 6502 RVA: 0x0031A8E8 File Offset: 0x00318AE8
		private void UpdateChiDanThem()
		{
		}

		// Token: 0x06001967 RID: 6503 RVA: 0x0031A8EC File Offset: 0x00318AEC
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

		// Token: 0x06001968 RID: 6504 RVA: 0x0031A96C File Offset: 0x00318B6C
		private void UpdateDetailId(Dictionary<long, long> lstPresDetail)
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

		// Token: 0x06001969 RID: 6505 RVA: 0x0031AA40 File Offset: 0x00318C40
		private void CapnhatDonthuoc()
		{
			Dictionary<long, long> lstPresDetail = new Dictionary<long, long>();
			KcbDonthuocChitiet[] array = this.CreateArrayPresDetail();
			if (array != null)
			{
				this._actionResult = this._kedonthuoc.CapnhatDonthuoc(this.objLuotkham, this.TaoDonthuoc(), array, this.KcbChandoanKetluan, ref this.IdDonthuoc, ref lstPresDetail);
				ActionResult actionResult = this._actionResult;
				if (actionResult != ActionResult.Error)
				{
					if (actionResult == ActionResult.Success)
					{
						this.UpdateChiDanThem();
						this.setMsg(this.lblMsg, "Bạn thực hiện lưu đơn " + ((this.KIEU_THUOC_VT == "THUOC") ? "thuốc" : "vật tư") + " thành công", false);
						this.UpdateDetailId(lstPresDetail);
						this.m_blnCancel = false;
					}
				}
				else
				{
					this.setMsg(this.lblMsg, "Lỗi trong quá trình lưu đơn " + ((this.KIEU_THUOC_VT == "THUOC") ? "thuốc" : "vật tư"), true);
				}
			}
		}

		// Token: 0x0600196A RID: 6506 RVA: 0x0031AB38 File Offset: 0x00318D38
		private void CapnhatDonthuoc(KcbDonthuocChitiet[] arrPresDetail)
		{
			Dictionary<long, long> lstPresDetail = new Dictionary<long, long>();
			if (arrPresDetail != null)
			{
				this._actionResult = this._kedonthuoc.CapnhatDonthuoc(this.objLuotkham, this.TaoDonthuoc(), arrPresDetail, this.KcbChandoanKetluan, ref this.IdDonthuoc, ref lstPresDetail);
				ActionResult actionResult = this._actionResult;
				if (actionResult != ActionResult.Error)
				{
					if (actionResult == ActionResult.Success)
					{
						this.UpdateChiDanThem();
						this.setMsg(this.lblMsg, "Bạn thực hiện lưu đơn " + ((this.KIEU_THUOC_VT == "THUOC") ? "thuốc" : "vật tư") + " thành công", false);
						this.UpdateDetailId(lstPresDetail);
						this.m_blnCancel = false;
					}
				}
				else
				{
					this.setMsg(this.lblMsg, "Lỗi trong quá trình lưu đơn " + ((this.KIEU_THUOC_VT == "THUOC") ? "thuốc" : "vật tư"), true);
				}
			}
		}

		// Token: 0x0600196B RID: 6507 RVA: 0x0031AC28 File Offset: 0x00318E28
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
									num3 = Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.DonGia], 0) * (Utility.DecimaltoDbnull(this.objLuotkham.PtramBhyt, 0) / 100m);
								}
								else
								{
									num3 = Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.DonGia], 0) * (Utility.DecimaltoDbnull(this.objLuotkham.PtramBhytGoc, 0) / 100m) * (this._bhytPtramTraituyennoitru / 100m);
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

		// Token: 0x0600196C RID: 6508 RVA: 0x0031AF74 File Offset: 0x00319174
		private void txtPatientCode_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x0600196D RID: 6509 RVA: 0x0031AF78 File Offset: 0x00319178
		private void txtPatientID_TextChanged(object sender, EventArgs e)
		{
			if (Utility.Int64Dbnull(this.txtPatientID.Text, -1) > 0L)
			{
				DataTable dataSource = SPs.KcbLaydanhsachDonthuocOld(new long?(Utility.Int64Dbnull(this.txtPatientID.Text, -1))).GetDataSet().Tables[0];
				Utility.SetDataSourceForDataGridEx(this.grdListDonThuocCu, dataSource, false, true, "", "");
			}
		}

		// Token: 0x0600196E RID: 6510 RVA: 0x0031AFF4 File Offset: 0x003191F4
		private void grdListDonThuocCu_ColumnButtonClick(object sender, ColumnActionEventArgs e)
		{
			if (e.Column.Key == "Chon")
			{
				FrmThongTinDonThuoc frmThongTinDonThuoc = new FrmThongTinDonThuoc(this.KIEU_THUOC_VT);
				frmThongTinDonThuoc.txtPatientCode.Text = Utility.sDbnull(this.txtPatientCode.Text);
				frmThongTinDonThuoc.txtPatientID.Text = Utility.sDbnull(this.txtPatientID.Text);
				frmThongTinDonThuoc.txtPatientName.Text = Utility.sDbnull(this.txtPatientName.Text);
				frmThongTinDonThuoc.txtSex.Text = Utility.sDbnull(this.txtSex.Text);
				frmThongTinDonThuoc.txtPres_ID.Text = Utility.sDbnull(this.grdListDonThuocCu.GetValue(KcbDonthuoc.Columns.IdDonthuoc));
				frmThongTinDonThuoc.txtYearBirth.Text = Utility.sDbnull(this.txtYearBirth.Text);
				frmThongTinDonThuoc.txtMaBenhChinh.Text = Utility.sDbnull(this.grdListDonThuocCu.GetValue("mabenh_chinh"));
				frmThongTinDonThuoc.idkhosaochep = (int)Utility.Int16Dbnull(this.cboStock.SelectedValue, -1);
				frmThongTinDonThuoc.id_kham = Utility.Int32Dbnull(this.id_kham, -1);
				frmThongTinDonThuoc.m_dtDanhmucthuoc = this.m_dtDanhmucthuoc;
				frmThongTinDonThuoc.grd_ICD = this.grd_ICD;
				frmThongTinDonThuoc.txtTenBenhChinh.Text = Utility.sDbnull(this.txtTenBenhChinh.Text);
				frmThongTinDonThuoc.txtchandoan_new.Text = Utility.sDbnull(this.txtChanDoan.Text);
				frmThongTinDonThuoc.ngaykedon = Convert.ToDateTime(this.dtpCreatedDate.Value);
				frmThongTinDonThuoc.ShowDialog();
				if (frmThongTinDonThuoc.isSaved)
				{
					DataTable dataTable = new DataTable();
					dataTable = frmThongTinDonThuoc.m_dtDonthuocChitiet;
					if (dataTable.Rows.Count > 0)
					{
						this.prgBar.BringToFront();
						Utility.ResetProgressBar(this.prgBar, dataTable.Rows.Count, true);
						foreach (DataRow dataRow in dataTable.AsEnumerable())
						{
							int num = Utility.Int32Dbnull(dataRow["id_thuoc"]);
							DataRow[] source = this.m_dtDanhmucthuoc.Select("id_thuoc = " + num + " ");
							if (source.Any<DataRow>())
							{
								DataTable source2 = source.Take(1).CopyToDataTable<DataRow>();
								foreach (DataRow dataRow2 in source2.AsEnumerable())
								{
									this._allowDrugChanged = false;
									this.txtDrugID.Text = num.ToString();
									this.txtPrice.Text = dataRow2["GIA_BAN"].ToString();
									this.txtSurcharge.Text = dataRow2["PHU_THU"].ToString();
									this.txtDrug_Name.Text = dataRow[DmucThuoc.Columns.TenThuoc].ToString();
									this.txtDonViTinh.Text = dataRow[DmucDonthuocmauChitiet.Columns.DonviTinh].ToString();
									this.txtSoluong.Text = dataRow[DmucDonthuocmauChitiet.Columns.SoLuong].ToString();
									this.txtSoLuongDung.Text = dataRow[DmucDonthuocmauChitiet.Columns.SoluongDung].ToString();
									this.txtSolan.Text = dataRow[DmucDonthuocmauChitiet.Columns.SolanDung].ToString();
									this.txtCachDung.Text = dataRow[DmucDonthuocmauChitiet.Columns.CachDung].ToString();
								}
								this.cmdAddDetail_Click(this.cmdAddDetail, new EventArgs());
								Thread.Sleep(250);
							}
							else
							{
								Utility.ShowMsg("Thuốc không có trong kho để kê đơn");
							}
							UIAction.SetValue4Prg(this.prgBar, 1);
							Application.DoEvents();
						}
					}
					this.prgBar.Visible = false;
				}
			}
		}

		// Token: 0x04002901 RID: 10497
		private readonly KCB_KEDONTHUOC _kedonthuoc = new KCB_KEDONTHUOC();

		// Token: 0x04002902 RID: 10498
		private readonly Logger log;

		// Token: 0x04002903 RID: 10499
		private readonly Dictionary<long, string> lstChangeData = new Dictionary<long, string>();

		// Token: 0x04002904 RID: 10500
		private bool APDUNG_GIATHUOC_DOITUONG = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("APDUNG_GIATHUOC_DOITUONG", "0", true), 0) == 1;

		// Token: 0x04002905 RID: 10501
		private bool _allowDrugChanged;

		// Token: 0x04002906 RID: 10502
		private bool AllowTextChanged;

		// Token: 0x04002907 RID: 10503
		private bool _autoFill;

		// Token: 0x04002908 RID: 10504
		private decimal _bhytPtramTraituyennoitru;

		// Token: 0x04002909 RID: 10505
		public CallActionKieuKeDon CallActionKeDon = CallActionKieuKeDon.TheoDoiTuong;

		// Token: 0x0400290A RID: 10506
		private bool FilterAgain;

		// Token: 0x0400290B RID: 10507
		private bool Giathuoc_quanhe;

		// Token: 0x0400290C RID: 10508
		private long IdDonthuoc = -1L;

		// Token: 0x0400290D RID: 10509
		public string KIEU_THUOC_VT = "THUOC";

		// Token: 0x0400290E RID: 10510
		private string LOAIKHOTHUOC = "KHO";

		// Token: 0x0400290F RID: 10511
		private bool Manual;

		// Token: 0x04002910 RID: 10512
		public short ObjectType_Id = -1;

		// Token: 0x04002911 RID: 10513
		private bool Selected;

		// Token: 0x04002912 RID: 10514
		private string TEN_BENHPHU = "";

		// Token: 0x04002913 RID: 10515
		public KcbChandoanKetluan KcbChandoanKetluan;

		// Token: 0x04002914 RID: 10516
		private ActionResult _actionResult = ActionResult.Error;

		// Token: 0x04002915 RID: 10517
		private MoneyByLetter _moneyByLetter = new MoneyByLetter();

		// Token: 0x04002916 RID: 10518
		private string _rowFilter = "1=1";

		// Token: 0x04002917 RID: 10519
		private ActionResult _temp = ActionResult.Success;

		// Token: 0x04002918 RID: 10520
		private bool blnHasLoaded;

		// Token: 0x04002919 RID: 10521
		private long currentIdthuockho = 0L;

		// Token: 0x0400291A RID: 10522
		public int departmentID = -1;

		// Token: 0x0400291B RID: 10523
		private DataTable dtStockList;

		// Token: 0x0400291C RID: 10524
		public DataTable DtIcd = new DataTable();

		// Token: 0x0400291D RID: 10525
		public DataTable dt_ICD_PHU = new DataTable();

		// Token: 0x0400291E RID: 10526
		public action em_Action = action.Insert;

		// Token: 0x0400291F RID: 10527
		public CallAction em_CallAction = CallAction.FromMenu;

		// Token: 0x04002920 RID: 10528
		public bool forced2Add = false;

		// Token: 0x04002921 RID: 10529
		private bool hasChanged;

		// Token: 0x04002922 RID: 10530
		private bool hasMorethanOne = true;

		// Token: 0x04002923 RID: 10531
		public int id_goidv = -1;

		// Token: 0x04002924 RID: 10532
		public int id_kham = -1;

		// Token: 0x04002925 RID: 10533
		private int id_thuockho = -1;

		// Token: 0x04002926 RID: 10534
		private bool isLike = true;

		// Token: 0x04002927 RID: 10535
		public bool isLoaded = false;

		// Token: 0x04002928 RID: 10536
		private bool isSaved;

		// Token: 0x04002929 RID: 10537
		private decimal m_Surcharge;

		// Token: 0x0400292A RID: 10538
		public bool m_blnCancel = true;

		// Token: 0x0400292B RID: 10539
		private bool m_blnGetDrugCodeFromList;

		// Token: 0x0400292C RID: 10540
		private decimal m_decPrice;

		// Token: 0x0400292D RID: 10541
		private DataTable m_dtCD_DVD = new DataTable();

		// Token: 0x0400292E RID: 10542
		public DataTable m_dtDanhmucthuoc = new DataTable();

		// Token: 0x0400292F RID: 10543
		public DataTable m_dtDonthuocChitiet = new DataTable();

		// Token: 0x04002930 RID: 10544
		public DataTable m_dtDonthuocChitiet_View = new DataTable();

		// Token: 0x04002931 RID: 10545
		private DataTable m_dtqheCamchidinhChungphieu = new DataTable();

		// Token: 0x04002932 RID: 10546
		private string madoituong_gia = "DV";

		// Token: 0x04002933 RID: 10547
		public int noitru = 0;

		// Token: 0x04002934 RID: 10548
		private TDmucKho objDKho;

		// Token: 0x04002935 RID: 10549
		private QheDoituongThuoc objectPolicy = null;

		// Token: 0x04002936 RID: 10550
		private QheDoituongThuoc objectPolicyTutuc = null;

		// Token: 0x04002937 RID: 10551
		private string rowFilter = "1=2";

		// Token: 0x04002938 RID: 10552
		private string strSaveandprintPath = Application.StartupPath + "\\CAUHINH\\SaveAndPrintConfigKedonthuoc.txt";

		// Token: 0x04002939 RID: 10553
		public byte trong_goi = 0;

		// Token: 0x0400293A RID: 10554
		private int tu_tuc;

		// Token: 0x0400293B RID: 10555
		public string v_PatientCode = "";

		// Token: 0x0400293C RID: 10556
		public int v_Patient_ID = -1;
	}
}
