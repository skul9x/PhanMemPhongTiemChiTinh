using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Janus.Windows.FilterEditor
{
	// Token: 0x0200000D RID: 13
	public class FilterEditorDesigner : ControlDesigner
	{
		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000BF RID: 191 RVA: 0x0000554C File Offset: 0x0000374C
		public override DesignerVerbCollection Verbs
		{
			get
			{
				DesignerVerb[] value = new DesignerVerb[]
				{
					new DesignerVerb(global::a.a("ᒭᓎᓏᓒᓗᓎᒉᓋᓞᓒᓕᓝᒖᓒᓗᒉᓝᓎᓡᓝᓜᒗᒗᒗ"), new EventHandler(this.a))
				};
				return new DesignerVerbCollection(value);
			}
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00005588 File Offset: 0x00003788
		private void a(object A_1, EventArgs A_2)
		{
			try
			{
				FilterEditor filterEditor = (FilterEditor)this.Control;
				BuiltInTextEditor builtInTextEditor = new BuiltInTextEditor(filterEditor.BuiltInTextList);
				builtInTextEditor.ShowDialog();
				if (builtInTextEditor.DialogResult == DialogResult.OK)
				{
					this.a();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
			}
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x000055E4 File Offset: 0x000037E4
		private void a()
		{
			FilterEditor filterEditor = this.Control as FilterEditor;
			PropertyDescriptor member = TypeDescriptor.GetProperties(filterEditor)[global::a.a("ᒫᓞᓒᓕᓝᒲᓗᒽᓎᓡᓝᓜᒭᓊᓝᓊ")];
			base.RaiseComponentChanging(member);
			base.RaiseComponentChanged(member, global::a.a(""), filterEditor.BuiltInTextsData);
		}
	}
}
