using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using Janus.Windows.UI.Dock;
using Janus.Windows.UI.Dock.Internal;

namespace Janus.Windows.UI.Design
{
	// Token: 0x0200015B RID: 347
	public class UIPanelDesigner : UIPanelBaseDesigner
	{
		// Token: 0x06001D61 RID: 7521 RVA: 0x000B885B File Offset: 0x000B6A5B
		private new UIPanel a()
		{
			return (UIPanel)this.a;
		}

		// Token: 0x06001D62 RID: 7522 RVA: 0x000B8868 File Offset: 0x000B6A68
		public override void Initialize(IComponent component)
		{
			base.Initialize(component);
			this.a = component;
		}

		// Token: 0x06001D63 RID: 7523 RVA: 0x000B8878 File Offset: 0x000B6A78
		private void a(object A_1, EventArgs A_2)
		{
			UIPanel uipanel = new UIPanel();
			if (this.Control.Container != null)
			{
				this.Control.Container.Add(uipanel);
				this.Control.Container.Add(uipanel.InnerContainer);
			}
			uipanel.ParentGroup = this.a().ParentGroup;
		}

		// Token: 0x06001D64 RID: 7524 RVA: 0x000B88D0 File Offset: 0x000B6AD0
		private void b(object A_1, EventArgs A_2)
		{
			if (this.a().ParentGroup != null && this.a().ParentGroup.k())
			{
				this.a(this.a().ParentGroup, PanelGroupStyle.HorizontalTiles);
				return;
			}
			this.a(this.a(), PanelGroupStyle.HorizontalTiles);
		}

		// Token: 0x06001D65 RID: 7525 RVA: 0x000B891C File Offset: 0x000B6B1C
		private void c(object A_1, EventArgs A_2)
		{
			if (this.a().ParentGroup != null && this.a().ParentGroup.k())
			{
				this.a(this.a().ParentGroup, PanelGroupStyle.VerticalTiles);
				return;
			}
			this.a(this.a(), PanelGroupStyle.VerticalTiles);
		}

		// Token: 0x06001D66 RID: 7526 RVA: 0x000B8968 File Offset: 0x000B6B68
		private void d(object A_1, EventArgs A_2)
		{
			this.a(this.a(), PanelGroupStyle.Tab);
		}

		// Token: 0x06001D67 RID: 7527 RVA: 0x000B8977 File Offset: 0x000B6B77
		private void e(object A_1, EventArgs A_2)
		{
			this.a(this.a(), PanelGroupStyle.OfficeTaskPane);
		}

		// Token: 0x06001D68 RID: 7528 RVA: 0x000B8986 File Offset: 0x000B6B86
		private void f(object A_1, EventArgs A_2)
		{
			this.a(this.a(), PanelGroupStyle.OutlookNavigator);
		}

		// Token: 0x06001D69 RID: 7529 RVA: 0x000B8998 File Offset: 0x000B6B98
		private void a(UIPanelBase A_1, PanelGroupStyle A_2)
		{
			IDesignerHost designerHost = (IDesignerHost)this.GetService(typeof(IDesignerHost));
			DesignerTransaction designerTransaction = null;
			if (designerHost != null)
			{
				designerTransaction = designerHost.CreateTransaction(global::a.a("ᒬᓛᓎᓊᓝᓎᒉᒰᓛᓘᓞᓙ"));
			}
			PanelDropInfo panelDropInfo = new PanelDropInfo();
			panelDropInfo.a = true;
			panelDropInfo.a = A_1.DockStyle;
			panelDropInfo.a = A_2;
			panelDropInfo.a = A_1;
			panelDropInfo.a = 1;
			UIPanel uipanel = new UIPanel();
			A_1.PanelManager.Panels.Add(uipanel);
			if (this.Control.Container != null)
			{
				this.Control.Container.Add(uipanel);
				this.Control.Container.Add(uipanel.InnerContainer);
			}
			uipanel.Text = uipanel.Name;
			base.a().b(uipanel, panelDropInfo);
			if (designerTransaction != null)
			{
				designerTransaction.Commit();
			}
		}

		// Token: 0x04000C96 RID: 3222
		private object a;
	}
}
