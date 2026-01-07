using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using MaskedTextBox;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.DANHMUC;
using VNS.Libs;
using VNS.UCs;

namespace VNS.HIS.UI.Forms.NGOAITRU
{
	// Token: 0x020000C9 RID: 201
	public partial class frm_KCB_Lapphieuhen_Tiemchung : Form
	{
		// Token: 0x060011A2 RID: 4514 RVA: 0x00223EB1 File Offset: 0x002220B1
		public frm_KCB_Lapphieuhen_Tiemchung()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.InitEvents();
		}

		// Token: 0x060011A3 RID: 4515 RVA: 0x00223EF4 File Offset: 0x002220F4
		private void InitEvents()
		{
			base.Load += this.frm_KCB_Lapphieuhen_Tiemchung_Load;
			base.KeyDown += this.frm_KCB_Lapphieuhen_Tiemchung_KeyDown;
			this.chkMuithu1.CheckedChanged += this._CheckedChanged;
			this.chkMuithu2.CheckedChanged += this._CheckedChanged;
			this.chkMuithu3.CheckedChanged += this._CheckedChanged;
			this.chkMuithu4.CheckedChanged += this._CheckedChanged;
			this.chkMuithu5.CheckedChanged += this._CheckedChanged;
			this.cmdSave.Click += this.cmdSave_Click;
			this.cmdExit.Click += this.cmdExit_Click;
			this.cmdPrint.Click += this.cmdPrint_Click;
			this.grdList.SelectionChanged += this.grdList_SelectionChanged;
			this.txtDichvuTiemchung._OnEnterMe += this.txtDichvuTiemchung__OnEnterMe;
			this.txtNguoitiem1._OnEnterMe += this.txtNguoitiem1__OnEnterMe;
			this.txtNguoitiem2._OnEnterMe += this.txtNguoitiem2__OnEnterMe;
			this.txtNguoitiem3._OnEnterMe += this.txtNguoitiem3__OnEnterMe;
			this.txtNguoitiem4._OnEnterMe += this.txtNguoitiem4__OnEnterMe;
			this.txtNguoitiem5._OnEnterMe += this.txtNguoitiem5__OnEnterMe;
			this.dtpNgayhen1.ValueChanged += this.datetime_ValueChanged;
			this.dtpNgayhen2.ValueChanged += this.datetime_ValueChanged;
			this.dtpNgayhen3.ValueChanged += this.datetime_ValueChanged;
			this.dtpNgayhen4.ValueChanged += this.datetime_ValueChanged;
			this.dtpNgayhen5.ValueChanged += this.datetime_ValueChanged;
			this.dtpNgaytiem1.ValueChanged += this.datetime_ValueChanged;
			this.dtpNgaytiem2.ValueChanged += this.datetime_ValueChanged;
			this.dtpNgaytiem3.ValueChanged += this.datetime_ValueChanged;
			this.dtpNgaytiem4.ValueChanged += this.datetime_ValueChanged;
			this.dtpNgaytiem5.ValueChanged += this.datetime_ValueChanged;
			this.mnuDelete.Click += this.mnuDelete_Click;
			this.txtDichvuTiemchung._OnShowData += this.txtDichvuTiemchung__OnShowData;
			this.chkMuihen.CheckedChanged += this.chkMuihen_CheckedChanged;
			this.cmdDatiem1.Click += this.Datiem_Click;
			this.cmdDatiem2.Click += this.Datiem_Click;
			this.cmdDatiem3.Click += this.Datiem_Click;
			this.cmdDatiem4.Click += this.Datiem_Click;
			this.cmdDatiem5.Click += this.Datiem_Click;
			this.cmdChuatiem1.Click += this.Chuatiem_Click;
			this.cmdChuatiem2.Click += this.Chuatiem_Click;
			this.cmdChuatiem3.Click += this.Chuatiem_Click;
			this.cmdChuatiem4.Click += this.Chuatiem_Click;
			this.cmdChuatiem5.Click += this.Chuatiem_Click;
			this.txtMaluotkham.KeyDown += this.txtMaluotkham_KeyDown;
			this.txttest._OnSaveAs += this.txttest__OnSaveAs;
			this.txttest._OnShowData += this.txttest__OnShowData;
		}

		// Token: 0x060011A4 RID: 4516 RVA: 0x00224300 File Offset: 0x00222500
		private void txttest__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txttest.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txttest.myCode;
				this.txttest.Init();
				this.txttest.SetCode(myCode);
				this.txttest.Focus();
			}
		}

		// Token: 0x060011A5 RID: 4517 RVA: 0x00224364 File Offset: 0x00222564
		private void txttest__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txttest.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txttest.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txttest.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = this.txttest.myCode;
					this.txttest.Init();
					this.txttest.SetCode(myCode);
					this.txttest.Focus();
				}
			}
		}

		// Token: 0x060011A6 RID: 4518 RVA: 0x00224400 File Offset: 0x00222600
		private void txtMaluotkham_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				string text = Utility.AutoFullPatientCode(Utility.DoTrim(this.txtMaluotkham.Text));
				this.objLuotkham = ReadOnlyRecord<KcbLuotkham>.FetchByID(text);
				this.txtMaluotkham.Text = text;
				if (this.objLuotkham == null)
				{
					this.Text = "Mời bạn nhập lại mã lượt khám đúng để tìm Bệnh nhân cần hẹn tiêm chủng";
					this.dsData.Clear();
					this.txtNguoitiem1.SetId(-1);
					this.txtNguoitiem2.SetId(-1);
					this.txtNguoitiem3.SetId(-1);
					this.txtNguoitiem4.SetId(-1);
					this.txtNguoitiem5.SetId(-1);
					this.chkMuithu1.Checked = (this.chkMuithu2.Checked = (this.chkMuithu3.Checked = (this.chkMuithu4.Checked = (this.chkMuithu5.Checked = false))));
					this.dtpNgayhen1.Value = (this.dtpNgayhen2.Value = (this.dtpNgayhen3.Value = (this.dtpNgayhen4.Value = (this.dtpNgayhen5.Value = (this.dtpNgaytiem1.Value = (this.dtpNgaytiem2.Value = (this.dtpNgaytiem3.Value = (this.dtpNgaytiem4.Value = (this.dtpNgaytiem5.Value = globalVariables.SysDate)))))))));
					this.cmdDatiem1.Enabled = (this.cmdDatiem2.Enabled = (this.cmdDatiem3.Enabled = (this.cmdDatiem4.Enabled = (this.cmdDatiem5.Enabled = (this.cmdChuatiem1.Enabled = (this.cmdChuatiem2.Enabled = (this.cmdChuatiem3.Enabled = (this.cmdChuatiem4.Enabled = (this.cmdChuatiem5.Enabled = false)))))))));
					this.txtMaluotkham.SelectAll();
					this.txtMaluotkham.Focus();
				}
				else
				{
					this.objBN = ReadOnlyRecord<KcbDanhsachBenhnhan>.FetchByID(this.objLuotkham.IdBenhnhan);
					this.Text = string.Format("Lập phiếu hẹn tiêm chủng cho Bệnh nhân {0} - {1}", this.objLuotkham.MaLuotkham, this.objBN.TenBenhnhan);
					this.Getdata();
				}
				this.chkMuithu1.Enabled = (this.chkMuithu2.Enabled = (this.chkMuithu3.Enabled = (this.chkMuithu4.Enabled = (this.chkMuithu5.Enabled = Utility.isValidGrid(this.grdList)))));
			}
		}

		// Token: 0x060011A7 RID: 4519 RVA: 0x00224704 File Offset: 0x00222904
		private void Chuatiem_Click(object sender, EventArgs e)
		{
			UIButton uibutton = sender as UIButton;
			if (uibutton.Name == this.cmdChuatiem1.Name)
			{
				DataRow[] array = this.dsData.Tables[1].Select("mui_thu=1 AND ma_loaidvu_tiemchung='" + this.txtDichvuTiemchung.myCode + "'");
				if (array.Length > 0)
				{
					array[0][KcbPhieuhenTiemchungChitiet.Columns.TrangThai] = 0;
					this.dsData.Tables[1].AcceptChanges();
					this.cmdChuatiem1.Enabled = false;
					this.cmdDatiem1.Enabled = !this.cmdChuatiem1.Enabled;
					this.chkMuithu1.Enabled = (this.txtNguoitiem1.Enabled = (this.dtpNgaytiem1.Enabled = (this.dtpNgayhen1.Enabled = true)));
				}
				else
				{
					this.cmdChuatiem1.Enabled = (this.cmdDatiem1.Enabled = false);
				}
			}
			else if (uibutton.Name == this.cmdChuatiem2.Name)
			{
				DataRow[] array = this.dsData.Tables[1].Select("mui_thu=2 AND ma_loaidvu_tiemchung='" + this.txtDichvuTiemchung.myCode + "'");
				if (array.Length > 0)
				{
					array[0][KcbPhieuhenTiemchungChitiet.Columns.TrangThai] = 0;
					this.dsData.Tables[1].AcceptChanges();
					this.cmdChuatiem2.Enabled = false;
					this.cmdDatiem2.Enabled = !this.cmdChuatiem2.Enabled;
					this.chkMuithu2.Enabled = (this.txtNguoitiem2.Enabled = (this.dtpNgaytiem2.Enabled = (this.dtpNgayhen2.Enabled = true)));
				}
				else
				{
					this.cmdChuatiem2.Enabled = (this.cmdDatiem2.Enabled = false);
				}
			}
			else if (uibutton.Name == this.cmdChuatiem3.Name)
			{
				DataRow[] array = this.dsData.Tables[1].Select("mui_thu=3 AND ma_loaidvu_tiemchung='" + this.txtDichvuTiemchung.myCode + "'");
				if (array.Length > 0)
				{
					array[0][KcbPhieuhenTiemchungChitiet.Columns.TrangThai] = 0;
					this.dsData.Tables[1].AcceptChanges();
					this.cmdChuatiem3.Enabled = false;
					this.cmdDatiem3.Enabled = !this.cmdChuatiem3.Enabled;
					this.chkMuithu3.Enabled = (this.txtNguoitiem3.Enabled = (this.dtpNgaytiem3.Enabled = (this.dtpNgayhen3.Enabled = true)));
				}
				else
				{
					this.cmdChuatiem3.Enabled = (this.cmdDatiem3.Enabled = false);
				}
			}
			else if (uibutton.Name == this.cmdChuatiem4.Name)
			{
				DataRow[] array = this.dsData.Tables[1].Select("mui_thu=4 AND ma_loaidvu_tiemchung='" + this.txtDichvuTiemchung.myCode + "'");
				if (array.Length > 0)
				{
					array[0][KcbPhieuhenTiemchungChitiet.Columns.TrangThai] = 0;
					this.dsData.Tables[1].AcceptChanges();
					this.cmdChuatiem4.Enabled = false;
					this.cmdDatiem4.Enabled = !this.cmdChuatiem4.Enabled;
					this.chkMuithu4.Enabled = (this.txtNguoitiem4.Enabled = (this.dtpNgaytiem4.Enabled = (this.dtpNgayhen4.Enabled = true)));
				}
				else
				{
					this.cmdChuatiem4.Enabled = (this.cmdDatiem1.Enabled = false);
				}
			}
			else if (uibutton.Name == this.cmdChuatiem5.Name)
			{
				DataRow[] array = this.dsData.Tables[1].Select("mui_thu=5 AND ma_loaidvu_tiemchung='" + this.txtDichvuTiemchung.myCode + "'");
				if (array.Length > 0)
				{
					array[0][KcbPhieuhenTiemchungChitiet.Columns.TrangThai] = 0;
					this.dsData.Tables[1].AcceptChanges();
					this.cmdChuatiem5.Enabled = false;
					this.cmdDatiem5.Enabled = !this.cmdChuatiem5.Enabled;
					this.chkMuithu5.Enabled = (this.txtNguoitiem5.Enabled = (this.dtpNgaytiem5.Enabled = (this.dtpNgayhen5.Enabled = true)));
				}
				else
				{
					this.cmdChuatiem5.Enabled = (this.cmdDatiem5.Enabled = false);
				}
			}
		}

		// Token: 0x060011A8 RID: 4520 RVA: 0x00224C84 File Offset: 0x00222E84
		private void Datiem_Click(object sender, EventArgs e)
		{
			UIButton uibutton = sender as UIButton;
			if (uibutton.Name == this.cmdDatiem1.Name)
			{
				DataRow[] array = this.dsData.Tables[1].Select("mui_thu=1 AND ma_loaidvu_tiemchung='" + this.txtDichvuTiemchung.myCode + "'");
				if (array.Length > 0)
				{
					array[0][KcbPhieuhenTiemchungChitiet.Columns.TrangThai] = 1;
					this.dsData.Tables[1].AcceptChanges();
					this.cmdChuatiem1.Enabled = true;
					this.cmdDatiem1.Enabled = !this.cmdChuatiem1.Enabled;
					this.txtNguoitiem1.Enabled = (this.dtpNgaytiem1.Enabled = (this.dtpNgayhen1.Enabled = false));
					this.chkMuithu1.Enabled = true;
				}
				else
				{
					this.cmdChuatiem1.Enabled = (this.cmdDatiem1.Enabled = false);
				}
			}
			else if (uibutton.Name == this.cmdDatiem2.Name)
			{
				DataRow[] array = this.dsData.Tables[1].Select("mui_thu=2 AND ma_loaidvu_tiemchung='" + this.txtDichvuTiemchung.myCode + "'");
				if (array.Length > 0)
				{
					array[0][KcbPhieuhenTiemchungChitiet.Columns.TrangThai] = 1;
					this.dsData.Tables[1].AcceptChanges();
					this.cmdChuatiem2.Enabled = true;
					this.cmdDatiem2.Enabled = !this.cmdChuatiem2.Enabled;
					this.txtNguoitiem2.Enabled = (this.dtpNgaytiem2.Enabled = (this.dtpNgayhen2.Enabled = false));
					this.chkMuithu2.Enabled = true;
				}
				else
				{
					this.cmdChuatiem2.Enabled = (this.cmdDatiem2.Enabled = false);
				}
			}
			else if (uibutton.Name == this.cmdDatiem3.Name)
			{
				DataRow[] array = this.dsData.Tables[1].Select("mui_thu=3 AND ma_loaidvu_tiemchung='" + this.txtDichvuTiemchung.myCode + "'");
				if (array.Length > 0)
				{
					array[0][KcbPhieuhenTiemchungChitiet.Columns.TrangThai] = 1;
					this.dsData.Tables[1].AcceptChanges();
					this.cmdChuatiem3.Enabled = true;
					this.cmdDatiem3.Enabled = !this.cmdChuatiem3.Enabled;
					this.dtpNgayhen3.Enabled = false;
					this.txtNguoitiem3.Enabled = (this.dtpNgaytiem3.Enabled = (this.dtpNgayhen3.Enabled = false));
					this.chkMuithu3.Enabled = true;
				}
				else
				{
					this.cmdChuatiem3.Enabled = (this.cmdDatiem3.Enabled = false);
				}
			}
			else if (uibutton.Name == this.cmdDatiem4.Name)
			{
				DataRow[] array = this.dsData.Tables[1].Select("mui_thu=4 AND ma_loaidvu_tiemchung='" + this.txtDichvuTiemchung.myCode + "'");
				if (array.Length > 0)
				{
					array[0][KcbPhieuhenTiemchungChitiet.Columns.TrangThai] = 1;
					this.dsData.Tables[1].AcceptChanges();
					this.cmdChuatiem4.Enabled = true;
					this.cmdDatiem4.Enabled = !this.cmdChuatiem4.Enabled;
					this.dtpNgayhen4.Enabled = false;
					this.txtNguoitiem4.Enabled = (this.dtpNgaytiem4.Enabled = (this.dtpNgayhen4.Enabled = false));
					this.chkMuithu4.Enabled = true;
				}
				else
				{
					this.cmdChuatiem4.Enabled = (this.cmdDatiem4.Enabled = false);
				}
			}
			else if (uibutton.Name == this.cmdDatiem5.Name)
			{
				DataRow[] array = this.dsData.Tables[1].Select("mui_thu=5 AND ma_loaidvu_tiemchung='" + this.txtDichvuTiemchung.myCode + "'");
				if (array.Length > 0)
				{
					array[0][KcbPhieuhenTiemchungChitiet.Columns.TrangThai] = 1;
					this.dsData.Tables[1].AcceptChanges();
					this.cmdChuatiem5.Enabled = true;
					this.cmdDatiem5.Enabled = !this.cmdChuatiem5.Enabled;
					this.dtpNgayhen5.Enabled = false;
					this.txtNguoitiem5.Enabled = (this.dtpNgaytiem5.Enabled = (this.dtpNgayhen5.Enabled = false));
					this.chkMuithu5.Enabled = true;
				}
				else
				{
					this.cmdChuatiem5.Enabled = (this.cmdDatiem5.Enabled = false);
				}
			}
		}

		// Token: 0x060011A9 RID: 4521 RVA: 0x0022521F File Offset: 0x0022341F
		private void grdList_SelectionChanged(object sender, EventArgs e)
		{
			this.LoadDetails();
		}

		// Token: 0x060011AA RID: 4522 RVA: 0x0022522C File Offset: 0x0022342C
		private void chkMuihen_CheckedChanged(object sender, EventArgs e)
		{
			this.txtSongay.Enabled = this.chkMuihen.Checked;
			int num = (int)Utility.DecimaltoDbnull(this.txtSongay.Text, 0);
			if (this.chkMuihen.Checked)
			{
				this.AllowedChangedEvents = false;
				this.dtpNgayhen2.Value = this.dtpNgayhen1.Value.AddDays((double)num);
				this.dtpNgayhen3.Value = this.dtpNgayhen2.Value.AddDays((double)num);
				this.dtpNgayhen4.Value = this.dtpNgayhen3.Value.AddDays((double)num);
				this.dtpNgayhen5.Value = this.dtpNgayhen4.Value.AddDays((double)num);
				this.AllowedChangedEvents = true;
			}
		}

		// Token: 0x060011AB RID: 4523 RVA: 0x00225318 File Offset: 0x00223518
		private void txtDichvuTiemchung__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtDichvuTiemchung.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtDichvuTiemchung.myCode;
				this.txtDichvuTiemchung.Init();
				this.txtDichvuTiemchung.SetCode(myCode);
				this.txtDichvuTiemchung.Focus();
			}
		}

		// Token: 0x060011AC RID: 4524 RVA: 0x0022537C File Offset: 0x0022357C
		private void mnuDelete_Click(object sender, EventArgs e)
		{
			if (this.objLuotkham != null && Utility.isValidGrid(this.grdList))
			{
				string text = "";
				if (Utility.AcceptQuestion(string.Format("Bạn có chắc chắn muốn xóa phiếu hẹn tiêm chủng cho dịch vụ {0} hay không?", Utility.getValueOfGridCell(this.grdList, "ten_loaidvu_tiemchung")), "Xác nhận xóa", true))
				{
					long num = Utility.Int64Dbnull(Utility.getValueOfGridCell(this.grdList, KcbPhieuhenTiemchung.Columns.Id), -1);
					ActionResult actionResult = KCB_TIEMCHUNG.Xoaphieuhen(num, ref text);
					if (actionResult == ActionResult.Success)
					{
						DataRow[] array = this.dsData.Tables[0].Select(KcbPhieuhenTiemchung.Columns.Id + "=" + num);
						if (array.Length > 0)
						{
							this.dsData.Tables[0].Rows.Remove(array[0]);
						}
						array = this.dsData.Tables[1].Select(KcbPhieuhenTiemchung.Columns.Id + "=" + num);
						int num2 = array.Length;
						int num3 = 0;
						foreach (object obj in this.dsData.Tables[1].Rows)
						{
							DataRow dataRow = (DataRow)obj;
							if (dataRow[KcbPhieuhenTiemchung.Columns.Id].ToString() == num.ToString())
							{
								num3++;
								this.dsData.Tables[1].Rows.Remove(dataRow);
								this.dsData.Tables[1].AcceptChanges();
							}
							if (num3 >= num2)
							{
								break;
							}
						}
						this.chkMuithu1.Enabled = (this.chkMuithu2.Enabled = (this.chkMuithu3.Enabled = (this.chkMuithu4.Enabled = (this.chkMuithu5.Enabled = Utility.isValidGrid(this.grdList)))));
					}
				}
			}
		}

		// Token: 0x060011AD RID: 4525 RVA: 0x002255F4 File Offset: 0x002237F4
		private void datetime_ValueChanged(object sender, EventArgs e)
		{
			if (this.AllowedChangedEvents && this.objLuotkham != null && Utility.isValidGrid(this.grdList))
			{
				DateTimePicker dateTimePicker = sender as DateTimePicker;
				if (dateTimePicker.Name == this.dtpNgayhen1.Name)
				{
					DataRow[] array = this.dsData.Tables[1].Select("mui_thu=1 AND ma_loaidvu_tiemchung='" + this.txtDichvuTiemchung.myCode + "'");
					if (array.Length > 0)
					{
						array[0][KcbPhieuhenTiemchungChitiet.Columns.NgayHen] = dateTimePicker.Value;
						array[0]["sngay_hen"] = dateTimePicker.Text;
						this.dsData.Tables[1].AcceptChanges();
					}
				}
				else if (dateTimePicker.Name == this.dtpNgayhen2.Name)
				{
					DataRow[] array = this.dsData.Tables[1].Select("mui_thu=2 AND ma_loaidvu_tiemchung='" + this.txtDichvuTiemchung.myCode + "'");
					if (array.Length > 0)
					{
						array[0][KcbPhieuhenTiemchungChitiet.Columns.NgayHen] = dateTimePicker.Value;
						array[0]["sngay_hen"] = dateTimePicker.Text;
						this.dsData.Tables[1].AcceptChanges();
					}
				}
				else if (dateTimePicker.Name == this.dtpNgayhen3.Name)
				{
					DataRow[] array = this.dsData.Tables[1].Select("mui_thu=3 AND ma_loaidvu_tiemchung='" + this.txtDichvuTiemchung.myCode + "'");
					if (array.Length > 0)
					{
						array[0][KcbPhieuhenTiemchungChitiet.Columns.NgayHen] = dateTimePicker.Value;
						array[0]["sngay_hen"] = dateTimePicker.Text;
						this.dsData.Tables[1].AcceptChanges();
					}
				}
				else if (dateTimePicker.Name == this.dtpNgayhen4.Name)
				{
					DataRow[] array = this.dsData.Tables[1].Select("mui_thu=4 AND ma_loaidvu_tiemchung='" + this.txtDichvuTiemchung.myCode + "'");
					if (array.Length > 0)
					{
						array[0][KcbPhieuhenTiemchungChitiet.Columns.NgayHen] = dateTimePicker.Value;
						array[0]["sngay_hen"] = dateTimePicker.Text;
						this.dsData.Tables[1].AcceptChanges();
					}
				}
				else if (dateTimePicker.Name == this.dtpNgayhen5.Name)
				{
					DataRow[] array = this.dsData.Tables[1].Select("mui_thu=5 AND ma_loaidvu_tiemchung='" + this.txtDichvuTiemchung.myCode + "'");
					if (array.Length > 0)
					{
						array[0][KcbPhieuhenTiemchungChitiet.Columns.NgayHen] = dateTimePicker.Value;
						array[0]["sngay_hen"] = dateTimePicker.Text;
						this.dsData.Tables[1].AcceptChanges();
					}
				}
				else if (dateTimePicker.Name == this.dtpNgaytiem1.Name)
				{
					DataRow[] array = this.dsData.Tables[1].Select("mui_thu=1 AND ma_loaidvu_tiemchung='" + this.txtDichvuTiemchung.myCode + "'");
					if (array.Length > 0)
					{
						array[0][KcbPhieuhenTiemchungChitiet.Columns.NgayTiem] = dateTimePicker.Value;
						array[0]["sngay_tiem"] = dateTimePicker.Text;
						this.dsData.Tables[1].AcceptChanges();
					}
				}
				else if (dateTimePicker.Name == this.dtpNgaytiem2.Name)
				{
					DataRow[] array = this.dsData.Tables[1].Select("mui_thu=2 AND ma_loaidvu_tiemchung='" + this.txtDichvuTiemchung.myCode + "'");
					if (array.Length > 0)
					{
						array[0][KcbPhieuhenTiemchungChitiet.Columns.NgayTiem] = dateTimePicker.Value;
						array[0]["sngay_tiem"] = dateTimePicker.Text;
						this.dsData.Tables[1].AcceptChanges();
					}
				}
				else if (dateTimePicker.Name == this.dtpNgaytiem3.Name)
				{
					DataRow[] array = this.dsData.Tables[1].Select("mui_thu=3 AND ma_loaidvu_tiemchung='" + this.txtDichvuTiemchung.myCode + "'");
					if (array.Length > 0)
					{
						array[0][KcbPhieuhenTiemchungChitiet.Columns.NgayTiem] = dateTimePicker.Value;
						array[0]["sngay_tiem"] = dateTimePicker.Text;
						this.dsData.Tables[1].AcceptChanges();
					}
				}
				else if (dateTimePicker.Name == this.dtpNgaytiem4.Name)
				{
					DataRow[] array = this.dsData.Tables[1].Select("mui_thu=4 AND ma_loaidvu_tiemchung='" + this.txtDichvuTiemchung.myCode + "'");
					if (array.Length > 0)
					{
						array[0][KcbPhieuhenTiemchungChitiet.Columns.NgayTiem] = dateTimePicker.Value;
						array[0]["sngay_tiem"] = dateTimePicker.Text;
						this.dsData.Tables[1].AcceptChanges();
					}
				}
				else if (dateTimePicker.Name == this.dtpNgaytiem5.Name)
				{
					DataRow[] array = this.dsData.Tables[1].Select("mui_thu=5 AND ma_loaidvu_tiemchung='" + this.txtDichvuTiemchung.myCode + "'");
					if (array.Length > 0)
					{
						array[0][KcbPhieuhenTiemchungChitiet.Columns.NgayTiem] = dateTimePicker.Value;
						array[0]["sngay_tiem"] = dateTimePicker.Text;
						this.dsData.Tables[1].AcceptChanges();
					}
				}
			}
		}

		// Token: 0x060011AE RID: 4526 RVA: 0x00225CDC File Offset: 0x00223EDC
		private void txtNguoitiem1__OnEnterMe()
		{
			DataRow[] array = this.dsData.Tables[1].Select("mui_thu=1 AND ma_loaidvu_tiemchung='" + this.txtDichvuTiemchung.myCode + "'");
			if (this.objLuotkham != null && Utility.Int32Dbnull(this.txtNguoitiem1.MyID, -1) > 0 && array.Length > 0)
			{
				array[0][KcbPhieuhenTiemchungChitiet.Columns.NguoiTiem] = this.txtNguoitiem1.MyID;
				this.dsData.Tables[1].AcceptChanges();
			}
		}

		// Token: 0x060011AF RID: 4527 RVA: 0x00225D80 File Offset: 0x00223F80
		private void txtNguoitiem2__OnEnterMe()
		{
			DataRow[] array = this.dsData.Tables[1].Select("mui_thu=2 AND ma_loaidvu_tiemchung='" + this.txtDichvuTiemchung.myCode + "'");
			if (this.objLuotkham != null && Utility.Int32Dbnull(this.txtNguoitiem2.MyID, -1) > 0 && array.Length > 0)
			{
				array[0][KcbPhieuhenTiemchungChitiet.Columns.NguoiTiem] = this.txtNguoitiem2.MyID;
				this.dsData.Tables[1].AcceptChanges();
			}
		}

		// Token: 0x060011B0 RID: 4528 RVA: 0x00225E24 File Offset: 0x00224024
		private void txtNguoitiem3__OnEnterMe()
		{
			DataRow[] array = this.dsData.Tables[1].Select("mui_thu=3 AND ma_loaidvu_tiemchung='" + this.txtDichvuTiemchung.myCode + "'");
			if (this.objLuotkham != null && Utility.Int32Dbnull(this.txtNguoitiem3.MyID, -1) > 0 && array.Length > 0)
			{
				array[0][KcbPhieuhenTiemchungChitiet.Columns.NguoiTiem] = this.txtNguoitiem3.MyID;
				this.dsData.Tables[1].AcceptChanges();
			}
		}

		// Token: 0x060011B1 RID: 4529 RVA: 0x00225EC8 File Offset: 0x002240C8
		private void txtNguoitiem4__OnEnterMe()
		{
			DataRow[] array = this.dsData.Tables[1].Select("mui_thu=4 AND ma_loaidvu_tiemchung='" + this.txtDichvuTiemchung.myCode + "'");
			if (this.objLuotkham != null && Utility.Int32Dbnull(this.txtNguoitiem4.MyID, -1) > 0 && array.Length > 0)
			{
				array[0][KcbPhieuhenTiemchungChitiet.Columns.NguoiTiem] = this.txtNguoitiem4.MyID;
				this.dsData.Tables[1].AcceptChanges();
			}
		}

		// Token: 0x060011B2 RID: 4530 RVA: 0x00225F6C File Offset: 0x0022416C
		private void txtNguoitiem5__OnEnterMe()
		{
			DataRow[] array = this.dsData.Tables[1].Select("mui_thu=5 AND ma_loaidvu_tiemchung='" + this.txtDichvuTiemchung.myCode + "'");
			if (this.objLuotkham != null && Utility.Int32Dbnull(this.txtNguoitiem5.MyID, -1) > 0 && array.Length > 0)
			{
				array[0][KcbPhieuhenTiemchungChitiet.Columns.NguoiTiem] = this.txtNguoitiem5.MyID;
				this.dsData.Tables[1].AcceptChanges();
			}
		}

		// Token: 0x060011B3 RID: 4531 RVA: 0x00226010 File Offset: 0x00224210
		private void txtDichvuTiemchung__OnEnterMe()
		{
			if (this.objLuotkham != null && !(this.txtDichvuTiemchung.myCode == "-1"))
			{
				if (this.dsData.Tables[0].Select(KcbPhieuhenTiemchung.Columns.MaLoaidvuTiemchung + "='" + this.txtDichvuTiemchung.myCode + "'").Length > 0)
				{
					Utility.GotoNewRowJanus(this.grdList, KcbPhieuhenTiemchung.Columns.MaLoaidvuTiemchung, this.txtDichvuTiemchung.myCode);
					this.LoadDetails();
				}
				else
				{
					KcbPhieuhenTiemchung kcbPhieuhenTiemchung = new KcbPhieuhenTiemchung();
					kcbPhieuhenTiemchung.IdBenhnhan = this.objLuotkham.IdBenhnhan;
					kcbPhieuhenTiemchung.MaLuotkham = this.objLuotkham.MaLuotkham;
					kcbPhieuhenTiemchung.MaLoaidvuTiemchung = this.txtDichvuTiemchung.myCode;
					kcbPhieuhenTiemchung.NgayTao = globalVariables.SysDate;
					kcbPhieuhenTiemchung.NguoiTao = globalVariables.UserName;
					kcbPhieuhenTiemchung.IsNew = true;
					kcbPhieuhenTiemchung.Save();
					DataRow dataRow = this.dsData.Tables[0].NewRow();
					dataRow[KcbPhieuhenTiemchung.Columns.Id] = kcbPhieuhenTiemchung.Id;
					dataRow[KcbPhieuhenTiemchung.Columns.IdBenhnhan] = this.objLuotkham.IdBenhnhan;
					dataRow[KcbPhieuhenTiemchung.Columns.MaLuotkham] = this.objLuotkham.MaLuotkham;
					dataRow[KcbPhieuhenTiemchung.Columns.MaLoaidvuTiemchung] = this.txtDichvuTiemchung.myCode;
					dataRow["ten_loaidvu_tiemchung"] = this.txtDichvuTiemchung.Text;
					dataRow[KcbPhieuhenTiemchung.Columns.NgayTao] = globalVariables.SysDate;
					dataRow[KcbPhieuhenTiemchung.Columns.NguoiTao] = globalVariables.UserName;
					this.dsData.Tables[0].Rows.Add(dataRow);
					this.dsData.AcceptChanges();
					Utility.GotoNewRowJanus(this.grdList, KcbPhieuhenTiemchung.Columns.MaLoaidvuTiemchung, this.txtDichvuTiemchung.myCode);
					this.LoadDetails();
				}
				this.chkMuithu1.Enabled = (this.chkMuithu2.Enabled = (this.chkMuithu3.Enabled = (this.chkMuithu4.Enabled = (this.chkMuithu5.Enabled = Utility.isValidGrid(this.grdList)))));
			}
		}

		// Token: 0x060011B4 RID: 4532 RVA: 0x00226360 File Offset: 0x00224560
		private void LoadDetails()
		{
			try
			{
				if (Utility.isValidGrid(this.grdList))
				{
					string valueFromGridColumn = Utility.GetValueFromGridColumn(this.grdList, KcbPhieuhenTiemchungChitiet.Columns.Id);
					this.chkMuithu1.Enabled = (this.chkMuithu2.Enabled = (this.chkMuithu3.Enabled = (this.chkMuithu4.Enabled = (this.chkMuithu5.Enabled = Utility.isValidGrid(this.grdList)))));
					this.txtDichvuTiemchung.SetCode(Utility.GetValueFromGridColumn(this.grdList, KcbPhieuhenTiemchung.Columns.MaLoaidvuTiemchung));
					DataRow[] array = this.dsData.Tables[1].Select("id='" + valueFromGridColumn + "'");
					if (array.Length > 0)
					{
						IEnumerable<DataRow> source = from p in array.AsEnumerable<DataRow>()
						where Utility.sDbnull(p[KcbPhieuhenTiemchungChitiet.Columns.MuiThu], "0") == "1"
						select p;
						if (source.Any<DataRow>())
						{
							this.chkMuithu1.Checked = true;
							this.dtpNgayhen1.Text = Utility.sDbnull(source.FirstOrDefault<DataRow>()["sngay_hen"]);
							this.txtNguoitiem1.SetId(source.FirstOrDefault<DataRow>()["nguoi_tiem"]);
							this.dtpNgaytiem1.Text = Utility.sDbnull(source.FirstOrDefault<DataRow>()["sngay_tiem"]);
							this.cmdDatiem1.Enabled = (source.FirstOrDefault<DataRow>()[KcbPhieuhenTiemchungChitiet.Columns.TrangThai].ToString() == "0");
							this.cmdChuatiem1.Enabled = !this.cmdDatiem1.Enabled;
							this.chkMuithu1.Enabled = this.cmdDatiem1.Enabled;
						}
						else
						{
							this.chkMuithu1.Checked = false;
							this.dtpNgayhen1.Value = globalVariables.SysDate;
							this.txtNguoitiem1.Enabled = true;
							this.txtNguoitiem1.SetId(-1);
							this.dtpNgaytiem1.Value = globalVariables.SysDate;
							this.chkMuithu1.Enabled = (this.cmdDatiem1.Enabled = (this.cmdChuatiem1.Enabled = false));
						}
						this.dtpNgayhen1.Enabled = (!source.Any<DataRow>() || Utility.ByteDbnull(source.FirstOrDefault<DataRow>()[KcbPhieuhenTiemchungChitiet.Columns.TrangThai]) <= 0);
						source = from p in array.AsEnumerable<DataRow>()
						where Utility.sDbnull(p[KcbPhieuhenTiemchungChitiet.Columns.MuiThu], "0") == "2"
						select p;
						if (source.Any<DataRow>())
						{
							this.chkMuithu2.Checked = true;
							this.dtpNgayhen2.Text = Utility.sDbnull(source.FirstOrDefault<DataRow>()["sngay_hen"]);
							this.txtNguoitiem2.SetId(source.FirstOrDefault<DataRow>()["nguoi_tiem"]);
							this.dtpNgaytiem2.Text = Utility.sDbnull(source.FirstOrDefault<DataRow>()["sngay_tiem"]);
							this.cmdDatiem2.Enabled = (source.FirstOrDefault<DataRow>()[KcbPhieuhenTiemchungChitiet.Columns.TrangThai].ToString() == "0");
							this.cmdChuatiem2.Enabled = !this.cmdDatiem2.Enabled;
							this.chkMuithu2.Enabled = this.cmdDatiem2.Enabled;
						}
						else
						{
							this.chkMuithu2.Checked = false;
							this.dtpNgayhen2.Value = globalVariables.SysDate;
							this.txtNguoitiem2.SetId(-1);
							this.txtNguoitiem2.Enabled = true;
							this.dtpNgaytiem2.Value = globalVariables.SysDate;
							this.chkMuithu2.Enabled = true;
							this.cmdDatiem2.Enabled = (this.cmdChuatiem2.Enabled = false);
						}
						this.dtpNgayhen2.Enabled = (!source.Any<DataRow>() || Utility.ByteDbnull(source.FirstOrDefault<DataRow>()[KcbPhieuhenTiemchungChitiet.Columns.TrangThai]) <= 0);
						source = from p in array.AsEnumerable<DataRow>()
						where Utility.sDbnull(p[KcbPhieuhenTiemchungChitiet.Columns.MuiThu], "0") == "3"
						select p;
						if (source.Any<DataRow>())
						{
							this.chkMuithu3.Checked = true;
							this.dtpNgayhen3.Text = Utility.sDbnull(source.FirstOrDefault<DataRow>()["sngay_hen"]);
							this.txtNguoitiem3.SetId(source.FirstOrDefault<DataRow>()["nguoi_tiem"]);
							this.dtpNgaytiem3.Text = Utility.sDbnull(source.FirstOrDefault<DataRow>()["sngay_tiem"]);
							this.cmdDatiem3.Enabled = (source.FirstOrDefault<DataRow>()[KcbPhieuhenTiemchungChitiet.Columns.TrangThai].ToString() == "0");
							this.cmdChuatiem3.Enabled = !this.cmdDatiem3.Enabled;
							this.chkMuithu3.Enabled = this.cmdDatiem3.Enabled;
						}
						else
						{
							this.chkMuithu3.Checked = false;
							this.dtpNgayhen3.Value = globalVariables.SysDate;
							this.txtNguoitiem3.SetId(-1);
							this.txtNguoitiem3.Enabled = true;
							this.dtpNgaytiem3.Value = globalVariables.SysDate;
							this.chkMuithu3.Enabled = true;
							this.cmdDatiem3.Enabled = (this.cmdChuatiem2.Enabled = false);
						}
						this.dtpNgayhen3.Enabled = (!source.Any<DataRow>() || Utility.ByteDbnull(source.FirstOrDefault<DataRow>()[KcbPhieuhenTiemchungChitiet.Columns.TrangThai]) <= 0);
						source = from p in array.AsEnumerable<DataRow>()
						where Utility.sDbnull(p[KcbPhieuhenTiemchungChitiet.Columns.MuiThu], "0") == "4"
						select p;
						if (source.Any<DataRow>())
						{
							this.chkMuithu4.Checked = true;
							this.dtpNgayhen4.Text = Utility.sDbnull(source.FirstOrDefault<DataRow>()["sngay_hen"]);
							this.txtNguoitiem4.SetId(source.FirstOrDefault<DataRow>()["nguoi_tiem"]);
							this.dtpNgaytiem4.Text = Utility.sDbnull(source.FirstOrDefault<DataRow>()["sngay_tiem"]);
							this.cmdDatiem4.Enabled = (source.FirstOrDefault<DataRow>()[KcbPhieuhenTiemchungChitiet.Columns.TrangThai].ToString() == "0");
							this.cmdChuatiem4.Enabled = !this.cmdDatiem4.Enabled;
							this.chkMuithu4.Enabled = this.cmdDatiem4.Enabled;
						}
						else
						{
							this.chkMuithu4.Checked = false;
							this.dtpNgayhen4.Value = globalVariables.SysDate;
							this.txtNguoitiem4.SetId(-1);
							this.txtNguoitiem4.Enabled = true;
							this.dtpNgaytiem4.Value = globalVariables.SysDate;
							this.chkMuithu4.Enabled = true;
							this.cmdDatiem4.Enabled = (this.cmdChuatiem4.Enabled = false);
						}
						this.dtpNgayhen4.Enabled = (!source.Any<DataRow>() || Utility.ByteDbnull(source.FirstOrDefault<DataRow>()[KcbPhieuhenTiemchungChitiet.Columns.TrangThai]) <= 0);
						source = from p in array.AsEnumerable<DataRow>()
						where Utility.sDbnull(p[KcbPhieuhenTiemchungChitiet.Columns.MuiThu], "0") == "5"
						select p;
						if (source.Any<DataRow>())
						{
							this.chkMuithu5.Checked = true;
							this.dtpNgayhen5.Text = Utility.sDbnull(source.FirstOrDefault<DataRow>()["sngay_hen"]);
							this.txtNguoitiem5.SetId(source.FirstOrDefault<DataRow>()["nguoi_tiem"]);
							this.dtpNgaytiem5.Text = Utility.sDbnull(source.FirstOrDefault<DataRow>()["sngay_tiem"]);
							this.cmdDatiem5.Enabled = (source.FirstOrDefault<DataRow>()[KcbPhieuhenTiemchungChitiet.Columns.TrangThai].ToString() == "0");
							this.cmdChuatiem5.Enabled = !this.cmdDatiem5.Enabled;
							this.chkMuithu5.Enabled = this.cmdDatiem5.Enabled;
						}
						else
						{
							this.chkMuithu5.Checked = false;
							this.dtpNgayhen5.Value = globalVariables.SysDate;
							this.txtNguoitiem5.SetId(-1);
							this.txtNguoitiem5.Enabled = true;
							this.dtpNgaytiem5.Value = globalVariables.SysDate;
							this.chkMuithu5.Enabled = true;
							this.cmdDatiem5.Enabled = (this.cmdChuatiem5.Enabled = false);
						}
						this.dtpNgayhen5.Enabled = (!source.Any<DataRow>() || Utility.ByteDbnull(source.FirstOrDefault<DataRow>()[KcbPhieuhenTiemchungChitiet.Columns.TrangThai]) <= 0);
					}
					else
					{
						this.ResetView();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x060011B5 RID: 4533 RVA: 0x00226D14 File Offset: 0x00224F14
		private void ResetView()
		{
			this.chkMuithu1.Checked = false;
			this.chkMuithu2.Checked = false;
			this.chkMuithu3.Checked = false;
			this.chkMuithu4.Checked = false;
			this.chkMuithu5.Checked = false;
			this.dtpNgayhen1.Value = (this.dtpNgayhen2.Value = (this.dtpNgayhen3.Value = (this.dtpNgayhen4.Value = (this.dtpNgayhen5.Value = globalVariables.SysDate))));
			this.cmdDatiem1.Enabled = (this.cmdChuatiem1.Enabled = (this.txtNguoitiem1.Enabled = (this.dtpNgaytiem1.Enabled = (this.cmdDatiem2.Enabled = (this.cmdChuatiem2.Enabled = (this.txtNguoitiem2.Enabled = (this.dtpNgaytiem2.Enabled = (this.cmdDatiem3.Enabled = (this.cmdChuatiem3.Enabled = (this.txtNguoitiem3.Enabled = (this.dtpNgaytiem3.Enabled = (this.cmdDatiem4.Enabled = (this.cmdChuatiem4.Enabled = (this.txtNguoitiem4.Enabled = (this.dtpNgaytiem4.Enabled = (this.cmdDatiem5.Enabled = (this.cmdChuatiem5.Enabled = (this.txtNguoitiem5.Enabled = (this.dtpNgaytiem5.Enabled = false)))))))))))))))))));
		}

		// Token: 0x060011B6 RID: 4534 RVA: 0x00226EDA File Offset: 0x002250DA
		private void cmdPrint_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060011B7 RID: 4535 RVA: 0x00226EDD File Offset: 0x002250DD
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060011B8 RID: 4536 RVA: 0x00226F4C File Offset: 0x0022514C
		private void cmdSave_Click(object sender, EventArgs e)
		{
			try
			{
				this.cmdSave.Enabled = false;
				Utility.SetMsg(this.lblMsg, "", false);
				bool flag = !this.chkMuithu1.Checked && !this.chkMuithu2.Checked && !this.chkMuithu3.Checked && !this.chkMuithu4.Checked && !this.chkMuithu5.Checked;
				if (flag && Utility.isValidGrid(this.grdList))
				{
					Utility.ShowMsg("Bạn phải chọn ít nhất một mũi hẹn tiêm chủng. Nếu muốn xóa dịch vụ hẹn tiêm chủng, bạn nháy chuột phải vào lưới danh sách và chọn mục Xóa");
				}
				else if (this.objLuotkham != null && Utility.isValidGrid(this.grdList) && !flag)
				{
					List<KcbPhieuhenTiemchungChitiet> list = new List<KcbPhieuhenTiemchungChitiet>();
					List<long> list2 = new List<long>();
					foreach (object obj in this.dsData.Tables[1].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						if (dataRow[KcbPhieuhenTiemchungChitiet.Columns.IdChitiet].ToString() == "-1")
						{
							KcbPhieuhenTiemchungChitiet kcbPhieuhenTiemchungChitiet = new KcbPhieuhenTiemchungChitiet();
							kcbPhieuhenTiemchungChitiet.IsNew = true;
							kcbPhieuhenTiemchungChitiet.Id = Utility.Int64Dbnull(dataRow[KcbPhieuhenTiemchungChitiet.Columns.Id]);
							kcbPhieuhenTiemchungChitiet.MuiThu = Utility.ByteDbnull(dataRow[KcbPhieuhenTiemchungChitiet.Columns.MuiThu]);
							kcbPhieuhenTiemchungChitiet.NgayHen = (DateTime)dataRow[KcbPhieuhenTiemchungChitiet.Columns.NgayHen];
							kcbPhieuhenTiemchungChitiet.NguoiTiem = new short?(Utility.Int16Dbnull(dataRow[KcbPhieuhenTiemchungChitiet.Columns.NguoiTiem]));
							if (dataRow[KcbPhieuhenTiemchungChitiet.Columns.NgayTiem] == DBNull.Value)
							{
								kcbPhieuhenTiemchungChitiet.NgayTiem = null;
							}
							else
							{
								kcbPhieuhenTiemchungChitiet.NgayTiem = new DateTime?((DateTime)dataRow[KcbPhieuhenTiemchungChitiet.Columns.NgayTiem]);
							}
							kcbPhieuhenTiemchungChitiet.TrangThai = Utility.ByteDbnull(dataRow[KcbPhieuhenTiemchungChitiet.Columns.TrangThai]);
							kcbPhieuhenTiemchungChitiet.GhiChu = "";
							list.Add(kcbPhieuhenTiemchungChitiet);
						}
						else if (dataRow["del"].ToString() == "1")
						{
							list2.Add((long)dataRow[KcbPhieuhenTiemchungChitiet.Columns.IdChitiet]);
						}
						else
						{
							KcbPhieuhenTiemchungChitiet kcbPhieuhenTiemchungChitiet = ReadOnlyRecord<KcbPhieuhenTiemchungChitiet>.FetchByID(dataRow[KcbPhieuhenTiemchungChitiet.Columns.IdChitiet].ToString());
							kcbPhieuhenTiemchungChitiet.IsNew = false;
							kcbPhieuhenTiemchungChitiet.Id = Utility.Int64Dbnull(dataRow[KcbPhieuhenTiemchungChitiet.Columns.Id]);
							kcbPhieuhenTiemchungChitiet.MuiThu = Utility.ByteDbnull(dataRow[KcbPhieuhenTiemchungChitiet.Columns.MuiThu]);
							kcbPhieuhenTiemchungChitiet.NgayHen = (DateTime)dataRow[KcbPhieuhenTiemchungChitiet.Columns.NgayHen];
							kcbPhieuhenTiemchungChitiet.NguoiTiem = new short?(Utility.Int16Dbnull(dataRow[KcbPhieuhenTiemchungChitiet.Columns.NguoiTiem]));
							if (dataRow[KcbPhieuhenTiemchungChitiet.Columns.NgayTiem] == DBNull.Value)
							{
								kcbPhieuhenTiemchungChitiet.NgayTiem = null;
							}
							else
							{
								kcbPhieuhenTiemchungChitiet.NgayTiem = new DateTime?((DateTime)dataRow[KcbPhieuhenTiemchungChitiet.Columns.NgayTiem]);
							}
							kcbPhieuhenTiemchungChitiet.TrangThai = Utility.ByteDbnull(dataRow[KcbPhieuhenTiemchungChitiet.Columns.TrangThai]);
							kcbPhieuhenTiemchungChitiet.GhiChu = "";
							list.Add(kcbPhieuhenTiemchungChitiet);
						}
					}
					string message = "";
					ActionResult actionResult = KCB_TIEMCHUNG.CapnhatPhieuhen(list, list2, ref message);
					if (actionResult != ActionResult.Success)
					{
						Utility.SetMsg(this.lblMsg, "Lỗi khi cập nhật phiếu hẹn tiêm chủng!", true);
						Utility.ShowMsg(message);
					}
					else
					{
						int count = list2.Count;
						int num = 0;
						foreach (object obj2 in this.dsData.Tables[1].Rows)
						{
							DataRow dataRow = (DataRow)obj2;
							if (list2.Contains(Utility.Int64Dbnull(dataRow[KcbPhieuhenTiemchungChitiet.Columns.IdChitiet], -1)))
							{
								num++;
								this.dsData.Tables[1].Rows.Remove(dataRow);
								this.dsData.Tables[1].AcceptChanges();
							}
							if (num >= count)
							{
								break;
							}
						}
						using (IEnumerator enumerator = this.dsData.Tables[1].Rows.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								DataRow dr = (DataRow)enumerator.Current;
								IEnumerable<KcbPhieuhenTiemchungChitiet> source = from p in list
								where p.Id == (long)Utility.Int32Dbnull(dr[KcbPhieuhenTiemchungChitiet.Columns.Id], -1) && (int)p.MuiThu == Utility.Int32Dbnull(dr[KcbPhieuhenTiemchungChitiet.Columns.MuiThu], -1)
								select p;
								if (source.Any<KcbPhieuhenTiemchungChitiet>())
								{
									dr[KcbPhieuhenTiemchungChitiet.Columns.IdChitiet] = source.FirstOrDefault<KcbPhieuhenTiemchungChitiet>().IdChitiet;
								}
							}
						}
						Utility.SetMsg(this.lblMsg, "Cập nhật phiếu hẹn tiêm chủng thành công!", false);
						this.cmdSave.Enabled = true;
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				this.cmdSave.Enabled = true;
			}
		}

		// Token: 0x060011B9 RID: 4537 RVA: 0x00227570 File Offset: 0x00225770
		private void _CheckedChanged(object sender, EventArgs e)
		{
			if (this.AllowedChangedEvents && Utility.isValidGrid(this.grdList))
			{
				UICheckBox uicheckBox = sender as UICheckBox;
				if (uicheckBox != null)
				{
					int num = Utility.Int32Dbnull(uicheckBox.Tag, -1);
					int num2 = Utility.Int32Dbnull(Utility.getValueOfGridCell(this.grdList, KcbPhieuhenTiemchung.Columns.Id), -1);
					DataRow[] array = this.dsData.Tables[1].Select(string.Concat(new object[]
					{
						"mui_thu = ",
						num,
						" AND ma_loaidvu_tiemchung = '",
						this.txtDichvuTiemchung.myCode,
						"'"
					}));
					switch (num)
					{
					case 1:
						if (array.Length > 0)
						{
							if (!uicheckBox.Checked)
							{
								if (array[0][KcbPhieuhenTiemchungChitiet.Columns.IdChitiet].ToString() == "-1")
								{
									this.dsData.Tables[1].Rows.Remove(array[0]);
									this.cmdChuatiem1.Enabled = (this.cmdDatiem1.Enabled = false);
								}
								else
								{
									if (Utility.Int32Dbnull(array[0][KcbPhieuhenTiemchungChitiet.Columns.TrangThai], 0) > 0)
									{
										Utility.ShowMsg("Mũi 1 đã được đánh dấu hoặc xác nhận trạng thái đã tiêm nên bạn không thể bỏ mũi. Muốn bỏ mũi thì đánh dấu là chưa tiêm");
										uicheckBox.Checked = true;
									}
									array[0]["del"] = 1;
									this.txtNguoitiem1.Enabled = false;
								}
							}
							else
							{
								if (!(array[0][KcbPhieuhenTiemchungChitiet.Columns.IdChitiet].ToString() == "-1"))
								{
									array[0]["del"] = 0;
								}
								this.dsData.Tables[1].AcceptChanges();
								this.dtpNgaytiem1.Text = Utility.sDbnull(array[0]["sngay_hen"]);
								this.txtNguoitiem1.SetId(Utility.sDbnull(array[0]["nguoi_tiem"]));
								this.dtpNgaytiem1.Text = Utility.sDbnull(array[0]["ngay_tiem"]);
								this.cmdDatiem1.Enabled = (Utility.sDbnull(array[0]["trang_thai"], "0") == "0");
								this.cmdChuatiem1.Enabled = !this.cmdDatiem1.Enabled;
								this.txtNguoitiem1.Enabled = true;
							}
						}
						else
						{
							this.dtpNgayhen1.Enabled = (uicheckBox.Enabled && uicheckBox.Checked);
							if (uicheckBox.Checked)
							{
								DataRow dataRow = this.dsData.Tables[1].NewRow();
								dataRow[KcbPhieuhenTiemchungChitiet.Columns.IdChitiet] = -1;
								dataRow[KcbPhieuhenTiemchungChitiet.Columns.Id] = num2;
								dataRow[KcbPhieuhenTiemchungChitiet.Columns.MuiThu] = 1;
								dataRow["ma_loaidvu_tiemchung"] = this.txtDichvuTiemchung.myCode;
								dataRow[KcbPhieuhenTiemchungChitiet.Columns.NgayHen] = this.dtpNgayhen1.Value;
								dataRow["sngay_hen"] = this.dtpNgayhen1.Text;
								dataRow["sngay_tiem"] = "";
								dataRow[KcbPhieuhenTiemchungChitiet.Columns.NguoiTiem] = -1;
								dataRow[KcbPhieuhenTiemchungChitiet.Columns.NgayTiem] = DBNull.Value;
								dataRow[KcbPhieuhenTiemchungChitiet.Columns.TrangThai] = 0;
								dataRow[KcbPhieuhenTiemchungChitiet.Columns.GhiChu] = "";
								this.dsData.Tables[1].Rows.Add(dataRow);
								this.dsData.Tables[1].AcceptChanges();
								this.cmdDatiem1.Enabled = true;
								this.cmdChuatiem1.Enabled = !this.cmdDatiem1.Enabled;
								this.txtNguoitiem1.Enabled = (this.dtpNgaytiem1.Enabled = true);
							}
						}
						break;
					case 2:
						if (array.Length > 0)
						{
							if (!uicheckBox.Checked)
							{
								if (array[0][KcbPhieuhenTiemchungChitiet.Columns.IdChitiet].ToString() == "-1")
								{
									this.dsData.Tables[1].Rows.Remove(array[0]);
									this.cmdChuatiem2.Enabled = (this.cmdDatiem2.Enabled = false);
								}
								else
								{
									if (Utility.Int32Dbnull(array[0][KcbPhieuhenTiemchungChitiet.Columns.TrangThai], 0) > 0)
									{
										Utility.ShowMsg("Mũi 2 đã được đánh dấu hoặc xác nhận trạng thái đã tiêm nên bạn không thể bỏ mũi. Muốn bỏ mũi thì đánh dấu là chưa tiêm");
										uicheckBox.Checked = true;
									}
									array[0]["del"] = 1;
									this.txtNguoitiem2.Enabled = false;
								}
							}
							else
							{
								if (!(array[0][KcbPhieuhenTiemchungChitiet.Columns.IdChitiet].ToString() == "-1"))
								{
									array[0]["del"] = 0;
								}
								this.dsData.Tables[1].AcceptChanges();
								this.dtpNgaytiem2.Text = Utility.sDbnull(array[0]["sngay_hen"]);
								this.txtNguoitiem2.SetId(Utility.sDbnull(array[0]["nguoi_tiem"]));
								this.dtpNgaytiem2.Text = Utility.sDbnull(array[0]["ngay_tiem"]);
								this.cmdDatiem2.Enabled = (Utility.sDbnull(array[0]["trang_thai"], "0") == "0");
								this.cmdChuatiem2.Enabled = !this.cmdDatiem2.Enabled;
								this.txtNguoitiem2.Enabled = true;
							}
						}
						else
						{
							this.dtpNgayhen2.Enabled = (uicheckBox.Enabled && uicheckBox.Checked);
							if (uicheckBox.Checked)
							{
								DataRow dataRow = this.dsData.Tables[1].NewRow();
								dataRow[KcbPhieuhenTiemchungChitiet.Columns.IdChitiet] = -1;
								dataRow[KcbPhieuhenTiemchungChitiet.Columns.Id] = num2;
								dataRow[KcbPhieuhenTiemchungChitiet.Columns.MuiThu] = 2;
								dataRow["ma_loaidvu_tiemchung"] = this.txtDichvuTiemchung.myCode;
								dataRow[KcbPhieuhenTiemchungChitiet.Columns.NgayHen] = this.dtpNgayhen2.Value;
								dataRow["sngay_hen"] = this.dtpNgayhen2.Text;
								dataRow["sngay_tiem"] = "";
								dataRow[KcbPhieuhenTiemchungChitiet.Columns.NguoiTiem] = -1;
								dataRow[KcbPhieuhenTiemchungChitiet.Columns.NgayTiem] = DBNull.Value;
								dataRow[KcbPhieuhenTiemchungChitiet.Columns.TrangThai] = 0;
								dataRow[KcbPhieuhenTiemchungChitiet.Columns.GhiChu] = "";
								this.dsData.Tables[1].Rows.Add(dataRow);
								this.dsData.Tables[1].AcceptChanges();
								this.cmdDatiem2.Enabled = true;
								this.cmdChuatiem2.Enabled = !this.cmdDatiem2.Enabled;
								this.txtNguoitiem2.Enabled = (this.dtpNgaytiem2.Enabled = true);
							}
						}
						break;
					case 3:
						if (array.Length > 0)
						{
							if (!uicheckBox.Checked)
							{
								if (array[0][KcbPhieuhenTiemchungChitiet.Columns.IdChitiet].ToString() == "-1")
								{
									this.dsData.Tables[1].Rows.Remove(array[0]);
									this.cmdChuatiem3.Enabled = (this.cmdDatiem3.Enabled = false);
								}
								else
								{
									if (Utility.Int32Dbnull(array[0][KcbPhieuhenTiemchungChitiet.Columns.TrangThai], 0) > 0)
									{
										Utility.ShowMsg("Mũi 3 đã được đánh dấu hoặc xác nhận trạng thái đã tiêm nên bạn không thể bỏ mũi. Muốn bỏ mũi thì đánh dấu là chưa tiêm");
										uicheckBox.Checked = true;
									}
									array[0]["del"] = 1;
									this.txtNguoitiem3.Enabled = false;
								}
							}
							else
							{
								if (!(array[0][KcbPhieuhenTiemchungChitiet.Columns.IdChitiet].ToString() == "-1"))
								{
									array[0]["del"] = 0;
								}
								this.dsData.Tables[1].AcceptChanges();
								this.dtpNgaytiem3.Text = Utility.sDbnull(array[0]["sngay_hen"]);
								this.txtNguoitiem3.SetId(Utility.sDbnull(array[0]["nguoi_tiem"]));
								this.dtpNgaytiem3.Text = Utility.sDbnull(array[0]["ngay_tiem"]);
								this.cmdDatiem3.Enabled = (Utility.sDbnull(array[0]["trang_thai"], "0") == "0");
								this.cmdChuatiem3.Enabled = !this.cmdDatiem3.Enabled;
								this.txtNguoitiem3.Enabled = true;
							}
						}
						else
						{
							this.dtpNgayhen3.Enabled = (uicheckBox.Enabled && uicheckBox.Checked);
							if (uicheckBox.Checked)
							{
								DataRow dataRow = this.dsData.Tables[1].NewRow();
								dataRow[KcbPhieuhenTiemchungChitiet.Columns.IdChitiet] = -1;
								dataRow[KcbPhieuhenTiemchungChitiet.Columns.Id] = num2;
								dataRow[KcbPhieuhenTiemchungChitiet.Columns.MuiThu] = 3;
								dataRow["ma_loaidvu_tiemchung"] = this.txtDichvuTiemchung.myCode;
								dataRow[KcbPhieuhenTiemchungChitiet.Columns.NgayHen] = this.dtpNgayhen3.Value;
								dataRow["sngay_hen"] = this.dtpNgayhen3.Text;
								dataRow["sngay_tiem"] = "";
								dataRow[KcbPhieuhenTiemchungChitiet.Columns.NguoiTiem] = -1;
								dataRow[KcbPhieuhenTiemchungChitiet.Columns.NgayTiem] = DBNull.Value;
								dataRow[KcbPhieuhenTiemchungChitiet.Columns.TrangThai] = 0;
								dataRow[KcbPhieuhenTiemchungChitiet.Columns.GhiChu] = "";
								this.dsData.Tables[1].Rows.Add(dataRow);
								this.dsData.Tables[1].AcceptChanges();
								this.cmdDatiem3.Enabled = true;
								this.cmdChuatiem3.Enabled = !this.cmdDatiem3.Enabled;
								this.txtNguoitiem3.Enabled = (this.dtpNgaytiem3.Enabled = true);
							}
						}
						break;
					case 4:
						if (array.Length > 0)
						{
							if (!uicheckBox.Checked)
							{
								if (array[0][KcbPhieuhenTiemchungChitiet.Columns.IdChitiet].ToString() == "-1")
								{
									this.dsData.Tables[1].Rows.Remove(array[0]);
									this.cmdChuatiem4.Enabled = (this.cmdDatiem4.Enabled = false);
								}
								else
								{
									if (Utility.Int32Dbnull(array[0][KcbPhieuhenTiemchungChitiet.Columns.TrangThai], 0) > 0)
									{
										Utility.ShowMsg("Mũi 4 đã được đánh dấu hoặc xác nhận trạng thái đã tiêm nên bạn không thể bỏ mũi. Muốn bỏ mũi thì đánh dấu là chưa tiêm");
										uicheckBox.Checked = true;
									}
									array[0]["del"] = 1;
									this.txtNguoitiem4.Enabled = false;
								}
							}
							else
							{
								if (!(array[0][KcbPhieuhenTiemchungChitiet.Columns.IdChitiet].ToString() == "-1"))
								{
									array[0]["del"] = 0;
								}
								this.dsData.Tables[1].AcceptChanges();
								this.dtpNgaytiem4.Text = Utility.sDbnull(array[0]["sngay_hen"]);
								this.txtNguoitiem4.SetId(Utility.sDbnull(array[0]["nguoi_tiem"]));
								this.dtpNgaytiem4.Text = Utility.sDbnull(array[0]["ngay_tiem"]);
								this.cmdDatiem4.Enabled = (Utility.sDbnull(array[0]["trang_thai"], "0") == "0");
								this.cmdChuatiem4.Enabled = !this.cmdDatiem4.Enabled;
								this.txtNguoitiem4.Enabled = true;
							}
						}
						else
						{
							this.dtpNgayhen4.Enabled = (uicheckBox.Enabled && uicheckBox.Checked);
							if (uicheckBox.Checked)
							{
								DataRow dataRow = this.dsData.Tables[1].NewRow();
								dataRow[KcbPhieuhenTiemchungChitiet.Columns.IdChitiet] = -1;
								dataRow[KcbPhieuhenTiemchungChitiet.Columns.Id] = num2;
								dataRow[KcbPhieuhenTiemchungChitiet.Columns.MuiThu] = 4;
								dataRow["ma_loaidvu_tiemchung"] = this.txtDichvuTiemchung.myCode;
								dataRow[KcbPhieuhenTiemchungChitiet.Columns.NgayHen] = this.dtpNgayhen4.Value;
								dataRow["sngay_hen"] = this.dtpNgayhen4.Text;
								dataRow["sngay_tiem"] = "";
								dataRow[KcbPhieuhenTiemchungChitiet.Columns.NguoiTiem] = -1;
								dataRow[KcbPhieuhenTiemchungChitiet.Columns.NgayTiem] = DBNull.Value;
								dataRow[KcbPhieuhenTiemchungChitiet.Columns.TrangThai] = 0;
								dataRow[KcbPhieuhenTiemchungChitiet.Columns.GhiChu] = "";
								this.dsData.Tables[1].Rows.Add(dataRow);
								this.dsData.Tables[1].AcceptChanges();
								this.cmdDatiem4.Enabled = true;
								this.cmdChuatiem4.Enabled = !this.cmdDatiem4.Enabled;
								this.txtNguoitiem4.Enabled = (this.dtpNgaytiem4.Enabled = true);
							}
						}
						break;
					case 5:
						if (array.Length > 0)
						{
							if (!uicheckBox.Checked)
							{
								if (array[0][KcbPhieuhenTiemchungChitiet.Columns.IdChitiet].ToString() == "-1")
								{
									this.dsData.Tables[1].Rows.Remove(array[0]);
									this.cmdChuatiem5.Enabled = (this.cmdDatiem5.Enabled = false);
								}
								else
								{
									if (Utility.Int32Dbnull(array[0][KcbPhieuhenTiemchungChitiet.Columns.TrangThai], 0) > 0)
									{
										Utility.ShowMsg("Mũi 5 đã được đánh dấu hoặc xác nhận trạng thái đã tiêm nên bạn không thể bỏ mũi. Muốn bỏ mũi thì đánh dấu là chưa tiêm");
										uicheckBox.Checked = true;
									}
									array[0]["del"] = 1;
									this.txtNguoitiem5.Enabled = false;
								}
							}
							else
							{
								if (!(array[0][KcbPhieuhenTiemchungChitiet.Columns.IdChitiet].ToString() == "-1"))
								{
									array[0]["del"] = 0;
								}
								this.dsData.Tables[1].AcceptChanges();
								this.dtpNgaytiem5.Text = Utility.sDbnull(array[0]["sngay_hen"]);
								this.txtNguoitiem5.SetId(Utility.sDbnull(array[0]["nguoi_tiem"]));
								this.dtpNgaytiem5.Text = Utility.sDbnull(array[0]["ngay_tiem"]);
								this.cmdDatiem5.Enabled = (Utility.sDbnull(array[0]["trang_thai"], "0") == "0");
								this.cmdChuatiem5.Enabled = !this.cmdDatiem5.Enabled;
								this.txtNguoitiem5.Enabled = true;
							}
						}
						else
						{
							this.dtpNgayhen5.Enabled = (uicheckBox.Enabled && uicheckBox.Checked);
							if (uicheckBox.Checked)
							{
								DataRow dataRow = this.dsData.Tables[1].NewRow();
								dataRow[KcbPhieuhenTiemchungChitiet.Columns.IdChitiet] = -1;
								dataRow[KcbPhieuhenTiemchungChitiet.Columns.Id] = num2;
								dataRow[KcbPhieuhenTiemchungChitiet.Columns.MuiThu] = 5;
								dataRow["ma_loaidvu_tiemchung"] = this.txtDichvuTiemchung.myCode;
								dataRow[KcbPhieuhenTiemchungChitiet.Columns.NgayHen] = this.dtpNgayhen5.Value;
								dataRow["sngay_hen"] = this.dtpNgayhen5.Text;
								dataRow["sngay_tiem"] = "";
								dataRow[KcbPhieuhenTiemchungChitiet.Columns.NguoiTiem] = -1;
								dataRow[KcbPhieuhenTiemchungChitiet.Columns.NgayTiem] = DBNull.Value;
								dataRow[KcbPhieuhenTiemchungChitiet.Columns.TrangThai] = 0;
								dataRow[KcbPhieuhenTiemchungChitiet.Columns.GhiChu] = "";
								this.dsData.Tables[1].Rows.Add(dataRow);
								this.dsData.Tables[1].AcceptChanges();
								this.cmdDatiem5.Enabled = true;
								this.cmdChuatiem5.Enabled = !this.cmdDatiem5.Enabled;
								this.txtNguoitiem5.Enabled = (this.dtpNgaytiem5.Enabled = true);
							}
						}
						break;
					}
				}
			}
		}

		// Token: 0x060011BA RID: 4538 RVA: 0x0022889C File Offset: 0x00226A9C
		private void frm_KCB_Lapphieuhen_Tiemchung_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.ProcessTabKey(true);
			}
			else if (e.KeyCode == Keys.Escape)
			{
				base.Close();
			}
			else if (e.KeyCode == Keys.F1)
			{
				this._CheckedChanged(this.chkMuithu1, e);
			}
			else if (e.KeyCode == Keys.F2)
			{
				this._CheckedChanged(this.chkMuithu1, e);
			}
			else if (e.KeyCode == Keys.F3)
			{
				this._CheckedChanged(this.chkMuithu1, e);
			}
			else if (e.KeyCode == Keys.F4)
			{
				this._CheckedChanged(this.chkMuithu1, e);
			}
			else if (e.KeyCode == Keys.F5)
			{
				this._CheckedChanged(this.chkMuithu1, e);
			}
		}

		// Token: 0x060011BB RID: 4539 RVA: 0x00228994 File Offset: 0x00226B94
		private void frm_KCB_Lapphieuhen_Tiemchung_Load(object sender, EventArgs e)
		{
			try
			{
				this.InitView();
				this.Getdata();
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
			finally
			{
				this.AllowedChangedEvents = true;
			}
		}

		// Token: 0x060011BC RID: 4540 RVA: 0x002289EC File Offset: 0x00226BEC
		private void InitView()
		{
			this.txtDichvuTiemchung.Init();
			this.txttest.Init();
			DataTable dataTable = THU_VIEN_CHUNG.Laydanhsachnhanvien("NGUOITIEM");
			this.txtNguoitiem1.Init(dataTable, new List<string>
			{
				DmucNhanvien.Columns.IdNhanvien,
				DmucNhanvien.Columns.MaNhanvien,
				DmucNhanvien.Columns.TenNhanvien
			});
			this.txtNguoitiem2.Init(dataTable, new List<string>
			{
				DmucNhanvien.Columns.IdNhanvien,
				DmucNhanvien.Columns.MaNhanvien,
				DmucNhanvien.Columns.TenNhanvien
			});
			this.txtNguoitiem3.Init(dataTable, new List<string>
			{
				DmucNhanvien.Columns.IdNhanvien,
				DmucNhanvien.Columns.MaNhanvien,
				DmucNhanvien.Columns.TenNhanvien
			});
			this.txtNguoitiem4.Init(dataTable, new List<string>
			{
				DmucNhanvien.Columns.IdNhanvien,
				DmucNhanvien.Columns.MaNhanvien,
				DmucNhanvien.Columns.TenNhanvien
			});
			this.txtNguoitiem5.Init(dataTable, new List<string>
			{
				DmucNhanvien.Columns.IdNhanvien,
				DmucNhanvien.Columns.MaNhanvien,
				DmucNhanvien.Columns.TenNhanvien
			});
		}

		// Token: 0x060011BD RID: 4541 RVA: 0x00228B40 File Offset: 0x00226D40
		private void Getdata()
		{
			if (this.objLuotkham != null && this.objBN == null)
			{
				this.objBN = ReadOnlyRecord<KcbDanhsachBenhnhan>.FetchByID(this.objLuotkham.IdBenhnhan);
			}
			if (this.objLuotkham != null && this.objBN != null)
			{
				this.Text = string.Format("Lập phiếu hẹn tiêm chủng cho Bệnh nhân {0} - {1}", this.objLuotkham.MaLuotkham, this.objBN.TenBenhnhan);
				this.txtMaluotkham.Text = this.objLuotkham.MaLuotkham;
				this.dsData = KCB_TIEMCHUNG.KcbTiemchungPhieuhen(this.objLuotkham.IdBenhnhan, this.objLuotkham.MaLuotkham);
				Utility.SetDataSourceForDataGridEx(this.grdList, this.dsData.Tables[0], false, true, "", "");
				this.grdList.MoveFirst();
			}
		}

		// Token: 0x060011BE RID: 4542 RVA: 0x00228C32 File Offset: 0x00226E32
		private void grdList_FormattingRow(object sender, RowLoadEventArgs e)
		{
		}

		// Token: 0x060011BF RID: 4543 RVA: 0x00228C38 File Offset: 0x00226E38
		private void txtSongay_TextChanged(object sender, EventArgs e)
		{
			int num = Utility.Int32Dbnull(this.txtSongay.Text, 0);
			if (this.chkMuihen.Checked)
			{
				this.AllowedChangedEvents = false;
				this.dtpNgayhen2.Value = this.dtpNgayhen1.Value.AddDays((double)num);
				this.dtpNgayhen3.Value = this.dtpNgayhen2.Value.AddDays((double)num);
				this.dtpNgayhen4.Value = this.dtpNgayhen3.Value.AddDays((double)num);
				this.dtpNgayhen5.Value = this.dtpNgayhen4.Value.AddDays((double)num);
				this.AllowedChangedEvents = true;
			}
		}

		// Token: 0x04001D8A RID: 7562
		private bool AllowedChangedEvents;

		// Token: 0x04001D8B RID: 7563
		private DataSet dsData = new DataSet();

		// Token: 0x04001D8C RID: 7564
		public KcbDanhsachBenhnhan objBN = null;

		// Token: 0x04001D8D RID: 7565
		public KcbLuotkham objLuotkham = null;
	}
}
