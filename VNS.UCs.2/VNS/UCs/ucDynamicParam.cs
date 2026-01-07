using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using RicherTextBox;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.UCs
{
	// Token: 0x0200001D RID: 29
	public class ucDynamicParam : UserControl
	{
		// Token: 0x14000013 RID: 19
		// (add) Token: 0x0600027D RID: 637 RVA: 0x0000FBF0 File Offset: 0x0000DDF0
		// (remove) Token: 0x0600027E RID: 638 RVA: 0x0000FC2C File Offset: 0x0000DE2C
		public event ucDynamicParam.OnEnterKey _OnEnterKey;

		// Token: 0x0600027F RID: 639 RVA: 0x0000FC68 File Offset: 0x0000DE68
		public ucDynamicParam()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000280 RID: 640 RVA: 0x0000FCE0 File Offset: 0x0000DEE0
		public ucDynamicParam(DataRow dr, bool AutoSaveWhenEnterKey)
		{
			this.InitializeComponent();
			this.dr = dr;
			this.AutoSaveWhenEnterKey = AutoSaveWhenEnterKey;
			this.txtValue._OnKeyDown += this.txtValue_KeyDown;
			this.txtValue._OnLostFocus += this.txtValue_LostFocus;
			this.txtValue._OnTextChanged += this.txtValue_TextChanged;
		}

		// Token: 0x06000281 RID: 641 RVA: 0x0000FDB0 File Offset: 0x0000DFB0
		private void txtValue_LostFocus(object sender, EventArgs e)
		{
			if (!this.isSaved)
			{
				this.Save();
			}
			if (!this.hasAutoCorrect)
			{
				this.AutoCorrectLastWord();
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000282 RID: 642 RVA: 0x0000FDE0 File Offset: 0x0000DFE0
		// (set) Token: 0x06000283 RID: 643 RVA: 0x0000FDF7 File Offset: 0x0000DFF7
		public bool _RichTextbox { get; set; }

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000284 RID: 644 RVA: 0x0000FE00 File Offset: 0x0000E000
		// (set) Token: 0x06000285 RID: 645 RVA: 0x0000FE1D File Offset: 0x0000E01D
		public bool _AcceptTab
		{
			get
			{
				return this.txtValue._AcceptsTab;
			}
			set
			{
				this.txtValue._AcceptsTab = value;
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000286 RID: 646 RVA: 0x0000FE30 File Offset: 0x0000E030
		// (set) Token: 0x06000287 RID: 647 RVA: 0x0000FE48 File Offset: 0x0000E048
		public bool _useRtf
		{
			get
			{
				return this.useRtf;
			}
			set
			{
				this.useRtf = value;
				this.txtValue.FindReplaceVisible = value;
				this.txtValue.ToolStripVisible = value;
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000288 RID: 648 RVA: 0x0000FE6C File Offset: 0x0000E06C
		// (set) Token: 0x06000289 RID: 649 RVA: 0x0000FE89 File Offset: 0x0000E089
		public bool _ReadOnly
		{
			get
			{
				return this.txtValue._Readonly;
			}
			set
			{
				this.txtValue._Readonly = value;
			}
		}

		// Token: 0x0600028A RID: 650 RVA: 0x0000FE99 File Offset: 0x0000E099
		private void txtValue_TextChanged(object sender, EventArgs e)
		{
			this.hasAutoCorrect = false;
			this.isSaved = false;
		}

		// Token: 0x0600028B RID: 651 RVA: 0x0000FEAC File Offset: 0x0000E0AC
		private void txtValue_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				if (this.AutoSaveWhenEnterKey)
				{
					this.Save();
				}
				if (this._OnEnterKey != null)
				{
					if (!this.hasAutoCorrect)
					{
						this.AutoCorrectLastWord();
					}
					this._OnEnterKey(this);
				}
			}
			if (e.KeyCode == Keys.Space)
			{
				this.spacekey = true;
				this.AutoCorrectLastWord();
				this.spacekey = false;
			}
		}

		// Token: 0x0600028C RID: 652 RVA: 0x0000FF38 File Offset: 0x0000E138
		private void AutoCorrectLastWord()
		{
			try
			{
				this.AllowRtbTextChanged = false;
				int selectionStart = this.txtValue.rtbDocument.SelectionStart;
				if (this.spacekey)
				{
					this.txtValue.Text.Insert(selectionStart, " ");
				}
				int num = this.txtValue.Text.Substring(0, selectionStart).LastIndexOf(' ');
				if (num < 0)
				{
					num = 0;
				}
				int end = selectionStart;
				string text = Utility.DoTrim(this.txtValue.Text.Substring(0, selectionStart)).Split(new char[]
				{
					' '
				}).Last<string>().Split(new char[]
				{
					'\n'
				}).Last<string>().Replace("\n", "").Replace("\t", "").Replace("\v", "").Replace("\r", "").Replace("\f", "").Replace("\b", "").Replace("\a", "").Replace("\0", "").Replace("\\", "").Replace("\"", "").Replace("'", "");
				DmucChung dmucChung = new Select().From(DmucChung.Schema).Where(DmucChung.Columns.Loai).IsEqualTo("AUTOCORRECT").And(DmucChung.Columns.Ma).IsEqualTo(text).ExecuteSingle<DmucChung>();
				if (dmucChung != null)
				{
					this.txtValue.rtbDocument.Find(text, num, end, RichTextBoxFinds.None);
					if (this.txtValue.rtbDocument.SelectionLength > 0)
					{
						this.txtValue.rtbDocument.SelectedText = Utility.DoTrim(dmucChung.Ten);
					}
				}
				this.AllowRtbTextChanged = true;
				this.hasAutoCorrect = true;
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600028D RID: 653 RVA: 0x0001016C File Offset: 0x0000E36C
		public void FocusMe()
		{
			this.txtValue.Select();
			this.txtValue.Focus();
		}

		// Token: 0x0600028E RID: 654 RVA: 0x00010188 File Offset: 0x0000E388
		public void Init()
		{
			try
			{
				if (this.dr != null)
				{
					this.lblName.Dock = (Utility.Byte2Bool(this.dr[DynamicField.Columns.TopLabel]) ? DockStyle.Top : DockStyle.Left);
					this._useRtf = Utility.Byte2Bool(this.dr[DynamicField.Columns.Rtxt]);
					this._AcceptTab = Utility.Byte2Bool(this.dr[DynamicField.Columns.Rtxt]);
					if (!this.useRtf)
					{
						this.txtValue.Text = Utility.sDbnull(this.dr[DynamicValue.Columns.Giatri], "");
					}
					else
					{
						this.txtValue.Rtf = Utility.sDbnull(this.dr[DynamicValue.Columns.Rtf], "");
					}
					if (this.onlyView)
					{
						this._useRtf = false;
						this._AcceptTab = false;
						this._ReadOnly = false;
					}
					this.txtValue._Multiline = this._useRtf;
					this.lblName.Text = Utility.sDbnull(this.dr[DynamicField.Columns.Mota], "") + "(" + Utility.sDbnull(this.dr[DynamicField.Columns.Ma], "") + ")";
					this.toolTip1.SetToolTip(this.lblName, Utility.sDbnull(this.dr[DynamicField.Columns.Ma], ""));
				}
				else
				{
					this.lblName.Text = "UnKnown";
					this.txtValue.Text = "";
				}
			}
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000290 RID: 656 RVA: 0x00010370 File Offset: 0x0000E570
		// (set) Token: 0x0600028F RID: 655 RVA: 0x00010360 File Offset: 0x0000E560
		public string _Mota
		{
			get
			{
				return this.lblName.Text;
			}
			set
			{
				this.lblName.Text = value;
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000292 RID: 658 RVA: 0x000103A0 File Offset: 0x0000E5A0
		// (set) Token: 0x06000291 RID: 657 RVA: 0x0001038D File Offset: 0x0000E58D
		public string _Giatri
		{
			get
			{
				return this.txtValue.Text;
			}
			set
			{
				this.txtValue.Text = value;
			}
		}

		// Token: 0x06000293 RID: 659 RVA: 0x000103C0 File Offset: 0x0000E5C0
		public void Save()
		{
			try
			{
				if (this.AllowSave)
				{
					List<DynamicValue> list = new List<DynamicValue>();
					if (this.dr != null)
					{
						DynamicValue dynamicValue;
						if (Utility.Int32Dbnull(this.dr["idValue"], -1) > 0)
						{
							dynamicValue = ReadOnlyRecord<DynamicValue>.FetchByID(Utility.Int32Dbnull(this.dr["idValue"], -1));
							dynamicValue.IsNew = false;
							dynamicValue.MarkOld();
						}
						else
						{
							dynamicValue = new DynamicValue();
							dynamicValue.IsNew = true;
						}
						dynamicValue.Id = (long)Utility.Int32Dbnull(this.dr["idValue"], -1);
						dynamicValue.Ma = Utility.sDbnull(this.dr[DynamicField.Columns.Ma], "-1");
						dynamicValue.Giatri = Utility.DoTrim(this.txtValue.Text);
						dynamicValue.Rtf = this.txtValue.Rtf;
						dynamicValue.ImageId = new long?(-1L);
						dynamicValue.IdChidinhchitiet = new long?((long)Utility.Int32Dbnull(this.dr[DynamicValue.Columns.IdChidinhchitiet], -1));
						list.Add(dynamicValue);
						clsHinhanh.UpdateDynamicValues(list);
						this.dr["idValue"] = dynamicValue.Id;
						this.isSaved = true;
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000294 RID: 660 RVA: 0x0001055C File Offset: 0x0000E75C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000295 RID: 661 RVA: 0x00010594 File Offset: 0x0000E794
		private void InitializeComponent()
		{
			this.components = new Container();
			this.lblName = new Label();
			this.panel1 = new Panel();
			this.toolTip1 = new ToolTip(this.components);
			this.txtValue = new RicherTextBox();
			this.panel1.SuspendLayout();
			base.SuspendLayout();
			this.lblName.Dock = DockStyle.Left;
			this.lblName.Font = new Font("Arial", 9f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.lblName.Location = new Point(0, 0);
			this.lblName.Name = "lblName";
			this.lblName.Size = new Size(257, 340);
			this.lblName.TabIndex = 1;
			this.lblName.Text = "Đối tượng:";
			this.panel1.Controls.Add(this.txtValue);
			this.panel1.Controls.Add(this.lblName);
			this.panel1.Dock = DockStyle.Fill;
			this.panel1.Location = new Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new Size(783, 340);
			this.panel1.TabIndex = 4;
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp";
			this.txtValue.AlignCenterVisible = true;
			this.txtValue.AlignLeftVisible = true;
			this.txtValue.AlignRightVisible = true;
			this.txtValue.AutoScroll = true;
			this.txtValue.BoldVisible = true;
			this.txtValue.BulletsVisible = false;
			this.txtValue.ChooseFontVisible = true;
			this.txtValue.Dock = DockStyle.Fill;
			this.txtValue.FindReplaceVisible = true;
			this.txtValue.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtValue.FontColorVisible = true;
			this.txtValue.FontFamilyVisible = true;
			this.txtValue.FontSizeVisible = true;
			this.txtValue.GroupAlignmentVisible = true;
			this.txtValue.GroupBoldUnderlineItalicVisible = true;
			this.txtValue.GroupFontColorVisible = true;
			this.txtValue.GroupFontNameAndSizeVisible = true;
			this.txtValue.GroupIndentationAndBulletsVisible = false;
			this.txtValue.GroupInsertVisible = false;
			this.txtValue.GroupSaveAndLoadVisible = true;
			this.txtValue.GroupZoomVisible = false;
			this.txtValue.INDENT = 10;
			this.txtValue.IndentVisible = true;
			this.txtValue.InsertPictureVisible = false;
			this.txtValue.ItalicVisible = true;
			this.txtValue.LoadVisible = true;
			this.txtValue.Location = new Point(257, 0);
			this.txtValue.Margin = new Padding(3, 5, 3, 5);
			this.txtValue.Name = "txtValue";
			this.txtValue.OutdentVisible = false;
			this.txtValue.Rtf = "{\\rtf1\\ansi\\ansicpg1252\\deff0\\deflang1033{\\fonttbl{\\f0\\fnil\\fcharset204 Microsoft Sans Serif;}}\r\n\\viewkind4\\uc1\\pard\\f0\\fs18\\par\r\n}\r\n";
			this.txtValue.SaveVisible = true;
			this.txtValue.SeparatorAlignVisible = true;
			this.txtValue.SeparatorBoldUnderlineItalicVisible = true;
			this.txtValue.SeparatorFontColorVisible = true;
			this.txtValue.SeparatorFontVisible = true;
			this.txtValue.SeparatorIndentAndBulletsVisible = false;
			this.txtValue.SeparatorInsertVisible = false;
			this.txtValue.SeparatorSaveLoadVisible = true;
			this.txtValue.Size = new Size(526, 340);
			this.txtValue.TabIndex = 0;
			this.txtValue.ToolStripVisible = true;
			this.txtValue.UnderlineVisible = true;
			this.txtValue.WordWrapVisible = true;
			this.txtValue.ZoomFactorTextVisible = false;
			this.txtValue.ZoomInVisible = false;
			this.txtValue.ZoomOutVisible = false;
			base.AutoScaleMode = AutoScaleMode.None;
			base.Controls.Add(this.panel1);
			base.Name = "ucDynamicParam";
			base.Size = new Size(783, 340);
			this.panel1.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x040000F9 RID: 249
		private DataRow dr = null;

		// Token: 0x040000FA RID: 250
		public bool AllowSave = true;

		// Token: 0x040000FB RID: 251
		private bool AutoSaveWhenEnterKey = false;

		// Token: 0x040000FC RID: 252
		public bool isSaved = false;

		// Token: 0x040000FE RID: 254
		private bool useRtf = false;

		// Token: 0x040000FF RID: 255
		private bool hasChanged = false;

		// Token: 0x04000100 RID: 256
		public bool onlyView = false;

		// Token: 0x04000101 RID: 257
		public bool hasAutoCorrect = false;

		// Token: 0x04000102 RID: 258
		public bool hasAutoCorrectOther = false;

		// Token: 0x04000103 RID: 259
		public bool AllowTxtChanged = true;

		// Token: 0x04000104 RID: 260
		public bool AllowRtbTextChanged = true;

		// Token: 0x04000105 RID: 261
		private bool spacekey = false;

		// Token: 0x04000106 RID: 262
		private IContainer components = null;

		// Token: 0x04000107 RID: 263
		private Panel panel1;

		// Token: 0x04000108 RID: 264
		private ToolTip toolTip1;

		// Token: 0x04000109 RID: 265
		public Label lblName;

		// Token: 0x0400010A RID: 266
		public RicherTextBox txtValue;

		// Token: 0x0200001E RID: 30
		// (Invoke) Token: 0x06000297 RID: 663
		public delegate void OnEnterKey(ucDynamicParam obj);
	}
}
