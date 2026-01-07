using System;
using System.ComponentModel;
using System.ComponentModel.Design;

namespace Janus.Windows.Ribbon.Design
{
	// Token: 0x020000E7 RID: 231
	internal class JNSCK : JNSBG
	{
		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000F7F RID: 3967 RVA: 0x000691D4 File Offset: 0x000673D4
		public override DesignerVerbCollection Verbs
		{
			get
			{
				DesignerVerbCollection verbs = base.Verbs;
				verbs.Add(new DesignerVerb(global::a.a("ᒷᓎᓠᒉᒫᓞᓝᓝᓘᓗ"), new EventHandler(this.a)));
				verbs.Add(new DesignerVerb(global::a.a("ᒷᓎᓠᒉᒬᓑᓎᓌᓔᒫᓘᓡ"), new EventHandler(this.b)));
				verbs.Add(new DesignerVerb(global::a.a("ᒷᓎᓠᒉᒬᓘᓖᓋᓘᒫᓘᓡ"), new EventHandler(this.c)));
				verbs.Add(new DesignerVerb(global::a.a("ᒷᓎᓠᒉᒬᓘᓗᓝᓊᓒᓗᓎᓛᒉᒬᓘᓗᓝᓛᓘᓕ"), new EventHandler(this.d)));
				verbs.Add(new DesignerVerb(global::a.a("ᒷᓎᓠᒉᒭᓛᓘᓙᒭᓘᓠᓗ"), new EventHandler(this.e)));
				verbs.Add(new DesignerVerb(global::a.a("ᒷᓎᓠᒉᒰᓊᓕᓕᓎᓛᓢ"), new EventHandler(this.f)));
				return verbs;
			}
		}

		// Token: 0x06000F80 RID: 3968 RVA: 0x000692B8 File Offset: 0x000674B8
		private void a(object A_1, EventArgs A_2)
		{
			this.a();
			ButtonCommand buttonCommand = new ButtonCommand();
			this.a(buttonCommand);
			if (buttonCommand.Site != null)
			{
				buttonCommand.Text = buttonCommand.Site.Name;
			}
		}

		// Token: 0x06000F81 RID: 3969 RVA: 0x000692F4 File Offset: 0x000674F4
		private void b(object A_1, EventArgs A_2)
		{
			this.a();
			CheckBoxCommand a_ = new CheckBoxCommand();
			this.a(a_);
		}

		// Token: 0x06000F82 RID: 3970 RVA: 0x00069314 File Offset: 0x00067514
		private void c(object A_1, EventArgs A_2)
		{
			this.a();
			ComboBoxCommand a_ = new ComboBoxCommand();
			this.a(a_);
		}

		// Token: 0x06000F83 RID: 3971 RVA: 0x00069334 File Offset: 0x00067534
		private void d(object A_1, EventArgs A_2)
		{
			this.a();
			ContainerControlCommand a_ = new ContainerControlCommand();
			this.a(a_);
		}

		// Token: 0x06000F84 RID: 3972 RVA: 0x00069354 File Offset: 0x00067554
		private void e(object A_1, EventArgs A_2)
		{
			this.a();
			DropDownCommand dropDownCommand = new DropDownCommand();
			this.a(dropDownCommand);
			if (dropDownCommand.Site != null)
			{
				dropDownCommand.Text = dropDownCommand.Site.Name;
			}
		}

		// Token: 0x06000F85 RID: 3973 RVA: 0x00069390 File Offset: 0x00067590
		private void f(object A_1, EventArgs A_2)
		{
			this.a();
			Gallery a_ = new Gallery();
			this.a(a_);
		}

		// Token: 0x06000F86 RID: 3974 RVA: 0x000693B0 File Offset: 0x000675B0
		private void a(CommandBase A_1)
		{
			this.a();
			ButtonGroup buttonGroup = (ButtonGroup)base.Component;
			buttonGroup.Commands.Add(A_1);
		}

		// Token: 0x06000F87 RID: 3975 RVA: 0x000693DC File Offset: 0x000675DC
		private void a()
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
