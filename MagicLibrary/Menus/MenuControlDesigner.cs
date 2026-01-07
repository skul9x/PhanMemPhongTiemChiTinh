using System;
using System.Collections;
using System.Windows.Forms.Design;

namespace Crownwood.Magic.Menus
{
	// Token: 0x0200008A RID: 138
	public class MenuControlDesigner : ParentControlDesigner
	{
		// Token: 0x17000174 RID: 372
		// (get) Token: 0x060007D5 RID: 2005 RVA: 0x00027D9C File Offset: 0x00026D9C
		public override ICollection AssociatedComponents
		{
			get
			{
				ICollection result;
				if (base.Control is MenuControl)
				{
					result = ((MenuControl)base.Control).MenuCommands;
				}
				else
				{
					result = base.AssociatedComponents;
				}
				return result;
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x060007D6 RID: 2006 RVA: 0x00027DD4 File Offset: 0x00026DD4
		protected override bool DrawGrid
		{
			get
			{
				return false;
			}
		}
	}
}
