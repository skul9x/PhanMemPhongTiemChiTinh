using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.UI;
using Janus.Windows.UI.StatusBar;
using NLog;
using SubSonic;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.HinhAnh;
using VNS.Libs;

namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x02000101 RID: 257
	public partial class frm_dmuc_dichvuCLS_chitiet : Form
	{
		// Token: 0x06001AF3 RID: 6899 RVA: 0x00352E64 File Offset: 0x00351064
		public frm_dmuc_dichvuCLS_chitiet()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			base.KeyPreview = true;
			this.printPreviewDialog1.WindowState = FormWindowState.Maximized;
			this.grdServiceDetail.ApplyingFilter += this.grdServiceDetail_ApplyingFilter;
			this.grdServiceDetail.CellEdited += this.grdServiceDetail_CellEdited;
			this.grdServiceDetail.SelectionChanged += this.grdServiceDetail_SelectionChanged;
			this.grdChitiet.SelectionChanged += this.grdChitiet_SelectionChanged;
			this.grdServiceDetail.FilterApplied += this.grdServiceDetail_FilterApplied;
			this.grdChitiet.GotFocus += this.grdChitiet_GotFocus;
			this.grdServiceDetail.GotFocus += this.grdServiceDetail_GotFocus;
			this.grdServiceDetail.DoubleClick += this.grdServiceDetail_DoubleClick;
			this.grdChitiet.DoubleClick += this.grdChitiet_DoubleClick;
			this.cmdConfig.Click += this.cmdConfig_Click;
			this.txtLoaiDichvu._OnEnterMe += this.txtLoaiDichvu__OnEnterMe;
			this.txtLoaiDichvu._OnSelectionChanged += this.txtLoaiDichvu__OnSelectionChanged;
		}

		// Token: 0x06001AF4 RID: 6900 RVA: 0x00353018 File Offset: 0x00351218
		private void txtLoaiDichvu__OnSelectionChanged()
		{
			try
			{
				this.mylog.Trace("SPs.DmucLaydanhmucDichvuclsChitiet....");
				this.dsTable = SPs.DmucLaydanhmucDichvuclsChitiet(new int?(1), new int?(Utility.Int32Dbnull(this.txtLoaiDichvu.MyID, 0))).GetDataSet().Tables[0];
				this.mylog.Trace("SetDataSourceForDataGridEx....");
				Utility.SetDataSourceForDataGridEx(this.grdServiceDetail, this.dsTable, true, true, "id_cha<=0", "stt_hthi_loaidvu,stt_hthi_dichvu,stt_hthi,ten_chitietdichvu");
			}
			catch
			{
			}
		}

		// Token: 0x06001AF5 RID: 6901 RVA: 0x003530BC File Offset: 0x003512BC
		private void txtLoaiDichvu__OnEnterMe()
		{
			try
			{
				this.mylog.Trace("SPs.DmucLaydanhmucDichvuclsChitiet....");
				this.dsTable = SPs.DmucLaydanhmucDichvuclsChitiet(new int?(1), new int?(Utility.Int32Dbnull(this.txtLoaiDichvu.MyID, 0))).GetDataSet().Tables[0];
				this.mylog.Trace("SetDataSourceForDataGridEx....");
				Utility.SetDataSourceForDataGridEx(this.grdServiceDetail, this.dsTable, true, true, "id_cha<=0", "stt_hthi_loaidvu,stt_hthi_dichvu,stt_hthi,ten_chitietdichvu");
			}
			catch
			{
			}
		}

		// Token: 0x06001AF6 RID: 6902 RVA: 0x00353160 File Offset: 0x00351360
		private void cmdConfig_Click(object sender, EventArgs e)
		{
			try
			{
				if (!Utility.isValidGrid(this.grdServiceDetail))
				{
					Utility.ShowMsg("Bạn cần chọn một dịch vụ liên quan đến hình ảnh(XQuang,Siêu Âm, Nội soi...) để thực hiện cấu hình");
				}
				else
				{
					int keyValue = Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdServiceDetail, DmucDichvuclsChitiet.Columns.IdChitietdichvu), -1);
					DmucDichvuclsChitiet dmucDichvuclsChitiet = ReadOnlyRecord<DmucDichvuclsChitiet>.FetchByID(keyValue);
					try
					{
						if (dmucDichvuclsChitiet == null)
						{
							Utility.ShowMsg("Bạn cần chọn chỉ định chi tiết cần cập nhật kết quả");
						}
						else if (new frm_DynamicSetup
						{
							objDichvuchitiet = dmucDichvuclsChitiet,
							ImageID = -1L,
							Id_chidinhchitiet = -1L
						}.ShowDialog() == DialogResult.OK)
						{
						}
					}
					catch (Exception)
					{
					}
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001AF7 RID: 6903 RVA: 0x00353228 File Offset: 0x00351428
		private void grdChitiet_DoubleClick(object sender, EventArgs e)
		{
			this.cmdEdit.PerformClick();
		}

		// Token: 0x06001AF8 RID: 6904 RVA: 0x00353237 File Offset: 0x00351437
		private void grdServiceDetail_DoubleClick(object sender, EventArgs e)
		{
			this.cmdEdit.PerformClick();
		}

		// Token: 0x06001AF9 RID: 6905 RVA: 0x00353246 File Offset: 0x00351446
		private void grdServiceDetail_GotFocus(object sender, EventArgs e)
		{
			this._currentGRd = this.grdServiceDetail;
		}

		// Token: 0x06001AFA RID: 6906 RVA: 0x00353255 File Offset: 0x00351455
		private void grdChitiet_GotFocus(object sender, EventArgs e)
		{
			this._currentGRd = this.grdChitiet;
		}

		// Token: 0x06001AFB RID: 6907 RVA: 0x00353264 File Offset: 0x00351464
		private void grdChitiet_SelectionChanged(object sender, EventArgs e)
		{
			try
			{
				if (Utility.isValidGrid(this.grdChitiet))
				{
					this.v_ServiceDetail_Id = Utility.Int32Dbnull(this.grdChitiet.CurrentRow.Cells[DmucDichvuclsChitiet.Columns.IdChitietdichvu].Value, -1);
					this.ModifyCommand();
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001AFC RID: 6908 RVA: 0x003532D8 File Offset: 0x003514D8
		private void cboService_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06001AFD RID: 6909 RVA: 0x003532DC File Offset: 0x003514DC
		private void InitData()
		{
			try
			{
				this.mylog.Trace("Load DmucDichvucl....");
				this.m_dtDichvuCLS = new Select().From(DmucDichvucl.Schema).ExecuteDataSet().Tables[0];
				DataTable dataTable = this.m_dtDichvuCLS.Clone();
				if (globalVariables.gv_dtQuyenNhanvien_Dmuc.Select(QheNhanvienDanhmuc.Columns.Loai + "= 0").Length <= 0)
				{
					dataTable = this.m_dtDichvuCLS.Copy();
				}
				else
				{
					foreach (object obj in this.m_dtDichvuCLS.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						if (Utility.CoquyenTruycapDanhmuc(Utility.sDbnull(dataRow[DmucDichvucl.Columns.IdLoaidichvu]), "0"))
						{
							this.hanchequyendanhmuc = true;
							dataTable.ImportRow(dataRow);
						}
					}
				}
				this.txtLoaiDichvu.Init(dataTable, new List<string>
				{
					DmucDichvucl.Columns.IdDichvu,
					DmucDichvucl.Columns.MaDichvu,
					DmucDichvucl.Columns.TenDichvu
				});
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06001AFE RID: 6910 RVA: 0x00353474 File Offset: 0x00351674
		private void Search()
		{
			try
			{
				this.mylog.Trace("SPs.DmucLaydanhmucDichvuclsChitiet....");
				this.dsTable = SPs.DmucLaydanhmucDichvuclsChitiet(new int?(1), new int?(this.hanchequyendanhmuc ? Utility.Int32Dbnull(this.txtLoaiDichvu.MyID, 0) : -1)).GetDataSet().Tables[0];
				if (!this.optTatca.Checked)
				{
					this.dsTable = (this.optHieuluc.Checked ? this.dsTable.Select("trang_thai = 1").CopyToDataTable<DataRow>() : this.dsTable.Select("trang_thai = 0").CopyToDataTable<DataRow>());
				}
				this.mylog.Trace("SetDataSourceForDataGridEx....");
				Utility.SetDataSourceForDataGridEx(this.grdServiceDetail, this.dsTable, true, true, "id_cha<=0", "stt_hthi_loaidvu,stt_hthi_dichvu,stt_hthi,ten_chitietdichvu");
				this._currentGRd = this.grdServiceDetail;
				this.ModifyCommand();
			}
			catch (Exception)
			{
				this.ModifyCommand();
			}
		}

		// Token: 0x06001AFF RID: 6911 RVA: 0x00353598 File Offset: 0x00351798
		private void SearchDetail(long id_cha)
		{
			try
			{
				DataRow[] array = this.dsTable.Select("id_cha=" + id_cha.ToString());
				if (array.Length > 0)
				{
					this.dsTableDetail = array.CopyToDataTable<DataRow>();
				}
				else
				{
					this.dsTableDetail = null;
				}
				Utility.SetDataSourceForDataGridEx(this.grdChitiet, this.dsTableDetail, true, true, "1=1", "stt_hthi_dichvu,stt_hthi_chitiet," + DmucDichvuclsChitiet.Columns.TenChitietdichvu);
				this.ModifyCommand();
			}
			catch (Exception)
			{
				this.ModifyCommand();
			}
		}

		// Token: 0x06001B00 RID: 6912 RVA: 0x00353638 File Offset: 0x00351838
		private void ModifyCommand()
		{
			try
			{
				this.cmdEdit.Enabled = (Utility.isValidGrid(this.grdServiceDetail) || Utility.isValidGrid(this.grdChitiet));
				this.cmdDeleteALL.Enabled = (Utility.isValidGrid(this.grdServiceDetail) || Utility.isValidGrid(this.grdChitiet));
				this.cmdDelete.Enabled = (Utility.isValidGrid(this.grdServiceDetail) || Utility.isValidGrid(this.grdChitiet));
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001B01 RID: 6913 RVA: 0x003536D8 File Offset: 0x003518D8
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			try
			{
				this.Search();
				this.ModifyCommand();
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001B02 RID: 6914 RVA: 0x00353710 File Offset: 0x00351910
		private void cmdDelete_Click(object sender, EventArgs e)
		{
			try
			{
				if (base.ActiveControl != null && base.ActiveControl.Name == this.grdServiceDetail.Name)
				{
					if (!Utility.isValidGrid(this.grdServiceDetail))
					{
						Utility.ShowMsg("Bạn cần chọn một dịch vụ trên lưới trước khi xóa");
					}
					else
					{
						this.v_ServiceDetail_Id = Utility.Int32Dbnull(this.grdServiceDetail.CurrentRow.Cells[DmucDichvuclsChitiet.Columns.IdChitietdichvu].Value, -1);
						KcbChidinhclsChitiet kcbChidinhclsChitiet = new Select().From(KcbChidinhclsChitiet.Schema).Where(KcbChidinhclsChitiet.Columns.IdChitietdichvu).IsEqualTo(this.v_ServiceDetail_Id).ExecuteSingle<KcbChidinhclsChitiet>();
						if (kcbChidinhclsChitiet != null)
						{
							Utility.ShowMsg("Dịch vụ bạn chọn xóa đã từng được Bác sĩ dùng để chỉ định cho Bệnh nhân nên bạn không thể xóa");
						}
						else if (Utility.AcceptQuestion("Bạn có muốn xoá dịch vụ đang chọn không", "Thông báo", true))
						{
							SPs.DmucXoadanhmucDichvuclsChitiet(new int?(this.v_ServiceDetail_Id)).Execute();
							this.dsTable.Select(DmucDichvuclsChitiet.Columns.IdChitietdichvu + "=" + this.v_ServiceDetail_Id)[0].Delete();
							this.dsTable.AcceptChanges();
						}
					}
				}
				else if (base.ActiveControl != null && base.ActiveControl.Name == this.grdChitiet.Name)
				{
					if (!Utility.isValidGrid(this.grdChitiet))
					{
						Utility.ShowMsg("Bạn cần chọn một dịch vụ trên lưới trước khi xóa");
					}
					else
					{
						this.v_ServiceDetail_Id = Utility.Int32Dbnull(this.grdChitiet.CurrentRow.Cells[DmucDichvuclsChitiet.Columns.IdChitietdichvu].Value, -1);
						KcbKetquaCl kcbKetquaCl = new Select().From(KcbKetquaCl.Schema).Where(KcbKetquaCl.Columns.IdDichvuchitiet).IsEqualTo(this.v_ServiceDetail_Id).ExecuteSingle<KcbKetquaCl>();
						if (kcbKetquaCl != null)
						{
							Utility.ShowMsg("Dịch vụ bạn chọn xóa đã từng được Bác sĩ dùng để chỉ định cho Bệnh nhân nên bạn không thể xóa");
						}
						else if (Utility.AcceptQuestion("Bạn có muốn xoá dịch vụ đang chọn không", "Thông báo", true))
						{
							SPs.DmucXoadanhmucDichvuclsChitiet(new int?(this.v_ServiceDetail_Id)).Execute();
							this.dsTable.Select(DmucDichvuclsChitiet.Columns.IdChitietdichvu + "=" + this.v_ServiceDetail_Id)[0].Delete();
							this.dsTable.AcceptChanges();
						}
					}
				}
			}
			catch (Exception)
			{
				this.ModifyCommand();
			}
		}

		// Token: 0x06001B03 RID: 6915 RVA: 0x003539B4 File Offset: 0x00351BB4
		private void cmdDeleteALL_Click(object sender, EventArgs e)
		{
			try
			{
				if (this._currentGRd != null)
				{
					if (!Utility.isValidCheckedGrid(this._currentGRd))
					{
						Utility.ShowMsg("Bạn cần check chọn ít nhất một dịch vụ trên lưới trước khi xóa");
					}
					else if (this._currentGRd.GetCheckedRows().Length <= 0)
					{
						Utility.ShowMsg("Bạn phải chọn một dịch vụ thực hiện xoá", "Thông báo");
						this._currentGRd.Focus();
					}
					else
					{
						string text = "";
						if (this._currentGRd.CurrentRow != null)
						{
							if (Utility.AcceptQuestion("Bạn có muốn xoá các dịch vụ đang chọn không", "Thông báo", true))
							{
								foreach (GridEXRow gridEXRow in this._currentGRd.GetCheckedRows())
								{
									int num = Utility.Int32Dbnull(gridEXRow.Cells[DmucDichvuclsChitiet.Columns.IdChitietdichvu].Value, -1);
									this.v_ServiceDetail_Id = Utility.Int32Dbnull(this.grdChitiet.CurrentRow.Cells[DmucDichvuclsChitiet.Columns.IdChitietdichvu].Value, -1);
									KcbChidinhclsChitiet kcbChidinhclsChitiet = new Select().From(KcbChidinhclsChitiet.Schema).Where(KcbChidinhclsChitiet.Columns.IdChitietdichvu).IsEqualTo(this.v_ServiceDetail_Id).ExecuteSingle<KcbChidinhclsChitiet>();
									if (kcbChidinhclsChitiet != null)
									{
										text = text + Utility.sDbnull(gridEXRow.Cells[DmucDichvuclsChitiet.Columns.TenChitietdichvu].Value, "") + ";";
									}
									else
									{
										SPs.DmucXoadanhmucDichvuclsChitiet(new int?(num)).Execute();
										gridEXRow.Delete();
										this._currentGRd.UpdateData();
										this._currentGRd.Refetch();
										this.dsTable.Select(DmucDichvuclsChitiet.Columns.IdChitietdichvu + "=" + num)[0].Delete();
										this.dsTable.AcceptChanges();
									}
								}
								if (Utility.DoTrim(text) != "")
								{
									Utility.ShowMsg("Một số dịch vụ chi tiết sau đã có chi tiết nên bạn không thể xóa\n" + text);
								}
							}
							this.dsTable.AcceptChanges();
						}
					}
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				this.ModifyCommand();
			}
		}

		// Token: 0x06001B04 RID: 6916 RVA: 0x00353C50 File Offset: 0x00351E50
		private void toolStripButton1_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001B05 RID: 6917 RVA: 0x00353C5C File Offset: 0x00351E5C
		private void frm_dmuc_dichvuCLS_chitiet_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				this.toolStripButton1.PerformClick();
			}
			if (e.KeyCode == Keys.F5)
			{
				this.Search();
			}
			if (e.Control && e.KeyCode == Keys.N)
			{
				this.cmdNew.PerformClick();
			}
			if (e.Control && e.KeyCode == Keys.E)
			{
				this.cmdEdit.PerformClick();
			}
			if (e.Control && e.KeyCode == Keys.D)
			{
				this.cmdDelete.PerformClick();
			}
		}

		// Token: 0x06001B06 RID: 6918 RVA: 0x00353D1C File Offset: 0x00351F1C
		private void cmdNew_Click(object sender, EventArgs e)
		{
			new frm_themmoi_dichvucls_chitiet
			{
				txtID = 
				{
					Text = "-1"
				},
				m_enAction = action.Insert,
				grdlistChitiet = this.grdChitiet,
				grdlist = this.grdServiceDetail,
				dtDataServiceDetail = this.dsTable,
				Service_ID = Utility.Int32Dbnull(this.txtLoaiDichvu.MyID, -1)
			}.ShowDialog();
			this.grdServiceDetail_SelectionChanged(this.grdServiceDetail, e);
			this.ModifyCommand();
		}

		// Token: 0x06001B07 RID: 6919 RVA: 0x00353DA4 File Offset: 0x00351FA4
		private void cmdEdit_Click(object sender, EventArgs e)
		{
			if (this._currentGRd != null && this._currentGRd.Name == this.grdServiceDetail.Name)
			{
				if (Utility.isValidGrid(this.grdServiceDetail))
				{
					frm_themmoi_dichvucls_chitiet frm_themmoi_dichvucls_chitiet = new frm_themmoi_dichvucls_chitiet();
					frm_themmoi_dichvucls_chitiet.txtID.Text = this.grdServiceDetail.GetValue(DmucDichvuclsChitiet.Columns.IdChitietdichvu).ToString();
					frm_themmoi_dichvucls_chitiet.m_enAction = action.Update;
					frm_themmoi_dichvucls_chitiet.grdlist = this.grdServiceDetail;
					frm_themmoi_dichvucls_chitiet.grdlistChitiet = this.grdChitiet;
					frm_themmoi_dichvucls_chitiet.dtDataServiceDetail = this.dsTable;
					if (this.grdServiceDetail.CurrentRow != null)
					{
						frm_themmoi_dichvucls_chitiet.drServiceDetail = Utility.FetchOnebyCondition(this.dsTable, DmucDichvuclsChitiet.Columns.IdChitietdichvu + "=" + this.v_ServiceDetail_Id);
					}
					frm_themmoi_dichvucls_chitiet.ShowDialog();
					this.grdServiceDetail_SelectionChanged(this.grdServiceDetail, e);
				}
			}
			else if (Utility.isValidGrid(this.grdChitiet))
			{
				frm_themmoi_dichvucls_chitiet frm_themmoi_dichvucls_chitiet = new frm_themmoi_dichvucls_chitiet();
				frm_themmoi_dichvucls_chitiet.txtID.Text = this.grdChitiet.GetValue(DmucDichvuclsChitiet.Columns.IdChitietdichvu).ToString();
				frm_themmoi_dichvucls_chitiet.m_enAction = action.Update;
				frm_themmoi_dichvucls_chitiet.grdlist = this.grdChitiet;
				frm_themmoi_dichvucls_chitiet.grdlistChitiet = this.grdChitiet;
				frm_themmoi_dichvucls_chitiet.dtDataServiceDetail = this.dsTable;
				if (this.grdChitiet.CurrentRow != null)
				{
					frm_themmoi_dichvucls_chitiet.drServiceDetail = Utility.FetchOnebyCondition(this.dsTable, DmucDichvuclsChitiet.Columns.IdChitietdichvu + "=" + this.v_ServiceDetail_Id);
				}
				frm_themmoi_dichvucls_chitiet.ShowDialog();
				this.grdServiceDetail_SelectionChanged(this.grdServiceDetail, e);
			}
			this.ModifyCommand();
		}

		// Token: 0x06001B08 RID: 6920 RVA: 0x00353F6C File Offset: 0x0035216C
		private void frm_dmuc_dichvuCLS_chitiet_Load(object sender, EventArgs e)
		{
			this.mylog.Trace("Load danh muc dung chung");
			DataTable dataTable = new Select().From(DmucChung.Schema).ExecuteDataSet().Tables[0];
			dataTable = new Select(new string[]
			{
				DmucChung.Columns.Ten
			}).From(DmucChung.Schema).ExecuteDataSet().Tables[0];
			this.InitData();
			this.Search();
			this.ModifyCommand();
		}

		// Token: 0x06001B09 RID: 6921 RVA: 0x00353FF0 File Offset: 0x003521F0
		private void toolStripButton2_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06001B0A RID: 6922 RVA: 0x00353FF4 File Offset: 0x003521F4
		private void cmdSaveAll_Click(object sender, EventArgs e)
		{
			try
			{
				if (Utility.AcceptQuestion("Bạn có muốn lưu toàn bộ thông tin này không", "Thông báo", true))
				{
					foreach (object obj in this.dsTable.DefaultView)
					{
						DataRowView dataRowView = (DataRowView)obj;
						new Update(DmucDichvuclsChitiet.Schema).Set(DmucDichvuclsChitiet.Columns.SttHthi).EqualTo(Utility.Int32Dbnull(dataRowView[DmucDichvuclsChitiet.Columns.SttHthi], 1)).Set(DmucDichvuclsChitiet.Columns.MaChitietdichvu).EqualTo(Utility.sDbnull(dataRowView[DmucDichvuclsChitiet.Columns.MaChitietdichvu], "")).Set(DmucDichvuclsChitiet.Columns.TenChitietdichvu).EqualTo(Utility.sDbnull(dataRowView[DmucDichvuclsChitiet.Columns.TenChitietdichvu], "")).Set(DmucDichvuclsChitiet.Columns.DonGia).EqualTo(Utility.DecimaltoDbnull(dataRowView[DmucDichvuclsChitiet.Columns.DonGia], 0)).Set(DmucDichvuclsChitiet.Columns.MaDonvitinh).EqualTo(Utility.DecimaltoDbnull(dataRowView[DmucDichvuclsChitiet.Columns.MaDonvitinh], 0)).Where(DmucDichvuclsChitiet.Columns.IdChitietdichvu).IsEqualTo(Utility.Int32Dbnull(dataRowView[DmucDichvuclsChitiet.Columns.IdChitietdichvu], -1)).Execute();
					}
					Utility.ShowMsg("Bạn thực hiện thành công", "Thông báo");
				}
			}
			catch (Exception)
			{
				this.ModifyCommand();
			}
		}

		// Token: 0x06001B0B RID: 6923 RVA: 0x003541C0 File Offset: 0x003523C0
		private void grdServiceDetail_FilterApplied(object sender, EventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x06001B0C RID: 6924 RVA: 0x003541CC File Offset: 0x003523CC
		private void grdServiceDetail_SelectionChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.grdServiceDetail.CurrentRow != null)
				{
					this.v_ServiceDetail_Id = Utility.Int32Dbnull(this.grdServiceDetail.CurrentRow.Cells[DmucDichvuclsChitiet.Columns.IdChitietdichvu].Value, -1);
					bool flag = Utility.sDbnull(this.grdServiceDetail.CurrentRow.Cells[DmucDichvuclsChitiet.Columns.CoChitiet].Value, "0") == "1";
					this.grdChitiet.Height = (flag ? 200 : 0);
					if (flag)
					{
						this.SearchDetail((long)this.v_ServiceDetail_Id);
					}
					this.ModifyCommand();
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06001B0D RID: 6925 RVA: 0x003542A4 File Offset: 0x003524A4
		private void toolStripButton3_Click(object sender, EventArgs e)
		{
			this.printPreviewDialog1.ShowDialog();
		}

		// Token: 0x06001B0E RID: 6926 RVA: 0x003542B4 File Offset: 0x003524B4
		private void grdServiceDetail_CellEdited(object sender, ColumnActionEventArgs e)
		{
			try
			{
				string value = this.grdServiceDetail.CurrentRow.Cells[DmucDichvuclsChitiet.Columns.MaChitietdichvu].Value.ToString();
				string obj = this.grdServiceDetail.CurrentRow.Cells[DmucDichvuclsChitiet.Columns.IdChitietdichvu].Value.ToString();
				new Update(DmucDichvuclsChitiet.Schema).Set(DmucDichvuclsChitiet.Columns.MaChitietdichvu).EqualTo(value).Where(DmucDichvuclsChitiet.Columns.IdChitietdichvu).IsEqualTo(Utility.Int32Dbnull(obj)).Execute();
				this.ModifyCommand();
			}
			catch (Exception ex)
			{
				this.ModifyCommand();
			}
		}

		// Token: 0x06001B0F RID: 6927 RVA: 0x0035437C File Offset: 0x0035257C
		private void grdServiceDetail_ApplyingFilter(object sender, CancelEventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x06001B10 RID: 6928 RVA: 0x00354388 File Offset: 0x00352588
		private void grdServiceDetail_CellUpdated(object sender, ColumnActionEventArgs e)
		{
			int num = Utility.Int32Dbnull(this.grdServiceDetail.GetValue(DmucDichvuclsChitiet.Columns.IdChitietdichvu));
			if (e.Column.Key == DmucDichvuclsChitiet.Columns.SttHthi)
			{
				new Update(DmucDichvuclsChitiet.Schema).Set(DmucDichvuclsChitiet.Columns.SttHthi).EqualTo(Utility.Int32Dbnull(this.grdServiceDetail.GetValue(DmucDichvuclsChitiet.Columns.SttHthi))).Set(DmucDichvuclsChitiet.Columns.NgaySua).EqualTo(globalVariables.SysDate).Set(DmucDichvuclsChitiet.Columns.NguoiSua).EqualTo(globalVariables.UserName).Where(DmucDichvuclsChitiet.Columns.IdChitietdichvu).IsEqualTo(Utility.Int32Dbnull(this.grdServiceDetail.GetValue(DmucDichvuclsChitiet.Columns.IdChitietdichvu))).Execute();
			}
			Utility.GotoNewRowJanus(this.grdServiceDetail, DmucDichvuclsChitiet.Columns.IdChitietdichvu, Utility.sDbnull(num));
		}

		// Token: 0x06001B11 RID: 6929 RVA: 0x00354478 File Offset: 0x00352678
		private void optTatca_CheckedChanged(object sender, EventArgs e)
		{
			this.Search();
		}

		// Token: 0x06001B12 RID: 6930 RVA: 0x00354482 File Offset: 0x00352682
		private void optHieuluc_CheckedChanged(object sender, EventArgs e)
		{
			this.Search();
		}

		// Token: 0x06001B13 RID: 6931 RVA: 0x0035448C File Offset: 0x0035268C
		private void optHethieuluc_CheckedChanged(object sender, EventArgs e)
		{
			this.Search();
		}

		// Token: 0x04002C1A RID: 11290
		private DataTable dsTable = new DataTable();

		// Token: 0x04002C1B RID: 11291
		private DataTable dsTableDetail = new DataTable();

		// Token: 0x04002C1C RID: 11292
		private string rowFilter = "1=1";

		// Token: 0x04002C1D RID: 11293
		private DataTable m_dtDichvuCLS = new DataTable();

		// Token: 0x04002C1E RID: 11294
		private Logger mylog = LogManager.GetLogger("frm_dmuc_dichvuCLS_chitiet");

		// Token: 0x04002C1F RID: 11295
		private bool hanchequyendanhmuc = false;

		// Token: 0x04002C20 RID: 11296
		private int v_ServiceDetail_Id = -1;

		// Token: 0x04002C21 RID: 11297
		private GridEX _currentGRd = null;
	}
}
