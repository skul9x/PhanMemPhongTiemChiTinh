using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Transactions;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.HinhAnh
{
	// Token: 0x02000065 RID: 101
	public partial class frm_DynamicInput : Form
	{
		// Token: 0x060006C7 RID: 1735 RVA: 0x000F3748 File Offset: 0x000F1948
		public frm_DynamicInput()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			base.Load += this.frm_DynamicInput_Load;
			this.cmdExit.Click += this.cmdExit_Click;
			this.grdList.UpdatingCell += this.grdList_UpdatingCell;
			base.KeyDown += this.frm_DynamicInput_KeyDown;
		}

		// Token: 0x060006C8 RID: 1736 RVA: 0x000F37E0 File Offset: 0x000F19E0
		private void frm_DynamicInput_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				base.Close();
			}
			else if (e.Control && e.KeyCode == Keys.S)
			{
				this.cmdSave.PerformClick();
			}
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x000F3890 File Offset: 0x000F1A90
		private void grdList_UpdatingCell(object sender, UpdatingCellEventArgs e)
		{
			try
			{
				IEnumerable<GridEXRow> source = from p in this.grdList.GetDataRows().AsEnumerable<GridEXRow>()
				where p != this.grdList.CurrentRow && Utility.sDbnull(p.Cells[DynamicField.Columns.Ma], "") == e.Value
				select p;
				if (source.Count<GridEXRow>() > 0)
				{
					Utility.ShowMsg("Mã này đã tồn tại, bạn cần nhập mã khác!");
					e.Cancel = true;
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x000F3924 File Offset: 0x000F1B24
		private void frm_DynamicInput_Load(object sender, EventArgs e)
		{
			this.LoadData();
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x000F3930 File Offset: 0x000F1B30
		private void LoadData()
		{
			try
			{
				if (this.objDichvuchitiet == null)
				{
					Utility.ShowMsg("Không xác định được danh mục dịch vụ CĐHA. Bạn cần kiểm tra lại danh mục hệ thống");
					this.cmdSave.Enabled = false;
				}
				Utility.SetDataSourceForDataGridEx(this.grdList, this.GetDynamicFieldsValues(), true, true, "1=1", "Stt_hthi");
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x000F39B8 File Offset: 0x000F1BB8
		private void cmdSave_Click(object sender, EventArgs e)
		{
			try
			{
				List<DynamicValue> list = new List<DynamicValue>();
				foreach (GridEXRow gridEXRow in this.grdList.GetDataRows())
				{
					DynamicValue dynamicValue;
					if (Utility.Int32Dbnull(gridEXRow.Cells["idValue"].Value, -1) > 0)
					{
						dynamicValue = ReadOnlyRecord<DynamicValue>.FetchByID(Utility.Int32Dbnull(gridEXRow.Cells["idValue"].Value, -1));
						dynamicValue.IsNew = false;
						dynamicValue.MarkOld();
					}
					else
					{
						dynamicValue = new DynamicValue();
						dynamicValue.IsNew = true;
					}
					dynamicValue.Id = (long)Utility.Int32Dbnull(gridEXRow.Cells["idValue"].Value, -1);
					dynamicValue.Ma = Utility.sDbnull(gridEXRow.Cells[DynamicField.Columns.Ma].Value, "-1");
					dynamicValue.Giatri = Utility.sDbnull(gridEXRow.Cells[DynamicValue.Columns.Giatri].Value, "-1");
					dynamicValue.ImageId = new long?(this.ImageID);
					dynamicValue.IdChidinhchitiet = new long?(this.Id_chidinhchitiet);
					list.Add(dynamicValue);
				}
				ActionResult actionResult = this.UpdateDynamicValues(list);
				if (actionResult == ActionResult.Success)
				{
					base.Close();
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x000F3B60 File Offset: 0x000F1D60
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x000F3B6C File Offset: 0x000F1D6C
		public DataTable GetDynamicFieldsValues()
		{
			DataTable result;
			try
			{
				result = SPs.HinhanhGetDynamicFieldsValues(new int?(this.objDichvuchitiet.IdChitietdichvu), this.objDichvuchitiet.MauChuan, this.objDichvuchitiet.Bodypart, this.objDichvuchitiet.ViewPosition, new long?(this.ImageID), new long?(this.Id_chidinhchitiet)).GetDataSet().Tables[0];
			}
			catch (Exception)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x000F3BF4 File Offset: 0x000F1DF4
		public ActionResult UpdateDynamicValues(List<DynamicValue> lstValues)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						foreach (DynamicValue dynamicValue in lstValues)
						{
							if (dynamicValue.Id > 0L)
							{
								dynamicValue.MarkOld();
								dynamicValue.IsNew = false;
								dynamicValue.Save();
							}
							else
							{
								dynamicValue.IsNew = true;
								dynamicValue.Save();
							}
						}
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x04000D22 RID: 3362
		public DmucDichvuclsChitiet objDichvuchitiet = null;

		// Token: 0x04000D23 RID: 3363
		public long ImageID = -1L;

		// Token: 0x04000D24 RID: 3364
		public long Id_chidinhchitiet = -1L;
	}
}
