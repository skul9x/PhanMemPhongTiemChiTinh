using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.GridEX.EditControls;

namespace VNS.HIS.UCs
{
	// Token: 0x02000028 RID: 40
	public class AutoCompleteTextbox_old : TextBox
	{
		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000259 RID: 601 RVA: 0x0000E0D0 File Offset: 0x0000C2D0
		// (set) Token: 0x0600025A RID: 602 RVA: 0x0000E0E7 File Offset: 0x0000C2E7
		public EditBox txtDrug_ID { get; set; }

		// Token: 0x0600025B RID: 603 RVA: 0x0000E0F0 File Offset: 0x0000C2F0
		public AutoCompleteTextbox_old()
		{
			this.MinTypedCharacters = 2;
			this.CaseSensitive = false;
			this.AutoCompleteList = new List<string>();
			this.listBox = new ListBox();
			this.listBox.Name = "SuggestionListBox";
			this.listBox.Font = this.Font;
			this.listBox.Visible = true;
			this.listBox.BackColor = Color.FromArgb(192, 255, 255);
			this.listBox.Font = new Font("Arial", 9f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.listBox.ScrollAlwaysVisible = true;
			this.panel = new Panel();
			this.panel.Visible = false;
			this.panel.Font = this.Font;
			this.panel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
			this.panel.ClientSize = new Size(1, 1);
			this.panel.Name = "SuggestionPanel";
			this.panel.Padding = new Padding(0, 0, 0, 0);
			this.panel.Margin = new Padding(0, 0, 0, 0);
			this.panel.BackColor = Color.Transparent;
			this.panel.ForeColor = Color.Transparent;
			this.panel.Text = "";
			this.panel.PerformLayout();
			if (!this.panel.Controls.Contains(this.listBox))
			{
				this.panel.Controls.Add(this.listBox);
			}
			this.listBox.Dock = DockStyle.Fill;
			this.listBox.SelectionMode = SelectionMode.One;
			this.listBox.KeyDown += this.listBox_KeyDown;
			this.listBox.MouseClick += this.listBox_MouseClick;
			this.listBox.MouseDoubleClick += this.listBox_MouseDoubleClick;
			this.listBox.SelectedIndexChanged += this.listBox_SelectedIndexChanged;
			this.CurrentAutoCompleteList = new List<string>();
			this.listBox.DataSource = this.CurrentAutoCompleteList;
			this.oldText = this.Text;
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x0600025C RID: 604 RVA: 0x0000E344 File Offset: 0x0000C544
		// (set) Token: 0x0600025D RID: 605 RVA: 0x0000E361 File Offset: 0x0000C561
		public Color _backcolor
		{
			get
			{
				return this.listBox.BackColor;
			}
			set
			{
				this.listBox.BackColor = value;
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x0600025E RID: 606 RVA: 0x0000E374 File Offset: 0x0000C574
		// (set) Token: 0x0600025F RID: 607 RVA: 0x0000E391 File Offset: 0x0000C591
		public Font _Font
		{
			get
			{
				return this.listBox.Font;
			}
			set
			{
				this.listBox.Font = value;
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000260 RID: 608 RVA: 0x0000E3A4 File Offset: 0x0000C5A4
		// (set) Token: 0x06000261 RID: 609 RVA: 0x0000E3BB File Offset: 0x0000C5BB
		public List<string> AutoCompleteList { get; set; }

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000262 RID: 610 RVA: 0x0000E3C4 File Offset: 0x0000C5C4
		// (set) Token: 0x06000263 RID: 611 RVA: 0x0000E3DB File Offset: 0x0000C5DB
		public bool CaseSensitive { get; set; }

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000264 RID: 612 RVA: 0x0000E3E4 File Offset: 0x0000C5E4
		// (set) Token: 0x06000265 RID: 613 RVA: 0x0000E3FB File Offset: 0x0000C5FB
		public int MinTypedCharacters { get; set; }

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000266 RID: 614 RVA: 0x0000E404 File Offset: 0x0000C604
		// (set) Token: 0x06000267 RID: 615 RVA: 0x0000E424 File Offset: 0x0000C624
		public int SelectedIndex
		{
			get
			{
				return this.listBox.SelectedIndex;
			}
			set
			{
				if (this.listBox.Items.Count != 0)
				{
					this.listBox.SelectedIndex = value;
				}
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000268 RID: 616 RVA: 0x0000E458 File Offset: 0x0000C658
		// (set) Token: 0x06000269 RID: 617 RVA: 0x0000E46F File Offset: 0x0000C66F
		public string Drug_ID { get; set; }

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x0600026B RID: 619 RVA: 0x0000E484 File Offset: 0x0000C684
		// (set) Token: 0x0600026A RID: 618 RVA: 0x0000E478 File Offset: 0x0000C678
		private List<string> CurrentAutoCompleteList { get; set; }

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x0600026C RID: 620 RVA: 0x0000E49C File Offset: 0x0000C69C
		private Form ParentForm
		{
			get
			{
				return base.Parent.FindForm();
			}
		}

		// Token: 0x0600026D RID: 621 RVA: 0x0000E4BC File Offset: 0x0000C6BC
		public void HideSuggestionListBox()
		{
			if (this.ParentForm != null)
			{
				this.panel.Hide();
				if (this.ParentForm.Controls.Contains(this.panel))
				{
					this.ParentForm.Controls.Remove(this.panel);
				}
			}
		}

		// Token: 0x0600026E RID: 622 RVA: 0x0000E51C File Offset: 0x0000C71C
		protected override void OnKeyDown(KeyEventArgs args)
		{
			if (args.KeyCode == Keys.Up)
			{
				this.MoveSelectionInListBox(this.SelectedIndex - 1);
				args.Handled = true;
			}
			else if (args.KeyCode == Keys.Down)
			{
				this.MoveSelectionInListBox(this.SelectedIndex + 1);
				args.Handled = true;
			}
			else if (args.KeyCode == Keys.Prior)
			{
				this.MoveSelectionInListBox(this.SelectedIndex - 10);
				args.Handled = true;
			}
			else if (args.KeyCode == Keys.Next)
			{
				this.MoveSelectionInListBox(this.SelectedIndex + 10);
				args.Handled = true;
			}
			else if (args.KeyCode == Keys.Return)
			{
				this.SelectItem();
				args.Handled = true;
			}
			else
			{
				base.OnKeyDown(args);
			}
		}

		// Token: 0x0600026F RID: 623 RVA: 0x0000E610 File Offset: 0x0000C810
		protected override void OnLostFocus(EventArgs e)
		{
			if (!this.panel.ContainsFocus)
			{
				base.OnLostFocus(e);
				this.HideSuggestionListBox();
			}
		}

		// Token: 0x06000270 RID: 624 RVA: 0x0000E640 File Offset: 0x0000C840
		protected override void OnTextChanged(EventArgs args)
		{
			if (!base.DesignMode)
			{
				this.ShowSuggests();
			}
			base.OnTextChanged(args);
			this.oldText = this.Text;
		}

		// Token: 0x06000271 RID: 625 RVA: 0x0000E674 File Offset: 0x0000C874
		private void listBox_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.SelectItem();
				e.Handled = true;
			}
		}

		// Token: 0x06000272 RID: 626 RVA: 0x0000E6A4 File Offset: 0x0000C8A4
		private void listBox_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.listBox.SelectedItem != null)
				{
					string[] array = this.listBox.SelectedItem.ToString().Trim().Split(new char[]
					{
						'-'
					});
					if (array.Length > 1)
					{
						this.txtDrug_ID.Text = array[0];
					}
				}
			}
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x06000273 RID: 627 RVA: 0x0000E728 File Offset: 0x0000C928
		private void listBox_MouseClick(object sender, MouseEventArgs e)
		{
			this.SelectItem();
		}

		// Token: 0x06000274 RID: 628 RVA: 0x0000E732 File Offset: 0x0000C932
		private void listBox_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			this.SelectItem();
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0000E73C File Offset: 0x0000C93C
		private void MoveSelectionInListBox(int Index)
		{
			if (Index <= -1)
			{
				this.SelectedIndex = 0;
			}
			else if (Index > this.listBox.Items.Count - 1)
			{
				this.SelectedIndex = this.listBox.Items.Count - 1;
			}
			else
			{
				this.SelectedIndex = Index;
			}
		}

		// Token: 0x06000276 RID: 630 RVA: 0x0000E7A4 File Offset: 0x0000C9A4
		private bool SelectItem()
		{
			if (this.listBox.Items.Count > 0 && this.SelectedIndex > -1)
			{
				string[] array = this.listBox.SelectedItem.ToString().Trim().Split(new char[]
				{
					'-'
				});
				if (array.Length > 1)
				{
					this.Text = array[1];
				}
				else
				{
					this.Text = this.listBox.SelectedItem.ToString();
				}
				this.HideSuggestionListBox();
			}
			return true;
		}

		// Token: 0x06000277 RID: 631 RVA: 0x0000E840 File Offset: 0x0000CA40
		private void ShowSuggests()
		{
			if (this.Text.Length >= this.MinTypedCharacters)
			{
				this.panel.SuspendLayout();
				if (this.Text.Length > 0 && this.oldText == this.Text.Substring(0, this.Text.Length - 1))
				{
					this.UpdateCurrentAutoCompleteList();
				}
				else if (this.oldText.Length > 0 && this.Text == this.oldText.Substring(0, this.oldText.Length - 1))
				{
					this.UpdateCurrentAutoCompleteList();
				}
				else
				{
					this.UpdateCurrentAutoCompleteList();
				}
				if (this.CurrentAutoCompleteList != null && this.CurrentAutoCompleteList.Count > 0)
				{
					this.panel.Show();
					this.panel.BringToFront();
					this.listBox_SelectedIndexChanged(this.listBox, new EventArgs());
					base.Focus();
				}
				else
				{
					this.HideSuggestionListBox();
				}
				this.panel.ResumeLayout(true);
			}
			else
			{
				this.HideSuggestionListBox();
			}
		}

		// Token: 0x06000278 RID: 632 RVA: 0x0000E984 File Offset: 0x0000CB84
		private void UpdateCurrentAutoCompleteList()
		{
			this.CurrentAutoCompleteList.Clear();
			foreach (string text in this.AutoCompleteList)
			{
				if (this.CaseSensitive)
				{
					if (text.IndexOf(this.Text) > -1)
					{
						this.CurrentAutoCompleteList.Add(text.Split(new char[]
						{
							'@'
						})[1]);
					}
				}
				else if (text.ToLower().IndexOf(this.Text.ToLower()) > -1)
				{
					this.CurrentAutoCompleteList.Add(text.Split(new char[]
					{
						'@'
					})[1]);
				}
			}
			this.UpdateListBoxItems();
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0000EA80 File Offset: 0x0000CC80
		private void UpdateListBoxItems()
		{
			try
			{
				if (this.ParentForm != null)
				{
					this.panel.Width = base.Width;
					this.panel.Height = this.ParentForm.ClientSize.Height - base.Height - base.Location.Y;
					this.panel.Location = base.Location + new Size(0, base.Height);
					if (!this.ParentForm.Controls.Contains(this.panel))
					{
						this.ParentForm.Controls.Add(this.panel);
					}
					((CurrencyManager)this.listBox.BindingContext[this.CurrentAutoCompleteList]).Refresh();
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x040000FA RID: 250
		private ListBox listBox;

		// Token: 0x040000FB RID: 251
		private string oldText;

		// Token: 0x040000FC RID: 252
		private Panel panel;
	}
}
