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
using Janus.Windows.UI.Dock;
using SubSonic;
using VMS.HIS.HLC.ASTM;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.CanLamSang
{
	// Token: 0x02000067 RID: 103
	public partial class frm_KetnoiHisLis : Form
	{
		// Token: 0x060006E1 RID: 1761 RVA: 0x000F4F74 File Offset: 0x000F3174
		public frm_KetnoiHisLis()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.InitEvents();
		}

		// Token: 0x060006E2 RID: 1762 RVA: 0x000F4FFC File Offset: 0x000F31FC
		private void InitEvents()
		{
			base.Load += this.frm_KetnoiHisLis_Load;
			base.KeyDown += this.frm_KetnoiHisLis_KeyDown;
			this.cmdSearch.Click += this.cmdSearch_Click;
			this.txtMaluotkham.KeyDown += this.txtMaluotkham_KeyDown;
			this.txtBarcode.KeyDown += this.txtBarcode_KeyDown;
			this.grdChidinh.CurrentCellChanged += this.grdChidinh_CurrentCellChanged;
			this.grdKetqua.UpdatingCell += this.grdKetqua_UpdatingCell;
			this.mnuCancelResult.Click += this.mnuCancelResult_Click;
			this.cmdConfirm.Click += this.cmdConfirm_Click;
			this.optAll.CheckedChanged += this.Transfer_CheckedChanged;
			this.optTransfered.CheckedChanged += this.Transfer_CheckedChanged;
			this.optNotTransfer.CheckedChanged += this.Transfer_CheckedChanged;
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x000F5120 File Offset: 0x000F3320
		private void Transfer_CheckedChanged(object sender, EventArgs e)
		{
			this.Hienthiphieuchidinh();
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x000F5210 File Offset: 0x000F3410
		private bool IsvalidTransferData()
		{
			bool result;
			if (this.grdChidinh.GetCheckedRows().Length <= 0)
			{
				Utility.SetMsg(this.lblMsg, string.Format("Bạn cần chọn ít nhất một phiếu chỉ định để chuyển sang LIS", new object[0]), false);
				result = false;
			}
			else
			{
				List<long> lstIchidinh = (from q in this.grdChidinh.GetCheckedRows()
				select Utility.Int64Dbnull(q.Cells[KcbChidinhcl.Columns.IdChidinh].Value, 0)).ToList<long>();
				if (this.cmdConfirm.Tag.ToString() == "1")
				{
					EnumerableRowCollection<DataRow> source = from q in this.dsData.Tables[0].AsEnumerable()
					where lstIchidinh.Contains(Utility.Int64Dbnull(q[KcbChidinhcl.Columns.IdChidinh], 0)) && Utility.Int64Dbnull(q["trang_thai"], 0) == 1L
					select q;
					if (!source.Any<DataRow>())
					{
						Utility.SetMsg(this.lblMsg, string.Format("Các dịch vụ trong các phiếu chỉ định bạn chọn đã được chuyển sang LIS hoặc chưa được chuyển cận. Mời bạn kiểm tra lại", new object[0]), false);
						return false;
					}
				}
				else
				{
					EnumerableRowCollection<DataRow> source = from q in this.dsData.Tables[0].AsEnumerable()
					where lstIchidinh.Contains(Utility.Int64Dbnull(q[KcbChidinhcl.Columns.IdChidinh], 0)) && Utility.Int64Dbnull(q["trang_thai"], 0) == 2L
					select q;
					if (!source.Any<DataRow>())
					{
						Utility.SetMsg(this.lblMsg, string.Format("Các phiếu chỉ định bạn chọn không chứa bất kỳ dịch vụ nào ĐÃ CHUYỂN SANG LIS để HỦY BỎ. Mời bạn kiểm tra lại", new object[0]), false);
						return false;
					}
				}
				result = true;
			}
			return result;
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x000F56F4 File Offset: 0x000F38F4
		private void cmdConfirm_Click(object sender, EventArgs e)
		{
			if (this.IsvalidTransferData())
			{
				DataTable dataTable = this.dsData.Tables[1].Copy();
				List<string> lstIdchidinhchitiet = new List<string>();
				if (dataTable != null && dataTable.Rows.Count >= 0)
				{
					if (dataTable.Rows.Count == 0)
					{
						Utility.SetMsg(this.lblMsg, string.Format("Các chỉ định CLS đã được chuyển hết. Mời bạn kiểm tra lại", new object[0]), false);
					}
					else
					{
						if (this.cmdConfirm.Tag.ToString() == "1")
						{
							List<long> lstIchidinh = (from q in this.grdChidinh.GetCheckedRows()
							select Utility.Int64Dbnull(q.Cells[KcbChidinhcl.Columns.IdChidinh].Value, 0)).ToList<long>();
							List<DataRow> source = (from p in this.dsData.Tables[0].AsEnumerable()
							where lstIchidinh.Contains(Utility.Int64Dbnull(p[KcbChidinhclsChitiet.Columns.IdChidinh])) && Utility.Int64Dbnull(p["trang_thai"], 0) == 1L
							select p).ToList<DataRow>();
							List<DataRow> source2 = (from p in this.dsData.Tables[1].AsEnumerable()
							where lstIchidinh.Contains(Utility.Int64Dbnull(p[KcbChidinhclsChitiet.Columns.IdChidinh])) && Utility.Int64Dbnull(p["trang_thai"], 0) == 1L
							select p).ToList<DataRow>();
							if (source.Any<DataRow>())
							{
								dataTable = source2.CopyToDataTable<DataRow>();
								lstIdchidinhchitiet = (from p in source
								select Utility.sDbnull(p[KcbChidinhclsChitiet.Columns.IdChitietchidinh], 0)).Distinct<string>().ToList<string>();
								int num = RocheCommunication.WriteOrderMessage(THU_VIEN_CHUNG.Laygiatrithamsohethong("ASTM_ORDERS_FOLDER", "\\\\192.168.1.254\\Orders", false), dataTable);
								if (num == 0)
								{
									SPs.HisLisCapnhatdulieuchuyensangLis(string.Join(",", lstIdchidinhchitiet.ToArray()), new byte?(2), new byte?(1)).Execute();
									(from c in this.dsData.Tables[0].AsEnumerable()
									where lstIdchidinhchitiet.Contains(Utility.sDbnull(c.Field(KcbChidinhclsChitiet.Columns.IdChitietchidinh)))
									select c).ToList<DataRow>().ForEach(delegate(DataRow c1)
									{
										c1["trang_thai"] = 2;
										c1["ten_trangthai"] = "Đang thực hiện";
									});
									(from c in this.dsData.Tables[1].AsEnumerable()
									where lstIdchidinhchitiet.Contains(Utility.sDbnull(c.Field(KcbChidinhclsChitiet.Columns.IdChitietchidinh)))
									select c).ToList<DataRow>().ForEach(delegate(DataRow c1)
									{
										c1["trang_thai"] = 2;
										c1["ten_trangthai"] = "Đang thực hiện";
									});
									this.dsData.AcceptChanges();
									Utility.SetMsg(this.lblMsg, string.Format("Các dữ liệu dịch vụ cận lâm sàng của Bệnh nhân đã được gửi thành công sang LIS", new object[0]), false);
								}
							}
							else
							{
								Utility.SetMsg(this.lblMsg, string.Format("Không tìm được chi tiết nào có trạng thái đã chuyển CLS(trạng thái=1) để chuyển sang LIS", new object[0]), false);
							}
						}
						else
						{
							List<long> lstIchidinh = (from q in this.grdChidinh.GetCheckedRows()
							select Utility.Int64Dbnull(q.Cells[KcbChidinhcl.Columns.IdChidinh].Value, 0)).ToList<long>();
							List<DataRow> source = (from p in this.dsData.Tables[0].AsEnumerable()
							where lstIchidinh.Contains(Utility.Int64Dbnull(p[KcbChidinhclsChitiet.Columns.IdChidinh])) && Utility.Int64Dbnull(p["trang_thai"], 0) == 2L
							select p).ToList<DataRow>();
							List<DataRow> source2 = (from p in this.dsData.Tables[1].AsEnumerable()
							where lstIchidinh.Contains(Utility.Int64Dbnull(p[KcbChidinhclsChitiet.Columns.IdChidinh])) && Utility.Int64Dbnull(p["trang_thai"], 0) == 2L
							select p).ToList<DataRow>();
							if (source.Any<DataRow>())
							{
								dataTable = source2.CopyToDataTable<DataRow>();
								lstIdchidinhchitiet = (from p in source
								select Utility.sDbnull(p[KcbChidinhclsChitiet.Columns.IdChitietchidinh], 0)).Distinct<string>().ToList<string>();
								SPs.HisLisCapnhatdulieuchuyensangLis(string.Join(",", lstIdchidinhchitiet.ToArray()), new byte?(1), new byte?(2)).Execute();
								(from c in this.dsData.Tables[0].AsEnumerable()
								where lstIdchidinhchitiet.Contains(Utility.sDbnull(c.Field(KcbChidinhclsChitiet.Columns.IdChitietchidinh)))
								select c).ToList<DataRow>().ForEach(delegate(DataRow c1)
								{
									c1["trang_thai"] = 1;
									c1["ten_trangthai"] = "Đã chuyển cận";
								});
								(from c in this.dsData.Tables[1].AsEnumerable()
								where lstIdchidinhchitiet.Contains(Utility.sDbnull(c.Field(KcbChidinhclsChitiet.Columns.IdChitietchidinh)))
								select c).ToList<DataRow>().ForEach(delegate(DataRow c1)
								{
									c1["trang_thai"] = 1;
									c1["ten_trangthai"] = "Đã chuyển cận";
								});
								this.dsData.AcceptChanges();
								Utility.SetMsg(this.lblMsg, string.Format("Các dữ liệu dịch vụ cận lâm sàng của Bệnh nhân đã được hủy gửi sang LIS thành công-->Chú ý báo nhân viên khoa xét nghiệm dừng không làm xét nghiệm cho các chỉ định vừa hủy", new object[0]), false);
							}
							else
							{
								Utility.SetMsg(this.lblMsg, string.Format("Không tìm được chi tiết nào có trạng thái đã chuyển sang LIS(trạng thái=2) để hủy chuyển", new object[0]), false);
							}
						}
						this.Hienthiphieuchidinh();
					}
				}
			}
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x000F5C53 File Offset: 0x000F3E53
		private void mnuCancelResult_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x000F5C56 File Offset: 0x000F3E56
		private void grdKetqua_UpdatingCell(object sender, UpdatingCellEventArgs e)
		{
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x000F5C5C File Offset: 0x000F3E5C
		private void grdChidinh_CurrentCellChanged(object sender, EventArgs e)
		{
			if (!Utility.isValidGrid(this.grdChidinh) || !this.AllowChanged)
			{
				this.currRowIdx = -1;
				this.grdKetqua.DataSource = null;
			}
			else
			{
				int rowIndex = this.grdChidinh.CurrentRow.RowIndex;
				if (this.currRowIdx == -1 || this.currRowIdx != rowIndex)
				{
					this.currRowIdx = rowIndex;
					this.id_chidinh = Utility.Int64Dbnull(Utility.GetValueFromGridColumn(this.grdChidinh, KcbChidinhcl.Columns.IdChidinh), 0);
					this.ma_luotkham = Utility.GetValueFromGridColumn(this.grdChidinh, KcbChidinhcl.Columns.MaLuotkham);
					this.MaChidinh = Utility.GetValueFromGridColumn(this.grdChidinh, KcbChidinhcl.Columns.MaChidinh);
					this.MaBenhpham = Utility.GetValueFromGridColumn(this.grdChidinh, KcbChidinhcl.Columns.MaBenhpham);
					this.HienthiNhapketqua(this.id_chidinh);
				}
			}
		}

		// Token: 0x060006E9 RID: 1769 RVA: 0x000F5D44 File Offset: 0x000F3F44
		private void HienthiNhapketqua(long id_chidinh)
		{
			try
			{
				DataTable dataSource = this.dsData.Tables[0].Clone();
				string text = "Id_chidinh=" + id_chidinh.ToString();
				if (!this.optAll.Checked)
				{
					if (this.optTransfered.Checked)
					{
						text += " AND  trang_thai>=2";
					}
					else
					{
						text += " AND  trang_thai=1";
					}
				}
				DataRow[] array = this.dsData.Tables[0].Select(text);
				if (array.Length > 0)
				{
					dataSource = array.CopyToDataTable<DataRow>();
				}
				Utility.SetDataSourceForDataGridEx_Basic(this.grdKetqua, dataSource, true, true, "1=1", "stt_hthi_dichvu,stt_hthi_chitiet," + DmucDichvuclsChitiet.Columns.TenChitietdichvu);
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060006EA RID: 1770 RVA: 0x000F5E30 File Offset: 0x000F4030
		private void txtBarcode_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.SearchData();
			}
		}

		// Token: 0x060006EB RID: 1771 RVA: 0x000F5E58 File Offset: 0x000F4058
		private void txtMaluotkham_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.SearchData();
			}
		}

		// Token: 0x060006EC RID: 1772 RVA: 0x000F5E80 File Offset: 0x000F4080
		private void frm_KetnoiHisLis_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.ProcessTabKey(true);
			}
			else if (e.KeyCode == Keys.F5)
			{
				this.txtMaluotkham_KeyDown(this.txtMaluotkham, new KeyEventArgs(Keys.Return));
			}
			else if (e.KeyCode == Keys.F2)
			{
				this.txtMaluotkham.Focus();
				this.txtMaluotkham.SelectAll();
			}
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x000F5EFE File Offset: 0x000F40FE
		private void frm_KetnoiHisLis_Load(object sender, EventArgs e)
		{
			this.txtMaluotkham.SelectAll();
			this.txtMaluotkham.Focus();
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x000F5F19 File Offset: 0x000F4119
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			this.SearchData();
		}

		// Token: 0x060006EF RID: 1775 RVA: 0x000F5F24 File Offset: 0x000F4124
		private void FillPatientData(DataRow dr)
		{
			if (dr == null)
			{
				this.txtKhoaDieuTri.Clear();
				this.txtBuong.Clear();
				this.txtGiuong.Clear();
				this.txtTrangthaiNgoaitru.Clear();
				this.txtTrangthaiNoitru.Clear();
				this.txtGioitinh.Clear();
				this.txtPatient_Name.Clear();
				this.txtDiaChi.Clear();
				this.txtSoBHYT.Clear();
				this.txtTuoi.Clear();
			}
			else
			{
				this.txtKhoaDieuTri.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.TenKhoanoitru]);
				this.txtBuong.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.TenBuong]);
				this.txtGiuong.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.TenGiuong]);
				this.txtTrangthaiNgoaitru.Text = ((Utility.sDbnull(dr[VKcbLuotkham.Columns.TrangthaiNgoaitru]) == "0") ? "Đang khám" : "Đã khám xong");
				this.txtTrangthaiNoitru.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.TenTrangthaiNoitru]);
				this.txtGioitinh.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.GioiTinh], "");
				this.txtPatient_Name.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.TenBenhnhan], "");
				this.txtDiaChi.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.DiaChi], "");
				this.txtNamSinh.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.NamSinh], "");
				this.txtSoBHYT.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.MatheBhyt], "");
				this.txtTuoi.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.Tuoi]);
			}
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x000F6124 File Offset: 0x000F4324
		private void SearchData()
		{
			try
			{
				this.AllowChanged = false;
				this.objLuotkham = null;
				this.ma_luotkham = "ALL";
				KcbChidinhcl kcbChidinhcl = new Select().From(KcbChidinhcl.Schema).Where(KcbChidinhcl.Columns.MaChidinh).IsEqualTo(this.txtMaluotkham.Text).ExecuteSingle<KcbChidinhcl>();
				this.ma_luotkham = kcbChidinhcl.MaLuotkham;
				this.objLuotkham = ReadOnlyRecord<KcbLuotkham>.FetchByID(this.ma_luotkham);
				if (this.objLuotkham == null)
				{
					Utility.ShowMsg("Không tìm thấy dữ liệu theo mã lượt khám " + this.ma_luotkham + ". Mời bạn nhập lại thông tin");
					this.txtMaluotkham.SelectAll();
					this.txtMaluotkham.Focus();
				}
				else
				{
					this.dsData = SPs.HisLisLaydulieuchuyensangLis(this.dtNgaychidinh.Value.ToString("dd/MM/yyyy"), new long?(this.objLuotkham.IdBenhnhan), this.objLuotkham.MaLuotkham).GetDataSet();
					if (this.dsData == null || this.dsData.Tables.Count <= 0)
					{
						Utility.ShowMsg("Không tìm thấy dữ liệu chỉ định dịch vụ theo điều kiện mã lượt khám = " + this.ma_luotkham + ". Mời bạn nhập lại thông tin");
						this.txtMaluotkham.SelectAll();
						this.txtMaluotkham.Focus();
					}
					else
					{
						this.id_benhnhan = this.objLuotkham.IdBenhnhan;
						this.ma_luotkham = this.objLuotkham.MaLuotkham;
						DataTable dataTable = SPs.CommonLaythongtinbenhnhantheoIdMaluotkham(new long?(this.id_benhnhan), this.ma_luotkham).GetDataSet().Tables[0];
						if (dataTable.Rows.Count > 0)
						{
							this.FillPatientData(dataTable.Rows[0]);
						}
						else
						{
							this.FillPatientData(null);
						}
						this.Hienthiphieuchidinh();
						this.AllowChanged = true;
					}
				}
			}
			catch (Exception)
			{
				this.ma_luotkham = "";
			}
		}

		// Token: 0x060006F1 RID: 1777 RVA: 0x000F633C File Offset: 0x000F453C
		private void Hienthiphieuchidinh()
		{
			DataTable dataTable = this.dsData.Tables[0].Clone();
			List<long> list = new List<long>();
			foreach (object obj in this.dsData.Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				long item = Utility.Int64Dbnull(dataRow["id_chidinh"]);
				if (!list.Contains(item))
				{
					list.Add(item);
					if (this.optAll.Checked)
					{
						dataTable.ImportRow(dataRow);
						this.cmdConfirm.Text = "Đẩy sang LIS(Ctrl+S)";
						this.cmdConfirm.ToolTipText = "Chuyển dữ liệu Bệnh nhân & Chỉ định sang bên LIS";
						this.cmdConfirm.Tag = "1";
					}
					else if (this.optTransfered.Checked)
					{
						DataRow[] array = this.dsData.Tables[0].Select("Id_chidinh=" + item.ToString() + " AND trang_thai>=2");
						if (array.Length > 0)
						{
							dataTable.ImportRow(dataRow);
						}
						this.cmdConfirm.Text = "Hủy chuyển LIS(Ctrl+H)";
						this.cmdConfirm.ToolTipText = "Hủy chuyển các phiếu chỉ định đã được chuyển sang LIS-->Cần báo phòng xét nghiệm dừng không làm dịch vụ cho Bệnh nhân hủy nếu đang thực hiện";
						this.cmdConfirm.Tag = "0";
					}
					else
					{
						DataRow[] array = this.dsData.Tables[0].Select("Id_chidinh=" + item.ToString() + " AND trang_thai=1");
						if (array.Length > 0)
						{
							dataTable.ImportRow(dataRow);
						}
						this.cmdConfirm.Text = "Đẩy sang LIS(Ctrl+S)";
						this.cmdConfirm.ToolTipText = "Chuyển dữ liệu Bệnh nhân & Chỉ định sang bên LIS";
						this.cmdConfirm.Tag = "1";
					}
				}
			}
			Utility.SetDataSourceForDataGridEx_Basic(this.grdChidinh, dataTable, true, true, "1=1", "ngay_chidinh asc,id_chidinh asc");
			this.grdChidinh.MoveFirst();
			this.AllowChanged = true;
			this.grdChidinh_CurrentCellChanged(this.grdChidinh, new EventArgs());
		}

		// Token: 0x04000D36 RID: 3382
		private DataSet dsData = null;

		// Token: 0x04000D37 RID: 3383
		private string ma_luotkham = "";

		// Token: 0x04000D38 RID: 3384
		private long id_benhnhan = -1L;

		// Token: 0x04000D39 RID: 3385
		private string MaBenhpham = "";

		// Token: 0x04000D3A RID: 3386
		private string MaChidinh = "";

		// Token: 0x04000D3B RID: 3387
		private int currRowIdx = -1;

		// Token: 0x04000D3C RID: 3388
		private long id_chidinh = -1L;

		// Token: 0x04000D3D RID: 3389
		private int co_chitiet = -1;

		// Token: 0x04000D3E RID: 3390
		private KcbLuotkham objLuotkham = null;

		// Token: 0x04000D3F RID: 3391
		private bool AllowChanged = false;
	}
}
