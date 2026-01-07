using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.NGOAITRU
{
	// Token: 0x020000CD RID: 205
	public partial class frm_chuyenVTTHvaotronggoiDV : Form
	{
		// Token: 0x06001297 RID: 4759 RVA: 0x0024A23C File Offset: 0x0024843C
		public frm_chuyenVTTHvaotronggoiDV()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
		}

		// Token: 0x06001298 RID: 4760 RVA: 0x0024A298 File Offset: 0x00248498
		private void InitEvents()
		{
			this.mnuDeleteCheckedItems.Click += this.mnuDeleteCheckedItems_Click;
			this.mnuMoveto.Click += this.mnuMoveto_Click;
			this.grdGoidichvu.SelectionChanged += this.grdGoidichvu_SelectionChanged;
			base.Load += this.frm_chuyenVTTHvaotronggoiDV_Load;
			this.mnuRestore.Click += this.mnuRestore_Click;
			this.mnuDelItems.Click += this.mnuDelItems_Click;
			this.mnumoveIn.Click += this.mnumoveIn_Click;
			this.mnuMoveout.Click += this.mnuMoveout_Click;
			this.grdVTTH.CellUpdated += this.grdVTTH_CellUpdated;
			this.grdVTTH_tronggoi.CellUpdated += this.grdVTTH_tronggoi_CellUpdated;
		}

		// Token: 0x06001299 RID: 4761 RVA: 0x0024A394 File Offset: 0x00248594
		private void grdVTTH_tronggoi_CellUpdated(object sender, ColumnActionEventArgs e)
		{
			try
			{
				decimal d = Utility.DecimaltoDbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_PTRAM_TRAITUYENNOITRU", "0", false), 0m);
				new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.SoLuong).EqualTo(Utility.Int32Dbnull(Utility.getValueOfGridCell(this.grdVTTH_tronggoi, KcbDonthuocChitiet.Columns.SoLuong))).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(Utility.Int32Dbnull(Utility.getValueOfGridCell(this.grdVTTH_tronggoi, KcbDonthuocChitiet.Columns.IdChitietdonthuoc))).Execute();
				DataRow row = ((DataRowView)this.grdVTTH_tronggoi.CurrentRow.DataRow).Row;
				if (!Utility.Byte2Bool(row[KcbDonthuocChitiet.Columns.TuTuc]))
				{
					decimal num;
					if (this.objLuotkham.TrangthaiNoitru <= 0)
					{
						num = Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.DonGia], 0) * (Utility.DecimaltoDbnull(this.objLuotkham.PtramBhyt, 0) / 100m);
					}
					else
					{
						num = Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.DonGia], 0) * (Utility.DecimaltoDbnull(this.objLuotkham.PtramBhytGoc, 0) / 100m) * (d / 100m);
					}
					decimal num2 = Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.DonGia], 0) - num;
					row[KcbDonthuocChitiet.Columns.BhytChitra] = num;
					row[KcbDonthuocChitiet.Columns.BnhanChitra] = num2;
				}
				else
				{
					row[KcbDonthuocChitiet.Columns.PtramBhyt] = 0;
					row[KcbDonthuocChitiet.Columns.BhytChitra] = 0;
					row[KcbDonthuocChitiet.Columns.BnhanChitra] = Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.DonGia], 0);
				}
				row["TT_KHONG_PHUTHU"] = Utility.Int32Dbnull(row[KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.DonGia]);
				row["TT"] = Utility.Int32Dbnull(row[KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.DonGia]) + Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.PhuThu]));
				row["TT_BHYT"] = Utility.Int32Dbnull(row[KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.BhytChitra]);
				row["TT_BN"] = Utility.Int32Dbnull(row[KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.BnhanChitra], 0) + Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.PhuThu], 0));
				row["TT_PHUTHU"] = Utility.Int32Dbnull(row[KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.PhuThu], 0);
				row["TT_BN_KHONG_PHUTHU"] = Utility.Int32Dbnull(row[KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.BnhanChitra], 0);
				if (Utility.Byte2Bool(row[KcbDonthuocChitiet.Columns.TrongGoi]))
				{
					row[KcbDonthuocChitiet.Columns.DonGia] = 0;
					row[KcbDonthuocChitiet.Columns.BnhanChitra] = 0;
					row[KcbDonthuocChitiet.Columns.BhytChitra] = 0;
					row["TT_KHONG_PHUTHU"] = Utility.Int32Dbnull(row[KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.DonGia]);
					row["TT"] = Utility.Int32Dbnull(row[KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.DonGia]) + Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.PhuThu]));
					row["TT_BHYT"] = Utility.Int32Dbnull(row[KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.BhytChitra]);
					row["TT_BN"] = Utility.Int32Dbnull(row[KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.BnhanChitra], 0) + Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.PhuThu], 0));
					row["TT_PHUTHU"] = Utility.Int32Dbnull(row[KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.PhuThu], 0);
					row["TT_BN_KHONG_PHUTHU"] = Utility.Int32Dbnull(row[KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.BnhanChitra], 0);
				}
				this.m_dtVTTH_tronggoi.AcceptChanges();
				this.m_blnCancel = false;
			}
			catch (Exception ex)
			{
				Utility.SetMsg(this.lblMsg, ex.Message, true);
			}
		}

		// Token: 0x0600129A RID: 4762 RVA: 0x0024A98C File Offset: 0x00248B8C
		private void grdVTTH_CellUpdated(object sender, ColumnActionEventArgs e)
		{
			try
			{
				decimal num = Utility.DecimaltoDbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_PTRAM_TRAITUYENNOITRU", "0", false), 0m);
				new Update(KcbDonthuocChitiet.Schema).Set(KcbDonthuocChitiet.Columns.SoLuong).EqualTo(Utility.Int32Dbnull(Utility.getValueOfGridCell(this.grdVTTH, KcbDonthuocChitiet.Columns.SoLuong))).Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(Utility.Int32Dbnull(Utility.getValueOfGridCell(this.grdVTTH, KcbDonthuocChitiet.Columns.IdChitietdonthuoc))).Execute();
				DataRow row = ((DataRowView)this.grdVTTH.CurrentRow.DataRow).Row;
				if (Utility.Byte2Bool(row[KcbDonthuocChitiet.Columns.TrongGoi]))
				{
					row[KcbDonthuocChitiet.Columns.DonGia] = 0;
					row[KcbDonthuocChitiet.Columns.BnhanChitra] = 0;
					row[KcbDonthuocChitiet.Columns.BhytChitra] = 0;
					row[KcbDonthuocChitiet.Columns.PhuThu] = 0;
					row["TT_KHONG_PHUTHU"] = Utility.Int32Dbnull(row[KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.DonGia]);
					row["TT"] = Utility.Int32Dbnull(row[KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.DonGia]) + Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.PhuThu]));
					row["TT_BHYT"] = Utility.Int32Dbnull(row[KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.BhytChitra]);
					row["TT_BN"] = Utility.Int32Dbnull(row[KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.BnhanChitra], 0) + Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.PhuThu], 0));
					row["TT_PHUTHU"] = Utility.Int32Dbnull(row[KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.PhuThu], 0);
					row["TT_BN_KHONG_PHUTHU"] = Utility.Int32Dbnull(row[KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.BnhanChitra], 0);
				}
				this.m_dtVTTH.AcceptChanges();
				this.m_blnCancel = false;
			}
			catch (Exception ex)
			{
				Utility.SetMsg(this.lblMsg, ex.Message, true);
			}
		}

		// Token: 0x0600129B RID: 4763 RVA: 0x0024ACC0 File Offset: 0x00248EC0
		private void mnuMoveout_Click(object sender, EventArgs e)
		{
			try
			{
				Utility.SetMsg(this.lblMsg, "", false);
				List<long> list = (from q in this.grdVTTH.GetCheckedRows().AsEnumerable<GridEXRow>()
				select Utility.Int64Dbnull(q.Cells[KcbDonthuocChitiet.Columns.IdChitietdonthuoc].Value, -1)).Distinct<long>().ToList<long>();
				if (list.Count <= 0)
				{
					Utility.SetMsg(this.lblMsg, "Bạn cần chọn các chi tiết cần chuyển ra ngoài gói(có tính phí)", true);
				}
				else
				{
					new noitru_phieudieutri().ChuyenVTTH(list, 0);
					this.UpdateTrangthai(this.m_dtVTTH, list, 0, -1);
					this.m_blnCancel = false;
					Utility.SetMsg(this.lblMsg, "Đã chuyển các chi tiết được chọn về trạng thái ngoài gói(có thu phí) thành công", false);
				}
			}
			catch (Exception ex)
			{
				Utility.SetMsg(this.lblMsg, ex.Message, true);
			}
		}

		// Token: 0x0600129C RID: 4764 RVA: 0x0024ADDC File Offset: 0x00248FDC
		private void mnumoveIn_Click(object sender, EventArgs e)
		{
			try
			{
				Utility.SetMsg(this.lblMsg, "", false);
				List<long> list = (from q in this.grdVTTH.GetCheckedRows().AsEnumerable<GridEXRow>()
				select Utility.Int64Dbnull(q.Cells[KcbDonthuocChitiet.Columns.IdChitietdonthuoc].Value, -1)).Distinct<long>().ToList<long>();
				if (list.Count <= 0)
				{
					Utility.SetMsg(this.lblMsg, "Bạn cần chọn các chi tiết cần chuyển vào trong gói(không tính phí)", true);
				}
				else
				{
					new noitru_phieudieutri().ChuyenVTTH(list, 1);
					this.UpdateTrangthai(this.m_dtVTTH, list, 1, -1);
					this.m_blnCancel = false;
					Utility.SetMsg(this.lblMsg, "Đã chuyển các chi tiết được chọn về trạng thái trong gói(không tính phí) thành công", false);
				}
			}
			catch (Exception ex)
			{
				Utility.SetMsg(this.lblMsg, ex.Message, true);
			}
		}

		// Token: 0x0600129D RID: 4765 RVA: 0x0024AEF8 File Offset: 0x002490F8
		private void mnuDelItems_Click(object sender, EventArgs e)
		{
			try
			{
				Utility.SetMsg(this.lblMsg, "", false);
				if (Utility.AcceptQuestion("Bạn có chắc chắn muốn xóa các chi tiết đang chọn ra khỏi phiếu Vật tư thuộc: " + Utility.getValueOfGridCell(this.grdGoidichvu, "ten_chitietdichvu") + " hay không?", "Xác nhận xóa", true))
				{
					List<long> list = (from q in this.grdVTTH_tronggoi.GetCheckedRows().AsEnumerable<GridEXRow>()
					select Utility.Int64Dbnull(q.Cells[KcbDonthuocChitiet.Columns.IdChitietdonthuoc].Value, -1)).Distinct<long>().ToList<long>();
					if (list.Count <= 0)
					{
						Utility.SetMsg(this.lblMsg, "Bạn cần chọn ít nhất một chi tiết cần xóa", true);
					}
					else
					{
						string lstIdChitietDonthuoc = string.Join<long>(",", list);
						new KCB_KEDONTHUOC().XoaChitietDonthuoc(lstIdChitietDonthuoc);
						this.XoaThuocKhoiBangdulieu(this.m_dtVTTH_tronggoi, list);
						this.m_blnCancel = false;
						Utility.SetMsg(this.lblMsg, "Đã xóa các chi tiết Vật tư tiêu hao trong gói thành công", false);
					}
				}
			}
			catch (Exception ex)
			{
				Utility.SetMsg(this.lblMsg, ex.Message, true);
			}
		}

		// Token: 0x0600129E RID: 4766 RVA: 0x0024B01C File Offset: 0x0024921C
		private void mnuRestore_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600129F RID: 4767 RVA: 0x0024B058 File Offset: 0x00249258
		private void XoaThuocKhoiBangdulieu(DataTable dtData, List<long> lstIdChitietDonthuoc)
		{
			try
			{
				DataRow[] array = (from q in dtData.Select("1=1").AsEnumerable<DataRow>()
				where lstIdChitietDonthuoc.Contains((long)Utility.Int32Dbnull(q[KcbDonthuocChitiet.Columns.IdChitietdonthuoc]))
				select q).ToArray<DataRow>();
				for (int i = 0; i <= array.Length - 1; i++)
				{
					dtData.Rows.Remove(array[i]);
				}
				dtData.AcceptChanges();
			}
			catch
			{
			}
		}

		// Token: 0x060012A0 RID: 4768 RVA: 0x0024B128 File Offset: 0x00249328
		private void UpdateTrangthai(DataTable dtData, List<long> lstIdChitietDonthuoc, byte tronggoi, int id_goi)
		{
			try
			{
				decimal num = Utility.DecimaltoDbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_PTRAM_TRAITUYENNOITRU", "0", false), 0m);
				DataRow[] array = (from q in dtData.Select("1=1").AsEnumerable<DataRow>()
				where lstIdChitietDonthuoc.Contains((long)Utility.Int32Dbnull(q[KcbDonthuocChitiet.Columns.IdChitietdonthuoc]))
				select q).ToArray<DataRow>();
				foreach (DataRow dataRow in array)
				{
					dataRow[KcbDonthuocChitiet.Columns.TrongGoi] = tronggoi;
					dataRow[KcbDonthuocChitiet.Columns.IdGoi] = id_goi;
					if (Utility.Byte2Bool(dataRow[KcbDonthuocChitiet.Columns.TrongGoi]))
					{
						dataRow[KcbDonthuocChitiet.Columns.DonGia] = 0;
						dataRow[KcbDonthuocChitiet.Columns.BnhanChitra] = 0;
						dataRow[KcbDonthuocChitiet.Columns.BhytChitra] = 0;
						dataRow[KcbDonthuocChitiet.Columns.PhuThu] = 0;
						dataRow["TT_KHONG_PHUTHU"] = Utility.Int32Dbnull(dataRow[KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.DonGia]);
						dataRow["TT"] = Utility.Int32Dbnull(dataRow[KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.DonGia]) + Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.PhuThu]));
						dataRow["TT_BHYT"] = Utility.Int32Dbnull(dataRow[KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.BhytChitra]);
						dataRow["TT_BN"] = Utility.Int32Dbnull(dataRow[KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.BnhanChitra], 0) + Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.PhuThu], 0));
						dataRow["TT_PHUTHU"] = Utility.Int32Dbnull(dataRow[KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.PhuThu], 0);
						dataRow["TT_BN_KHONG_PHUTHU"] = Utility.Int32Dbnull(dataRow[KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.BnhanChitra], 0);
					}
					this.m_dtVTTH_tronggoi.AcceptChanges();
				}
				dtData.AcceptChanges();
			}
			catch
			{
			}
		}

		// Token: 0x060012A1 RID: 4769 RVA: 0x0024B460 File Offset: 0x00249660
		private void mnuDeleteCheckedItems_Click(object sender, EventArgs e)
		{
			try
			{
				Utility.SetMsg(this.lblMsg, "", false);
				if (Utility.AcceptQuestion("Bạn có chắc chắn muốn xóa các chi tiết đang chọn ra khỏi phiếu Vật tư", "Xác nhận xóa", true))
				{
					List<long> list = (from q in this.grdVTTH.GetCheckedRows().AsEnumerable<GridEXRow>()
					select Utility.Int64Dbnull(q.Cells[KcbDonthuocChitiet.Columns.IdChitietdonthuoc].Value, -1)).Distinct<long>().ToList<long>();
					if (list.Count <= 0)
					{
						Utility.SetMsg(this.lblMsg, "Bạn cần chọn ít nhất một chi tiết cần xóa", true);
					}
					else
					{
						string lstIdChitietDonthuoc = string.Join<long>(",", list);
						new KCB_KEDONTHUOC().XoaChitietDonthuoc(lstIdChitietDonthuoc);
						this.XoaThuocKhoiBangdulieu(this.m_dtVTTH, list);
						this.m_blnCancel = false;
						Utility.SetMsg(this.lblMsg, "Đã xóa các chi tiết Vật tư tiêu hao thành công", false);
					}
				}
			}
			catch (Exception ex)
			{
				Utility.SetMsg(this.lblMsg, ex.Message, true);
			}
		}

		// Token: 0x060012A2 RID: 4770 RVA: 0x0024B568 File Offset: 0x00249768
		private void frm_chuyenVTTHvaotronggoiDV_Load(object sender, EventArgs e)
		{
			this.LoadData();
			this.cmdAccept.Enabled = (Utility.isValidGrid(this.grdGoidichvu) && this.grdVTTH.GetDataRows().Length > 0);
		}

		// Token: 0x060012A3 RID: 4771 RVA: 0x0024B59F File Offset: 0x0024979F
		private void grdGoidichvu_SelectionChanged(object sender, EventArgs e)
		{
			this.cmdAccept.Enabled = Utility.isValidGrid(this.grdGoidichvu);
			this.LayVTTHtronggoi();
		}

		// Token: 0x060012A4 RID: 4772 RVA: 0x0024B74C File Offset: 0x0024994C
		private void mnuMoveto_Click(object sender, EventArgs e)
		{
			if (!Utility.isValidCheckedGrid(this.grdVTTH))
			{
				Utility.ShowMsg("Bạn cần chọn ít nhất 1 vật tư tiêu hao cần chuyển vào gói");
			}
			else if (!Utility.isValidGrid(this.grdGoidichvu))
			{
				Utility.ShowMsg("Bạn cần chọn gói dịch vụ để chuyển vật tư tiêu hao");
			}
			else
			{
				try
				{
					if (this.grdVTTH_tronggoi.GetDataRows().Length <= 0)
					{
						if (this.grdVTTH.GetCheckedRows().Length == this.grdVTTH.GetDataRows().Length)
						{
							List<long> list = (from q in this.grdVTTH.GetCheckedRows().AsEnumerable<GridEXRow>()
							select Utility.Int64Dbnull(q.Cells[KcbDonthuoc.Columns.IdDonthuoc].Value, -1)).Distinct<long>().ToList<long>();
							int id_goi = Utility.Int32Dbnull(Utility.getValueOfGridCell(this.grdGoidichvu, KcbChidinhclsChitiet.Columns.IdChitietchidinh));
							foreach (long idDonthuoc in list)
							{
								new noitru_phieudieutri().ChuyentoanboVTTHvaogoi(idDonthuoc, id_goi);
							}
						}
						else
						{
							List<long> list = (from q in this.grdVTTH.GetCheckedRows().AsEnumerable<GridEXRow>()
							select Utility.Int64Dbnull(q.Cells[KcbDonthuoc.Columns.IdDonthuoc].Value, -1)).Distinct<long>().ToList<long>();
							int id_goi = Utility.Int32Dbnull(Utility.getValueOfGridCell(this.grdGoidichvu, KcbChidinhclsChitiet.Columns.IdChitietchidinh));
							using (List<long>.Enumerator enumerator = list.GetEnumerator())
							{
								while (enumerator.MoveNext())
								{
									long _id = enumerator.Current;
									List<long> lstchitiet = (from q in this.grdVTTH.GetCheckedRows().AsEnumerable<GridEXRow>()
									where Utility.Int64Dbnull(q.Cells[KcbDonthuocChitiet.Columns.IdDonthuoc].Value, -1) == _id
									select Utility.Int64Dbnull(q.Cells[KcbDonthuocChitiet.Columns.IdChitietdonthuoc].Value, -1)).Distinct<long>().ToList<long>();
									new noitru_phieudieutri().ChuyenVTTHvaogoi(_id, lstchitiet, id_goi);
								}
							}
						}
					}
					else
					{
						List<long> list = (from q in this.grdVTTH.GetCheckedRows().AsEnumerable<GridEXRow>()
						select Utility.Int64Dbnull(q.Cells[KcbDonthuoc.Columns.IdDonthuoc].Value, -1)).Distinct<long>().ToList<long>();
						int id_goi = Utility.Int32Dbnull(Utility.getValueOfGridCell(this.grdGoidichvu, KcbChidinhclsChitiet.Columns.IdChitietchidinh));
						this.grdVTTH_tronggoi.MoveFirst();
						int num = Utility.Int32Dbnull(Utility.getValueOfGridCell(this.grdVTTH_tronggoi, KcbDonthuocChitiet.Columns.IdDonthuoc), -1);
						using (List<long>.Enumerator enumerator = list.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								long _id = enumerator.Current;
								List<long> lstchitiet = (from q in this.grdVTTH.GetCheckedRows().AsEnumerable<GridEXRow>()
								where Utility.Int64Dbnull(q.Cells[KcbDonthuocChitiet.Columns.IdDonthuoc].Value, -1) == _id
								select Utility.Int64Dbnull(q.Cells[KcbDonthuocChitiet.Columns.IdChitietdonthuoc].Value, -1)).Distinct<long>().ToList<long>();
								new noitru_phieudieutri().ChuyenVTTHvaogoi(_id, (long)num, lstchitiet, id_goi);
							}
						}
					}
					this.m_blnCancel = false;
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x060012A5 RID: 4773 RVA: 0x0024BB48 File Offset: 0x00249D48
		private void LayVTTHtronggoi()
		{
			try
			{
				if (Utility.isValidGrid(this.grdGoidichvu))
				{
					this.m_dtVTTH_tronggoi = new KCB_THAMKHAM().NoitruLaythongtinVTTHTrongoi((int)this.objLuotkham.IdBenhnhan, this.objLuotkham.MaLuotkham, -1, Utility.Int32Dbnull(Utility.getValueOfGridCell(this.grdGoidichvu, KcbChidinhclsChitiet.Columns.IdChitietchidinh))).Tables[0];
					Utility.SetDataSourceForDataGridEx(this.grdVTTH_tronggoi, this.m_dtVTTH_tronggoi, false, true, "", KcbDonthuocChitiet.Columns.SttIn);
				}
				else if (this.m_dtVTTH_tronggoi != null)
				{
					this.m_dtVTTH_tronggoi.Clear();
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x060012A6 RID: 4774 RVA: 0x0024BC10 File Offset: 0x00249E10
		private void LoadData()
		{
			try
			{
				decimal num = Utility.DecimaltoDbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_PTRAM_TRAITUYENNOITRU", "0", false), 0m);
				DataSet dataSet = new KCB_THAMKHAM().NoitruLayDanhsachVtthGoidichvu((int)this.objLuotkham.IdBenhnhan, this.objLuotkham.MaLuotkham);
				this.m_dtVTTH = dataSet.Tables[0];
				this.m_dtGoidichvu = dataSet.Tables[1];
				Utility.SetDataSourceForDataGridEx_Basic(this.grdGoidichvu, this.m_dtGoidichvu, false, true, "", "stt_hthi_dichvu,stt_hthi_chitiet,ten_chitietdichvu");
				this.m_dtVTTHChitiet_View = this.m_dtVTTH.Clone();
				foreach (object obj in this.m_dtVTTH.Rows)
				{
					DataRow dataRow = (DataRow)obj;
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
						if (Utility.Byte2Bool(dataRow[KcbDonthuocChitiet.Columns.TrongGoi]))
						{
							dataRow[KcbDonthuocChitiet.Columns.DonGia] = 0;
							dataRow[KcbDonthuocChitiet.Columns.BnhanChitra] = 0;
							dataRow[KcbDonthuocChitiet.Columns.BhytChitra] = 0;
							dataRow[KcbDonthuocChitiet.Columns.PhuThu] = 0;
							dataRow["TT_KHONG_PHUTHU"] = Utility.Int32Dbnull(dataRow[KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.DonGia]);
							dataRow["TT"] = Utility.Int32Dbnull(dataRow[KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.DonGia]) + Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.PhuThu]));
							dataRow["TT_BHYT"] = Utility.Int32Dbnull(dataRow[KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.BhytChitra]);
							dataRow["TT_BN"] = Utility.Int32Dbnull(dataRow[KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.BnhanChitra], 0) + Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.PhuThu], 0));
							dataRow["TT_PHUTHU"] = Utility.Int32Dbnull(dataRow[KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.PhuThu], 0);
							dataRow["TT_BN_KHONG_PHUTHU"] = Utility.Int32Dbnull(dataRow[KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(dataRow[KcbDonthuocChitiet.Columns.BnhanChitra], 0);
						}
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
				Utility.SetDataSourceForDataGridEx_Basic(this.grdVTTH, this.m_dtVTTHChitiet_View, false, true, "", KcbDonthuocChitiet.Columns.TrongGoi + "," + KcbDonthuocChitiet.Columns.SttIn);
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x04001F53 RID: 8019
		private DataTable m_dtGoidichvu;

		// Token: 0x04001F54 RID: 8020
		private DataTable m_dtVTTH = new DataTable();

		// Token: 0x04001F55 RID: 8021
		private DataTable m_dtVTTH_tronggoi = new DataTable();

		// Token: 0x04001F56 RID: 8022
		private DataTable m_dtVTTHChitiet_View = new DataTable();

		// Token: 0x04001F57 RID: 8023
		public KcbLuotkham objLuotkham = null;

		// Token: 0x04001F58 RID: 8024
		public bool m_blnCancel = true;
	}
}
