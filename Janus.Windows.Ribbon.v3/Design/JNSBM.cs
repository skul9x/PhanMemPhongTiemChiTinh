using System;
using System.ComponentModel;
using System.ComponentModel.Design;

namespace Janus.Windows.Ribbon.Design
{
	// Token: 0x020000D4 RID: 212
	internal class JNSBM : JNSBG
	{
		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000F13 RID: 3859 RVA: 0x000663A4 File Offset: 0x000645A4
		public override DesignerVerbCollection Verbs
		{
			get
			{
				DesignerVerbCollection verbs = base.Verbs;
				verbs.Add(new DesignerVerb(global::a.a("ᒷᓎᓠᒉᒰᓊᓕᓕᓎᓛᓢᒉᒲᓝᓎᓖ"), new EventHandler(this.a)));
				return verbs;
			}
		}

		// Token: 0x06000F14 RID: 3860 RVA: 0x000663DB File Offset: 0x000645DB
		public Gallery a()
		{
			return base.Component as Gallery;
		}

		// Token: 0x06000F15 RID: 3861 RVA: 0x000663E8 File Offset: 0x000645E8
		private void a(object A_1, EventArgs A_2)
		{
			this.a();
			GalleryItem galleryItem = new GalleryItem();
			this.a().GalleryItems.Add(galleryItem);
			if (galleryItem.Site != null)
			{
				galleryItem.Text = galleryItem.Site.Name;
			}
		}

		// Token: 0x06000F16 RID: 3862 RVA: 0x0006642C File Offset: 0x0006462C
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
