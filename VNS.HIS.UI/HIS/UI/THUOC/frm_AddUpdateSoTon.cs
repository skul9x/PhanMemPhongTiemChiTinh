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
using SubSonic;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.Libs;

namespace VNS.HIS.UI.THUOC
{
	// Token: 0x0200008B RID: 139
	public partial class frm_AddUpdateSoTon : Form
	{
		// Token: 0x060009CA RID: 2506 RVA: 0x0013CD24 File Offset: 0x0013AF24
		public frm_AddUpdateSoTon()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.dtNgayHetHan.Value = globalVariables.SysDate;
		}

		// Token: 0x060009CB RID: 2507 RVA: 0x0013CD88 File Offset: 0x0013AF88
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060009CC RID: 2508 RVA: 0x0013CD94 File Offset: 0x0013AF94
		private void InitStocks()
		{
			this._mDtDataKhoNhap = ((this.KIEU_THUOC_VT == "THUOC") ? CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_CHAN() : CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_CHAN());
			this.txtKhonhap.Init(this._mDtDataKhoNhap, new List<string>
			{
				TDmucKho.Columns.IdKho,
				TDmucKho.Columns.MaKho,
				TDmucKho.Columns.TenKho
			});
		}

		// Token: 0x060009CD RID: 2509 RVA: 0x0013CE04 File Offset: 0x0013B004
		private void frm_AddUpdateSoTon_Load(object sender, EventArgs e)
		{
			this.InitStocks();
			this.txtnhacungcap.Init();
		}

		// Token: 0x060009CE RID: 2510 RVA: 0x0013CE1C File Offset: 0x0013B01C
		private void cmdSave_Click(object sender, EventArgs e)
		{
			if (this.dtNgayHetHan.Value < globalVariables.SysDate)
			{
				Utility.ShowMsg("Ngày hết hạn không được nhỏ hơn ngày hiện tại", "Thông báo", MessageBoxIcon.Hand);
				this.dtNgayHetHan.Focus();
			}
			else if (Utility.Int32Dbnull(this.txtSoLuong.Text) <= 0)
			{
				Utility.ShowMsg("Số lượng không thể >0\n Mời bạn xem lại", "Thông báo", MessageBoxIcon.Hand);
				this.txtSoLuong.Focus();
			}
			else
			{
				SqlQuery sqlQuery = new Select().From(TDmucKho.Schema).Where(TDmucKho.Columns.IdKho).IsEqualTo(Utility.Int32Dbnull(this.txtKhonhap.MyID));
				if (sqlQuery.GetRecordCount() <= 0)
				{
					Utility.ShowMsg("Bạn phải chọn kho thuốc để thực hiện", "Thông báo", MessageBoxIcon.Hand);
					this.txtKhonhap.Focus();
				}
				else
				{
					int value = Utility.Int32Dbnull(this.txtSoLuong.Text);
					int value2 = Utility.Int32Dbnull(this.txtID_Thuoc.Text);
					int value3 = Utility.Int32Dbnull(this.txtKhonhap.MyID);
					decimal num = Utility.DecimaltoDbnull(this.txtVAT.Text);
					decimal value4 = Utility.DecimaltoDbnull(this.txtGiaNhap.Text);
					decimal value5 = Utility.DecimaltoDbnull(this.txtGiaBan.Text);
					decimal value6 = Utility.DecimaltoDbnull(this.txtgiabhyt.Text);
					decimal value7 = Utility.DecimaltoDbnull(this.txtphuthudt.Text);
					decimal value8 = Utility.DecimaltoDbnull(this.txtphuthutt.Text);
					DateTime date = this.dtNgayHetHan.Value.Date;
					long value9 = -1L;
					StoredProcedure storedProcedure = SPs.ThuocNhapkhoOutput(new DateTime?(date), new decimal?(value4), new decimal?(value5), new decimal?(value), new decimal?(Utility.DecimaltoDbnull(num)), new int?(value2), new int?(value3), this.txtnhacungcap.myCode, this.txtsolo.Text.Trim(), this.txtsodangky.Text.Trim(), this.txtttthau.Text.Trim(), new long?(-1L), new long?(value9), new DateTime?(globalVariables.SysDate), new decimal?(value6), new decimal?(value7), new decimal?(value8), this.KIEU_THUOC_VT);
					storedProcedure.Execute();
					value9 = Utility.Int64Dbnull(storedProcedure.OutputValues[0], -1);
					if (this.MyGetData != null)
					{
						this.MyGetData();
					}
					this.b_Cancel = true;
					base.Close();
				}
			}
		}

		// Token: 0x040011B4 RID: 4532
		public bool b_Cancel = false;

		// Token: 0x040011B5 RID: 4533
		private string KIEU_THUOC_VT = "THUOC";

		// Token: 0x040011B6 RID: 4534
		public frm_AddUpdateSoTon.laythongtin MyGetData;

		// Token: 0x040011B7 RID: 4535
		private DataTable _mDtDataKhoNhap = new DataTable();

		// Token: 0x040011B8 RID: 4536
		private DataTable _mDtDataNhaCungCap = new DataTable();

		// Token: 0x0200008C RID: 140
		// (Invoke) Token: 0x060009D2 RID: 2514
		public delegate void laythongtin();
	}
}
