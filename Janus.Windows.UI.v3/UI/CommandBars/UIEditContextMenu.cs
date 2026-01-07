using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.UI.Design;

namespace Janus.Windows.UI.CommandBars
{
	// Token: 0x02000132 RID: 306
	[DesignerSerializer(typeof(EditContextMenuSerializer), typeof(CodeDomSerializer))]
	[ProvideProperty("UseJanusEditMenu", typeof(Control))]
	[TypeConverter("System.ComponentModel.ExpandableObjectConverter")]
	public class UIEditContextMenu : UIContextMenu, IExtenderProvider
	{
		// Token: 0x06001C98 RID: 7320 RVA: 0x000B5C20 File Offset: 0x000B3E20
		internal UIEditContextMenu(UICommandManager manager)
		{
			this.b();
			this.a = manager;
		}

		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x06001C99 RID: 7321 RVA: 0x000B5C90 File Offset: 0x000B3E90
		// (set) Token: 0x06001C9A RID: 7322 RVA: 0x000B5C98 File Offset: 0x000B3E98
		[DefaultValue("Cu&t")]
		public string CutText
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					UICommand uicommand = this.Commands.b(global::a.a("ᓌᓖᓍᒬᓞᓝ"));
					if (uicommand != null)
					{
						uicommand.Text = value;
					}
				}
			}
		}

		// Token: 0x06001C9B RID: 7323 RVA: 0x000B5CDA File Offset: 0x000B3EDA
		internal new UICommandManager a()
		{
			return this.a;
		}

		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x06001C9C RID: 7324 RVA: 0x000B5CE2 File Offset: 0x000B3EE2
		// (set) Token: 0x06001C9D RID: 7325 RVA: 0x000B5CEC File Offset: 0x000B3EEC
		[DefaultValue("&Copy")]
		public string CopyText
		{
			get
			{
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					this.b = value;
					UICommand uicommand = this.Commands.b(global::a.a("ᓌᓖᓍᒬᓘᓙᓢ"));
					if (uicommand != null)
					{
						uicommand.Text = value;
					}
				}
			}
		}

		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x06001C9E RID: 7326 RVA: 0x000B5D2E File Offset: 0x000B3F2E
		// (set) Token: 0x06001C9F RID: 7327 RVA: 0x000B5D38 File Offset: 0x000B3F38
		[DefaultValue("&Undo")]
		public string UndoText
		{
			get
			{
				return this.c;
			}
			set
			{
				if (this.c != value)
				{
					this.c = value;
					UICommand uicommand = this.Commands.b(global::a.a("ᓌᓖᓍᒾᓗᓍᓘ"));
					if (uicommand != null)
					{
						uicommand.Text = value;
					}
				}
			}
		}

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x06001CA0 RID: 7328 RVA: 0x000B5D7A File Offset: 0x000B3F7A
		// (set) Token: 0x06001CA1 RID: 7329 RVA: 0x000B5D84 File Offset: 0x000B3F84
		[DefaultValue("&Paste")]
		public string PasteText
		{
			get
			{
				return this.d;
			}
			set
			{
				if (this.d != value)
				{
					this.d = value;
					UICommand uicommand = this.Commands.b(global::a.a("ᓌᓖᓍᒹᓊᓜᓝᓎ"));
					if (uicommand != null)
					{
						uicommand.Text = value;
					}
				}
			}
		}

		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x06001CA2 RID: 7330 RVA: 0x000B5DC6 File Offset: 0x000B3FC6
		// (set) Token: 0x06001CA3 RID: 7331 RVA: 0x000B5DD0 File Offset: 0x000B3FD0
		[DefaultValue("Select A&ll")]
		public string SelectAllText
		{
			get
			{
				return this.e;
			}
			set
			{
				if (this.e != value)
				{
					this.e = value;
					UICommand uicommand = this.Commands.b(global::a.a("ᓌᓖᓍᒼᓎᓕᓎᓌᓝᒪᓕᓕ"));
					if (uicommand != null)
					{
						uicommand.Text = value;
					}
				}
			}
		}

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x06001CA4 RID: 7332 RVA: 0x000B5E12 File Offset: 0x000B4012
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public new UICommandCollection Commands
		{
			get
			{
				return base.Commands;
			}
		}

		// Token: 0x06001CA5 RID: 7333 RVA: 0x000B5E1C File Offset: 0x000B401C
		private new void b()
		{
			UICommand uicommand = new UICommand(global::a.a("ᓌᓖᓍᒾᓗᓍᓘ"), this.UndoText);
			Image image = JNSBD.a(JNSAC.E());
			uicommand.Image = image;
			this.Commands.Add(uicommand);
			this.Commands.AddSeparator();
			uicommand = new UICommand(global::a.a("ᓌᓖᓍᒬᓞᓝ"), this.CutText);
			image = JNSBD.a(JNSAC.k());
			uicommand.Image = image;
			this.Commands.Add(uicommand);
			uicommand = new UICommand(global::a.a("ᓌᓖᓍᒬᓘᓙᓢ"), this.CopyText);
			image = JNSBD.a(JNSAC.j());
			uicommand.Image = image;
			this.Commands.Add(uicommand);
			uicommand = new UICommand(global::a.a("ᓌᓖᓍᒹᓊᓜᓝᓎ"), this.PasteText);
			image = JNSBD.a(JNSAC.B());
			uicommand.Image = image;
			this.Commands.Add(uicommand);
			this.Commands.AddSeparator();
			uicommand = new UICommand(global::a.a("ᓌᓖᓍᒼᓎᓕᓎᓌᓝᒪᓕᓕ"), this.SelectAllText);
			this.Commands.Add(uicommand);
		}

		// Token: 0x06001CA6 RID: 7334 RVA: 0x000B5F34 File Offset: 0x000B4134
		internal new void a(Control A_1)
		{
			this.a = A_1;
			base.VisualStyle = this.a.VisualStyle;
			base.a(this.a.VisualStyleManager);
			base.Office2007ColorScheme = this.a.Office2007ColorScheme;
			if (base.Office2007ColorScheme == Office2007ColorScheme.Default)
			{
				base.Office2007ColorScheme = JNSBD.a(VisualStyleManager.DefaultOffice2007ColorScheme);
			}
			base.Office2007CustomColor = this.a.Office2007CustomColor;
			if (base.Office2007CustomColor.IsEmpty)
			{
				base.Office2007CustomColor = VisualStyleManager.DefaultOffice2007CustomColor;
			}
			if (this.a.UseThemes)
			{
				base.UseThemes = InheritableBoolean.True;
			}
			else
			{
				base.UseThemes = InheritableBoolean.False;
			}
			if (this.c() == null)
			{
				return;
			}
			UICommand uicommand = this.Commands.b(global::a.a("ᓌᓖᓍᒾᓗᓍᓘ"));
			if (uicommand != null)
			{
				uicommand.IsEnabled = (this.c().CanUndo && !this.c().ReadOnly);
				if (this.c == global::a.a("ᒏᒾᓗᓍᓘ"))
				{
					uicommand.Text = this.a.BuiltInTexts[CommandsBuiltInText.UndoText];
				}
			}
			uicommand = this.Commands.b(global::a.a("ᓌᓖᓍᒹᓊᓜᓝᓎ"));
			if (uicommand != null)
			{
				if (this.c().ReadOnly)
				{
					uicommand.IsEnabled = false;
				}
				else if (Clipboard.GetDataObject().GetDataPresent(DataFormats.Text))
				{
					uicommand.IsEnabled = true;
				}
				else
				{
					uicommand.IsEnabled = false;
				}
				if (this.d == global::a.a("ᒏᒹᓊᓜᓝᓎ"))
				{
					uicommand.Text = this.a.BuiltInTexts[CommandsBuiltInText.PasteText];
				}
			}
			uicommand = this.Commands.b(global::a.a("ᓌᓖᓍᒬᓘᓙᓢ"));
			if (uicommand != null)
			{
				if (this.c().SelectionLength > 0)
				{
					uicommand.IsEnabled = true;
				}
				else
				{
					uicommand.IsEnabled = false;
				}
				if (this.b == global::a.a("ᒏᒬᓘᓙᓢ"))
				{
					uicommand.Text = this.a.BuiltInTexts[CommandsBuiltInText.CopyText];
				}
			}
			uicommand = this.Commands.b(global::a.a("ᓌᓖᓍᒬᓞᓝ"));
			if (uicommand != null)
			{
				if (this.c().SelectionLength > 0 && !this.c().ReadOnly)
				{
					uicommand.IsEnabled = true;
				}
				else
				{
					uicommand.IsEnabled = false;
				}
				if (this.a == global::a.a("ᒬᓞᒏᓝ"))
				{
					uicommand.Text = this.a.BuiltInTexts[CommandsBuiltInText.CutText];
				}
			}
			uicommand = this.Commands.b(global::a.a("ᓌᓖᓍᒼᓎᓕᓎᓌᓝᒪᓕᓕ"));
			if (uicommand != null)
			{
				if (this.c().SelectionLength < this.c().Text.Length)
				{
					uicommand.IsEnabled = true;
				}
				else
				{
					uicommand.IsEnabled = false;
				}
				if (this.e == global::a.a("ᒼᓎᓕᓎᓌᓝᒉᒪᒏᓕᓕ"))
				{
					uicommand.Text = this.a.BuiltInTexts[CommandsBuiltInText.SelectAllText];
				}
			}
		}

		// Token: 0x06001CA7 RID: 7335 RVA: 0x000B6220 File Offset: 0x000B4420
		internal new TextBoxBase c()
		{
			if (this.a != null)
			{
				if (this.a is TextBoxBase)
				{
					return (TextBoxBase)this.a;
				}
				if (this.a is ITextBoxOwner)
				{
					return ((ITextBoxOwner)this.a).TextBoxControl;
				}
			}
			return null;
		}

		// Token: 0x06001CA8 RID: 7336 RVA: 0x000B626D File Offset: 0x000B446D
		bool IExtenderProvider.CanExtend(object target)
		{
			return target is TextBoxBase || target is ITextBoxOwner;
		}

		// Token: 0x06001CA9 RID: 7337 RVA: 0x000B6284 File Offset: 0x000B4484
		[DefaultValue(false)]
		public bool GetUseJanusEditMenu(Control control)
		{
			return this.a != null && this.a.Contains(control);
		}

		// Token: 0x06001CAA RID: 7338 RVA: 0x000B629F File Offset: 0x000B449F
		internal new ContextMenu d()
		{
			if (this.a == null)
			{
				this.a = new ContextMenu();
			}
			return this.a;
		}

		// Token: 0x06001CAB RID: 7339 RVA: 0x000B62BC File Offset: 0x000B44BC
		public void SetUseJanusEditMenu(Control control, bool value)
		{
			if (control != null)
			{
				if (this.a == null)
				{
					this.a = new ArrayList();
				}
				if (this.a.Contains(control))
				{
					if (control.ContextMenu == this.d())
					{
						control.ContextMenu = null;
					}
					control.Disposed -= this.a;
					this.a.Remove(control);
					this.SetUseJanusEditMenu(control, false);
				}
				try
				{
					if (value)
					{
						if (control is TextBoxBase)
						{
							control.ContextMenu = this.d();
						}
						control.Disposed += this.a;
						this.a.Add(control);
					}
					if (control is ITextBoxOwner)
					{
						((ITextBoxOwner)control).UseDefaultMenu = !value;
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x06001CAC RID: 7340 RVA: 0x000B6390 File Offset: 0x000B4590
		private new void a(object A_1, EventArgs A_2)
		{
			this.SetUseJanusEditMenu(A_1 as Control, false);
		}

		// Token: 0x04000BFB RID: 3067
		private new string a = global::a.a("ᒬᓞᒏᓝ");

		// Token: 0x04000BFC RID: 3068
		private new UICommandManager a;

		// Token: 0x04000BFD RID: 3069
		private new string b = global::a.a("ᒏᒬᓘᓙᓢ");

		// Token: 0x04000BFE RID: 3070
		private new string c = global::a.a("ᒏᒾᓗᓍᓘ");

		// Token: 0x04000BFF RID: 3071
		private string d = global::a.a("ᒏᒹᓊᓜᓝᓎ");

		// Token: 0x04000C00 RID: 3072
		private string e = global::a.a("ᒼᓎᓕᓎᓌᓝᒉᒪᒏᓕᓕ");

		// Token: 0x04000C01 RID: 3073
		private new ContextMenu a;

		// Token: 0x04000C02 RID: 3074
		internal new ArrayList a;
	}
}
