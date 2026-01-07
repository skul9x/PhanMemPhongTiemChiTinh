using System;
using System.Windows.Forms;

namespace Janus.Windows.UI.CommandBars
{
	// Token: 0x02000139 RID: 313
	public class CancelDialogEventArgs : EventArgs
	{
		// Token: 0x06001CBA RID: 7354 RVA: 0x000B6A3A File Offset: 0x000B4C3A
		internal CancelDialogEventArgs(UICommandManager commandManager, DialogType dialogType)
		{
			this.a = commandManager;
			this.a = dialogType;
		}

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x06001CBB RID: 7355 RVA: 0x000B6A50 File Offset: 0x000B4C50
		// (set) Token: 0x06001CBC RID: 7356 RVA: 0x000B6A58 File Offset: 0x000B4C58
		public bool Cancel
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x06001CBD RID: 7357 RVA: 0x000B6A61 File Offset: 0x000B4C61
		public DialogType DialogType
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x06001CBE RID: 7358 RVA: 0x000B6A6C File Offset: 0x000B4C6C
		// (set) Token: 0x06001CBF RID: 7359 RVA: 0x000B6B5A File Offset: 0x000B4D5A
		public Form Dialog
		{
			get
			{
				if (this.a == null)
				{
					switch (this.a)
					{
					case DialogType.Customize:
						this.a = new CustomizeForm();
						break;
					case DialogType.NewCommandBar:
						this.a = new NameCommandBarForm();
						break;
					case DialogType.RenameCommandBar:
						this.a = new NameCommandBarForm();
						this.a.Text = global::a.a("ᒻᓎᓗᓊᓖᓎᒉᒽᓘᓘᓕᓋᓊᓛ");
						break;
					case DialogType.Keyboard:
						this.a = new CustomizeKeyboardForm();
						break;
					}
				}
				if (this.a is CustomizeForm)
				{
					((CustomizeForm)this.a).a(this.a);
				}
				else if (this.a is CustomizeKeyboardForm)
				{
					((CustomizeKeyboardForm)this.a).a = this.a;
				}
				else if (this.a is NameCommandBarForm)
				{
					((NameCommandBarForm)this.a).a = this.a;
				}
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x04000C30 RID: 3120
		internal UICommandManager a;

		// Token: 0x04000C31 RID: 3121
		private bool a;

		// Token: 0x04000C32 RID: 3122
		private DialogType a;

		// Token: 0x04000C33 RID: 3123
		private Form a;
	}
}
