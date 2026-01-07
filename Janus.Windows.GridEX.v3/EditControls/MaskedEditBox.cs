using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Reflection;
using System.Windows.Forms;
using Janus.Windows.GridEX.Design;

namespace Janus.Windows.GridEX.EditControls
{
	// Token: 0x02000177 RID: 375
	[DefaultBindingProperty("Text")]
	[ToolboxItem(true)]
	[LicenseProvider(typeof(GridEXLicenseProvider))]
	public class MaskedEditBox : EditBase
	{
		// Token: 0x06001A12 RID: 6674 RVA: 0x0009AA95 File Offset: 0x00098C95
		public MaskedEditBox()
		{
			if (Assembly.GetCallingAssembly() != base.GetType().Assembly)
			{
				base.b();
			}
		}

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x06001A13 RID: 6675 RVA: 0x0009AAB5 File Offset: 0x00098CB5
		protected override TextBox DefaultEditControl
		{
			get
			{
				return new MaskEdit(false);
			}
		}

		// Token: 0x06001A14 RID: 6676 RVA: 0x0009AABD File Offset: 0x00098CBD
		private MaskEdit a()
		{
			return (MaskEdit)base.TextBox;
		}

		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x06001A15 RID: 6677 RVA: 0x0009AACA File Offset: 0x00098CCA
		// (set) Token: 0x06001A16 RID: 6678 RVA: 0x0009AAD7 File Offset: 0x00098CD7
		[DefaultValue("")]
		[Editor(typeof(InputMaskEditor), typeof(UITypeEditor))]
		[Description("Represents the input mask used when editing the control.")]
		public string Mask
		{
			get
			{
				return this.a().Mask;
			}
			set
			{
				this.a().Mask = value;
			}
		}

		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x06001A17 RID: 6679 RVA: 0x0009AAE5 File Offset: 0x00098CE5
		// (set) Token: 0x06001A18 RID: 6680 RVA: 0x0009AAF2 File Offset: 0x00098CF2
		[DefaultValue(true)]
		[Description("Indicates whether literals should be included when updating a masked value.")]
		public bool IncludeLiterals
		{
			get
			{
				return this.a().IncludeLiterals;
			}
			set
			{
				this.a().IncludeLiterals = value;
			}
		}

		// Token: 0x06001A19 RID: 6681 RVA: 0x0009AB00 File Offset: 0x00098D00
		public bool IsTextValid()
		{
			return this.a().IsTextValid();
		}

		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x06001A1A RID: 6682 RVA: 0x0009AB0D File Offset: 0x00098D0D
		// (set) Token: 0x06001A1B RID: 6683 RVA: 0x0009AB1A File Offset: 0x00098D1A
		[Description("Indicates whether the control should accept only numbers.")]
		[DefaultValue(false)]
		public bool Numeric
		{
			get
			{
				return this.a().Numeric;
			}
			set
			{
				this.a().Numeric = value;
			}
		}

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x06001A1C RID: 6684 RVA: 0x0009AB28 File Offset: 0x00098D28
		// (set) Token: 0x06001A1D RID: 6685 RVA: 0x0009AB35 File Offset: 0x00098D35
		[DefaultValue('_')]
		[Description("Represents the character used to prompt a user for input when a mask is used.")]
		public char PromptChar
		{
			get
			{
				return this.a().PromptChar;
			}
			set
			{
				this.a().PromptChar = value;
			}
		}

		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x06001A1E RID: 6686 RVA: 0x0009AB43 File Offset: 0x00098D43
		[Browsable(false)]
		public string UnmaskedText
		{
			get
			{
				return this.a().UnmaskedText;
			}
		}

		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x06001A1F RID: 6687 RVA: 0x0009AB50 File Offset: 0x00098D50
		// (set) Token: 0x06001A20 RID: 6688 RVA: 0x0009ABAE File Offset: 0x00098DAE
		public override string Text
		{
			get
			{
				if (this.a)
				{
					return base.Text;
				}
				string result;
				if (this.IncludeLiterals)
				{
					if (this.UnmaskedText == global::a.a(""))
					{
						result = global::a.a("");
					}
					else
					{
						result = this.a().f();
					}
				}
				else
				{
					result = this.UnmaskedText;
				}
				return result;
			}
			set
			{
				base.Text = value;
			}
		}

		// Token: 0x06001A21 RID: 6689 RVA: 0x0009ABB7 File Offset: 0x00098DB7
		protected override void OnTextBoxTextChanged(EventArgs e)
		{
			this.a = true;
			base.Text = base.TextBox.Text;
			this.a = false;
		}

		// Token: 0x04000AC4 RID: 2756
		private new bool a;
	}
}
