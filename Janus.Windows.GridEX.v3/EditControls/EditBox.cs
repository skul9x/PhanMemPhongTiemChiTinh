using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Reflection;
using System.Windows.Forms;

namespace Janus.Windows.GridEX.EditControls
{
	// Token: 0x020001B0 RID: 432
	[LicenseProvider(typeof(GridEXLicenseProvider))]
	[ToolboxItem(true)]
	[DefaultBindingProperty("Text")]
	[DefaultEvent("TextChanged")]
	public class EditBox : EditBase
	{
		// Token: 0x06001C20 RID: 7200 RVA: 0x000A9015 File Offset: 0x000A7215
		public EditBox()
		{
			if (Assembly.GetCallingAssembly() != base.GetType().Assembly)
			{
				base.b();
			}
		}

		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x06001C21 RID: 7201 RVA: 0x000A9035 File Offset: 0x000A7235
		// (set) Token: 0x06001C22 RID: 7202 RVA: 0x000A903D File Offset: 0x000A723D
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public override bool HasText
		{
			get
			{
				return base.HasText;
			}
			set
			{
				base.HasText = value;
			}
		}

		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x06001C23 RID: 7203 RVA: 0x000A9046 File Offset: 0x000A7246
		protected override TextBox DefaultEditControl
		{
			get
			{
				return new TextBox();
			}
		}

		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x06001C24 RID: 7204 RVA: 0x000A904D File Offset: 0x000A724D
		// (set) Token: 0x06001C25 RID: 7205 RVA: 0x000A905A File Offset: 0x000A725A
		[DefaultValue(false)]
		[Description("Indicates whether pressing ENTER in a multiline EditControl creates a new line of text in the control or activates the default button for the form.")]
		public bool AcceptsReturn
		{
			get
			{
				return base.TextBox.AcceptsReturn;
			}
			set
			{
				base.TextBox.AcceptsReturn = value;
			}
		}

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x06001C26 RID: 7206 RVA: 0x000A9068 File Offset: 0x000A7268
		// (set) Token: 0x06001C27 RID: 7207 RVA: 0x000A9075 File Offset: 0x000A7275
		[DefaultValue(false)]
		[Description("Indicates whether pressing the TAB key in a multiline edit box control types a TAB character in the control instead of moving the focus to the next control in the tab order.")]
		public bool AcceptsTab
		{
			get
			{
				return base.TextBox.AcceptsTab;
			}
			set
			{
				base.TextBox.AcceptsTab = value;
			}
		}

		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x06001C28 RID: 7208 RVA: 0x000A9083 File Offset: 0x000A7283
		// (set) Token: 0x06001C29 RID: 7209 RVA: 0x000A9090 File Offset: 0x000A7290
		[DefaultValue(false)]
		[Description("Indicates whether this is a multiline text box control.")]
		public bool Multiline
		{
			get
			{
				return base.TextBox.Multiline;
			}
			set
			{
				if (base.TextBox.Multiline != value)
				{
					base.TextBox.Multiline = value;
					base.RefreshLayout();
				}
			}
		}

		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x06001C2A RID: 7210 RVA: 0x000A90B2 File Offset: 0x000A72B2
		// (set) Token: 0x06001C2B RID: 7211 RVA: 0x000A90BF File Offset: 0x000A72BF
		[DefaultValue(true)]
		[Description("Indicates whether a multiline edit box control automatically wraps words to the beginning of the next line when necessary.")]
		public bool WordWrap
		{
			get
			{
				return base.TextBox.WordWrap;
			}
			set
			{
				base.TextBox.WordWrap = value;
			}
		}

		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x06001C2C RID: 7212 RVA: 0x000A90CD File Offset: 0x000A72CD
		// (set) Token: 0x06001C2D RID: 7213 RVA: 0x000A90DA File Offset: 0x000A72DA
		[Description("Represents the lines of text in a text box control.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string[] Lines
		{
			get
			{
				return base.TextBox.Lines;
			}
			set
			{
				base.TextBox.Lines = value;
			}
		}

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x06001C2E RID: 7214 RVA: 0x000A90E8 File Offset: 0x000A72E8
		// (set) Token: 0x06001C2F RID: 7215 RVA: 0x000A90F5 File Offset: 0x000A72F5
		[Description("Represents the character used to mask characters of a password in a single-line edit box control.")]
		[DefaultValue('\0')]
		public char PasswordChar
		{
			get
			{
				return base.TextBox.PasswordChar;
			}
			set
			{
				base.TextBox.PasswordChar = value;
			}
		}

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x06001C30 RID: 7216 RVA: 0x000A9103 File Offset: 0x000A7303
		// (set) Token: 0x06001C31 RID: 7217 RVA: 0x000A9110 File Offset: 0x000A7310
		[DefaultValue(ScrollBars.None)]
		[Description("Specifies which scroll bars should appear in a multiline TextBox control.")]
		public ScrollBars ScrollBars
		{
			get
			{
				return base.TextBox.ScrollBars;
			}
			set
			{
				base.TextBox.ScrollBars = value;
			}
		}

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x06001C32 RID: 7218 RVA: 0x000A911E File Offset: 0x000A731E
		// (set) Token: 0x06001C33 RID: 7219 RVA: 0x000A912B File Offset: 0x000A732B
		[Editor("System.Windows.Forms.Design.ListControlStringCollectionEditor, System.Design", typeof(UITypeEditor))]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public AutoCompleteStringCollection AutoCompleteCustomSource
		{
			get
			{
				return base.TextBox.AutoCompleteCustomSource;
			}
			set
			{
				base.TextBox.AutoCompleteCustomSource = value;
			}
		}

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x06001C34 RID: 7220 RVA: 0x000A9139 File Offset: 0x000A7339
		// (set) Token: 0x06001C35 RID: 7221 RVA: 0x000A9146 File Offset: 0x000A7346
		[DefaultValue(AutoCompleteMode.None)]
		public AutoCompleteMode AutoCompleteMode
		{
			get
			{
				return base.TextBox.AutoCompleteMode;
			}
			set
			{
				base.TextBox.AutoCompleteMode = value;
			}
		}

		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x06001C36 RID: 7222 RVA: 0x000A9154 File Offset: 0x000A7354
		// (set) Token: 0x06001C37 RID: 7223 RVA: 0x000A9161 File Offset: 0x000A7361
		[DefaultValue(AutoCompleteSource.None)]
		public AutoCompleteSource AutoCompleteSource
		{
			get
			{
				return base.TextBox.AutoCompleteSource;
			}
			set
			{
				base.TextBox.AutoCompleteSource = value;
			}
		}
	}
}
