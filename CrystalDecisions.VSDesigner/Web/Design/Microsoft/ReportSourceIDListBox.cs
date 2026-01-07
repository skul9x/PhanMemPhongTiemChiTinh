using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using CrystalDecisions.VSDesigner;

namespace CrystalDecisions.Web.Design.Microsoft
{
	// Token: 0x02000029 RID: 41
	[ToolboxItem(false)]
	internal class ReportSourceIDListBox : ListBox
	{
		// Token: 0x0600018C RID: 396 RVA: 0x0000C228 File Offset: 0x0000B228
		public ReportSourceIDListBox(UITypeEditor editor, ITypeDescriptorContext context, IWindowsFormsEditorService service)
		{
			this.edSvc = service;
			this.editor = editor;
			base.BorderStyle = BorderStyle.None;
			base.Items.Clear();
			ReportSourceIDConverter reportSourceIDConverter = new ReportSourceIDConverter();
			if (reportSourceIDConverter.GetStandardValuesSupported())
			{
				foreach (object item in reportSourceIDConverter.GetStandardValues(context))
				{
					base.Items.Add(item);
				}
			}
			IUIService iuiservice = (IUIService)context.GetService(typeof(IUIService));
			Font font = iuiservice.Styles["DialogFont"] as Font;
			if (font != null)
			{
				base.Height = font.Height * base.Items.Count;
			}
			if (context != null)
			{
				this.instance = context.Instance;
			}
		}

		// Token: 0x0600018D RID: 397 RVA: 0x0000C358 File Offset: 0x0000B358
		protected override void OnSelectedIndexChanged(EventArgs e)
		{
			base.OnSelectedIndexChanged(e);
			if (base.Items.Count >= 1 && this.SelectedIndex >= 0 && this.SelectedIndex < base.Items.Count)
			{
				this.newValue = (string)base.Items[this.SelectedIndex];
				if (base.Items[this.SelectedIndex].ToString() == VSShellSys.GetString("ID_NONE"))
				{
					this.ReportSourceID = string.Empty;
				}
			}
		}

		// Token: 0x0600018E RID: 398 RVA: 0x0000C3F7 File Offset: 0x0000B3F7
		protected override void OnClick(EventArgs e)
		{
			base.OnClick(e);
			this.edSvc.CloseDropDown();
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600018F RID: 399 RVA: 0x0000C410 File Offset: 0x0000B410
		// (set) Token: 0x06000190 RID: 400 RVA: 0x0000C428 File Offset: 0x0000B428
		public string ReportSourceID
		{
			get
			{
				return this.newValue;
			}
			set
			{
				this.newValue = value;
				if (value != null)
				{
					for (int i = 0; i < base.Items.Count; i++)
					{
						if (((string)base.Items[i]).Equals(value))
						{
							this.SelectedIndex = i;
							break;
						}
					}
				}
			}
		}

		// Token: 0x06000191 RID: 401 RVA: 0x0000C48C File Offset: 0x0000B48C
		~ReportSourceIDListBox()
		{
			this.edSvc = null;
		}

		// Token: 0x06000192 RID: 402 RVA: 0x0000C4C0 File Offset: 0x0000B4C0
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
			this.edSvc = null;
		}

		// Token: 0x04000178 RID: 376
		private string newValue = null;

		// Token: 0x04000179 RID: 377
		private IWindowsFormsEditorService edSvc;

		// Token: 0x0400017A RID: 378
		private UITypeEditor editor = null;

		// Token: 0x0400017B RID: 379
		private object instance = null;
	}
}
