using System;
using System.Collections;
using System.Windows.Forms.Design;
using System.Windows.Forms.Design.Behavior;
using Janus.Windows.GridEX.EditControls;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x020000BF RID: 191
	public class EditBaseDesigner : ControlDesigner
	{
		// Token: 0x060014E6 RID: 5350 RVA: 0x0008199F File Offset: 0x0007FB9F
		public EditBaseDesigner()
		{
			base.AutoResizeHandles = true;
		}

		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x060014E7 RID: 5351 RVA: 0x000819B0 File Offset: 0x0007FBB0
		public override IList SnapLines
		{
			get
			{
				EditBase editBase = this.Control as EditBase;
				ArrayList arrayList = base.SnapLines as ArrayList;
				if (editBase != null && editBase.A() > 0)
				{
					arrayList.Add(new SnapLine(SnapLineType.Baseline, editBase.A(), SnapLinePriority.Medium));
				}
				return arrayList;
			}
		}

		// Token: 0x060014E8 RID: 5352 RVA: 0x000819F8 File Offset: 0x0007FBF8
		public override void InitializeNewComponent(IDictionary defaultValues)
		{
			base.InitializeNewComponent(defaultValues);
			EditBase editBase = base.Component as EditBase;
			editBase.Text = a.a("");
		}
	}
}
