using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace Microsoft.VisualBasic.CompilerServices
{
	// Token: 0x020000CA RID: 202
	internal sealed partial class VBInputBox : Form
	{
		// Token: 0x06000781 RID: 1921 RVA: 0x00039C48 File Offset: 0x00038C48
		internal VBInputBox()
		{
			this.Output = "";
			this.InitializeComponent();
		}

		// Token: 0x06000782 RID: 1922 RVA: 0x00039C64 File Offset: 0x00038C64
		internal VBInputBox(string Prompt, string Title, string DefaultResponse, int XPos, int YPos)
		{
			this.Output = "";
			this.InitializeComponent();
			this.InitializeInputBox(Prompt, Title, DefaultResponse, XPos, YPos);
		}

		// Token: 0x06000785 RID: 1925 RVA: 0x00039E3C File Offset: 0x00038E3C
		private void InitializeInputBox(string Prompt, string Title, string DefaultResponse, int XPos, int YPos)
		{
			this.Text = Title;
			this.Label.Text = Prompt;
			this.TextBox.Text = DefaultResponse;
			this.OKButton.Click += this.OKButton_Click;
			this.MyCancelButton.Click += this.MyCancelButton_Click;
			Graphics graphics = this.Label.CreateGraphics();
			SizeF sizeF = graphics.MeasureString(Prompt, this.Label.Font, this.Label.Width);
			graphics.Dispose();
			checked
			{
				if (sizeF.Height > (float)this.Label.Height)
				{
					int num = (int)Math.Round((double)sizeF.Height) - this.Label.Height;
					Label label = this.Label;
					label.Height += num;
					TextBox textBox = this.TextBox;
					textBox.Top += num;
					this.Height += num;
				}
				if (XPos == -1 && YPos == -1)
				{
					this.StartPosition = FormStartPosition.CenterScreen;
				}
				else
				{
					if (XPos == -1)
					{
						XPos = 600;
					}
					if (YPos == -1)
					{
						YPos = 350;
					}
					this.StartPosition = FormStartPosition.Manual;
					Point desktopLocation = new Point(XPos, YPos);
					this.DesktopLocation = desktopLocation;
				}
			}
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x00039F78 File Offset: 0x00038F78
		private void OKButton_Click(object sender, EventArgs e)
		{
			this.Output = this.TextBox.Text;
			this.Close();
		}

		// Token: 0x06000787 RID: 1927 RVA: 0x00039F94 File Offset: 0x00038F94
		private void MyCancelButton_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		// Token: 0x04000539 RID: 1337
		public string Output;
	}
}
