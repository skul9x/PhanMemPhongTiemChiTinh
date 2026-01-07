using System;
using System.ComponentModel;
using System.ComponentModel.Design;

namespace Janus.Windows.Ribbon.Design
{
	// Token: 0x020000D8 RID: 216
	internal class JNSBP : JNSBG
	{
		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000F1B RID: 3867 RVA: 0x0006656C File Offset: 0x0006476C
		public override DesignerVerbCollection Verbs
		{
			get
			{
				DesignerVerbCollection verbs = base.Verbs;
				verbs.Add(new DesignerVerb(global::a.a("ᒷᓎᓠᒉᒫᓞᓝᓝᓘᓗ"), new EventHandler(this.c)));
				verbs.Add(new DesignerVerb(global::a.a("ᒷᓎᓠᒉᒫᓞᓝᓝᓘᓗᒉᒰᓛᓘᓞᓙ"), new EventHandler(this.d)));
				verbs.Add(new DesignerVerb(global::a.a("ᒷᓎᓠᒉᒬᓑᓎᓌᓔᒫᓘᓡ"), new EventHandler(this.e)));
				verbs.Add(new DesignerVerb(global::a.a("ᒷᓎᓠᒉᒬᓘᓖᓋᓘᒫᓘᓡ"), new EventHandler(this.f)));
				verbs.Add(new DesignerVerb(global::a.a("ᒷᓎᓠᒉᒽᓎᓡᓝᒫᓘᓡ"), new EventHandler(this.b)));
				verbs.Add(new DesignerVerb(global::a.a("ᒷᓎᓠᒉᒬᓘᓗᓝᓊᓒᓗᓎᓛᒉᒬᓘᓗᓝᓛᓘᓕ"), new EventHandler(this.g)));
				verbs.Add(new DesignerVerb(global::a.a("ᒷᓎᓠᒉᒭᓛᓘᓙᒭᓘᓠᓗ"), new EventHandler(this.h)));
				verbs.Add(new DesignerVerb(global::a.a("ᒷᓎᓠᒉᒰᓊᓕᓕᓎᓛᓢ"), new EventHandler(this.i)));
				verbs.Add(new DesignerVerb(global::a.a("ᒷᓎᓠᒉᒼᓎᓙᓊᓛᓊᓝᓘᓛ"), new EventHandler(this.a)));
				verbs.Add(new DesignerVerb(global::a.a("ᒷᓎᓠᒉᒫᓘᓡ"), new EventHandler(this.j)));
				return verbs;
			}
		}

		// Token: 0x06000F1C RID: 3868 RVA: 0x000666D5 File Offset: 0x000648D5
		public override void Initialize(IComponent component)
		{
			base.Initialize(component);
		}

		// Token: 0x06000F1D RID: 3869 RVA: 0x000666E0 File Offset: 0x000648E0
		private void a(object A_1, EventArgs A_2)
		{
			this.a();
			SeparatorCommand a_ = new SeparatorCommand();
			this.a(a_);
		}

		// Token: 0x06000F1E RID: 3870 RVA: 0x00066700 File Offset: 0x00064900
		private void b(object A_1, EventArgs A_2)
		{
			this.a();
			TextBoxCommand a_ = new TextBoxCommand();
			this.a(a_);
		}

		// Token: 0x06000F1F RID: 3871 RVA: 0x00066720 File Offset: 0x00064920
		private void c(object A_1, EventArgs A_2)
		{
			this.a();
			ButtonCommand buttonCommand = new ButtonCommand();
			this.a(buttonCommand);
			if (buttonCommand.Site != null)
			{
				buttonCommand.Text = buttonCommand.Site.Name;
			}
		}

		// Token: 0x06000F20 RID: 3872 RVA: 0x0006675C File Offset: 0x0006495C
		private void d(object A_1, EventArgs A_2)
		{
			this.a();
			ButtonGroup a_ = new ButtonGroup();
			this.a(a_);
		}

		// Token: 0x06000F21 RID: 3873 RVA: 0x0006677C File Offset: 0x0006497C
		private void e(object A_1, EventArgs A_2)
		{
			this.a();
			CheckBoxCommand a_ = new CheckBoxCommand();
			this.a(a_);
		}

		// Token: 0x06000F22 RID: 3874 RVA: 0x0006679C File Offset: 0x0006499C
		private void f(object A_1, EventArgs A_2)
		{
			this.a();
			ComboBoxCommand a_ = new ComboBoxCommand();
			this.a(a_);
		}

		// Token: 0x06000F23 RID: 3875 RVA: 0x000667BC File Offset: 0x000649BC
		private void g(object A_1, EventArgs A_2)
		{
			this.a();
			ContainerControlCommand a_ = new ContainerControlCommand();
			this.a(a_);
		}

		// Token: 0x06000F24 RID: 3876 RVA: 0x000667DC File Offset: 0x000649DC
		private void h(object A_1, EventArgs A_2)
		{
			this.a();
			DropDownCommand dropDownCommand = new DropDownCommand();
			this.a(dropDownCommand);
			if (dropDownCommand.Site != null)
			{
				dropDownCommand.Text = dropDownCommand.Site.Name;
			}
		}

		// Token: 0x06000F25 RID: 3877 RVA: 0x00066818 File Offset: 0x00064A18
		private void i(object A_1, EventArgs A_2)
		{
			this.a();
			Gallery a_ = new Gallery();
			this.a(a_);
		}

		// Token: 0x06000F26 RID: 3878 RVA: 0x00066838 File Offset: 0x00064A38
		private void j(object A_1, EventArgs A_2)
		{
			this.a();
			CommandBox a_ = new CommandBox();
			this.a(a_);
		}

		// Token: 0x06000F27 RID: 3879 RVA: 0x00066858 File Offset: 0x00064A58
		private void a(CommandBase A_1)
		{
			this.a();
			if (base.Component is RibbonGroup)
			{
				RibbonGroup ribbonGroup = (RibbonGroup)base.Component;
				ribbonGroup.Commands.Add(A_1);
				return;
			}
			if (base.Component is CommandBox)
			{
				CommandBox commandBox = (CommandBox)base.Component;
				commandBox.Commands.Add(A_1);
			}
		}

		// Token: 0x06000F28 RID: 3880 RVA: 0x000668B8 File Offset: 0x00064AB8
		internal void a()
		{
			IComponentChangeService componentChangeService = (IComponentChangeService)this.GetService(typeof(IComponentChangeService));
			if (componentChangeService != null)
			{
				componentChangeService.OnComponentChanging(this, TypeDescriptor.GetProperties(this)[global::a.a("ᒮᓗᓊᓋᓕᓎᓍ")]);
				componentChangeService.OnComponentChanged(this, TypeDescriptor.GetProperties(this)[global::a.a("ᒮᓗᓊᓋᓕᓎᓍ")], null, null);
			}
		}
	}
}
