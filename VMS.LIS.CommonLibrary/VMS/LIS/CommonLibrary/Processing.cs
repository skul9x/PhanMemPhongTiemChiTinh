using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x02000061 RID: 97
	public partial class Processing : Form
	{
		// Token: 0x060003C4 RID: 964 RVA: 0x0001FF54 File Offset: 0x0001E154
		public Processing()
		{
			this.InitializeComponent();
			base.Load += this.Processing_Load;
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060003C6 RID: 966 RVA: 0x0001FF9C File Offset: 0x0001E19C
		// (set) Token: 0x060003C5 RID: 965 RVA: 0x0001FF80 File Offset: 0x0001E180
		public string Status
		{
			get
			{
				return this.Label1.Text;
			}
			set
			{
				this.Label1.Text = value;
				this.Label1.Refresh();
			}
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x0001FFB9 File Offset: 0x0001E1B9
		private void Processing_Load(object sender, EventArgs e)
		{
			Application.DoEvents();
			this._ar = base.BeginInvoke(new Processing.StartupCallBack(new ThreadStart(this, ldftn(ProcessStatus)).Invoke));
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x0001FFE8 File Offset: 0x0001E1E8
		private void ProcessStatus()
		{
			base.EndInvoke(this._ar);
			Application.DoEvents();
			try
			{
				while (!GlobalVariables.FinishProcess)
				{
					Application.DoEvents();
					switch (this.CurrentStatus)
					{
					case VMS.LIS.CommonLibrary.ProcessStatus.PreparingData:
						this.Status = "Đang thực hiện tạo điều kiện tìm kiếm dữ liệu...";
						break;
					case VMS.LIS.CommonLibrary.ProcessStatus.SetValueforEntity:
						goto IL_A0;
					case VMS.LIS.CommonLibrary.ProcessStatus.RequestingData:
						this.Status = "Đang thực hiện lấy dữ liệu từ Server...";
						break;
					case VMS.LIS.CommonLibrary.ProcessStatus.ProcessDataBeforeUsing:
						this.Status = "Đang thực hiện xử lý dữ liệu...";
						break;
					case VMS.LIS.CommonLibrary.ProcessStatus.PushDataIntoDataGridview:
						this.Status = "Đang thực hiện đẩy dữ liệu vào lưới...";
						break;
					case VMS.LIS.CommonLibrary.ProcessStatus.PushDataIntoReport:
						this.Status = "Đang thực hiện đẩy dữ liệu vào báo cáo...";
						break;
					case VMS.LIS.CommonLibrary.ProcessStatus.WritetoFile:
						this.Status = "Đang thực hiện đẩy dữ liệu vào file...";
						break;
					default:
						goto IL_A0;
					}
					IL_AE:
					Application.DoEvents();
					continue;
					IL_A0:
					this.Status = "Xin vui lòng chờ đợi trong giây lát...";
					goto IL_AE;
				}
				base.Close();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x04000248 RID: 584
		private ProcessStatus CurrentStatus;

		// Token: 0x04000249 RID: 585
		private IAsyncResult _ar;

		// Token: 0x02000062 RID: 98
		// (Invoke) Token: 0x060003CC RID: 972
		private delegate void StartupCallBack();
	}
}
