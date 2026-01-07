using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x02000012 RID: 18
	public class ToolBarBtn : ToolBarButton
	{
		// Token: 0x06000095 RID: 149 RVA: 0x0000983C File Offset: 0x00007C3C
		[DebuggerNonUserCode]
		private static void __ENCAddToList(object value)
		{
			List<WeakReference> _ENCList = ToolBarBtn.__ENCList;
			bool flag = false;
			checked
			{
				try
				{
					Monitor.Enter(_ENCList, ref flag);
					bool flag2 = ToolBarBtn.__ENCList.Count == ToolBarBtn.__ENCList.Capacity;
					if (flag2)
					{
						int num = 0;
						int num2 = 0;
						int num3 = ToolBarBtn.__ENCList.Count - 1;
						int num4 = num2;
						for (;;)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							WeakReference weakReference = ToolBarBtn.__ENCList[num4];
							flag2 = weakReference.IsAlive;
							if (flag2)
							{
								bool flag3 = num4 != num;
								if (flag3)
								{
									ToolBarBtn.__ENCList[num] = ToolBarBtn.__ENCList[num4];
								}
								num++;
							}
							num4++;
						}
						ToolBarBtn.__ENCList.RemoveRange(num, ToolBarBtn.__ENCList.Count - num);
						ToolBarBtn.__ENCList.Capacity = ToolBarBtn.__ENCList.Count;
					}
					ToolBarBtn.__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
				}
				finally
				{
					bool flag3 = flag;
					if (flag3)
					{
						Monitor.Exit(_ENCList);
					}
				}
			}
		}

		// Token: 0x06000096 RID: 150 RVA: 0x0000994C File Offset: 0x00007D4C
		public ToolBarBtn(string pv_sText, string pv_sToolTipText, int pv_intImgIndex, bool pv_bDisplayText = false, bool pv_bSeperator = false, bool pv_bPopUp = false, ContextMenu pv_objCtxMenu = null) : base(Conversions.ToString(Interaction.IIf(pv_bDisplayText, pv_sText, "")))
		{
			ToolBarBtn.__ENCAddToList(this);
			if (pv_bSeperator)
			{
				this.Style = ToolBarButtonStyle.Separator;
			}
			else
			{
				if (pv_bPopUp)
				{
					this.Style = ToolBarButtonStyle.DropDownButton;
					bool flag = pv_objCtxMenu == null;
					if (!flag)
					{
						this.DropDownMenu = pv_objCtxMenu;
					}
				}
				this.ImageIndex = pv_intImgIndex;
				this.ToolTipText = pv_sToolTipText;
			}
		}

		// Token: 0x04000028 RID: 40
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		// Token: 0x04000029 RID: 41
		protected internal string mv_sRoleName;

		// Token: 0x0400002A RID: 42
		protected internal string mv_sDLLName;

		// Token: 0x0400002B RID: 43
		protected internal string mv_sFormName;

		// Token: 0x0400002C RID: 44
		protected internal string mv_sAssemblyName;

		// Token: 0x0400002D RID: 45
		protected internal string mv_sText;

		// Token: 0x0400002E RID: 46
		protected internal string mv_sToolTipText;

		// Token: 0x0400002F RID: 47
		protected internal int mv_iID;

		// Token: 0x04000030 RID: 48
		protected internal string mv_sInconPath;

		// Token: 0x04000031 RID: 49
		protected internal int mv_intImgIndex;

		// Token: 0x04000032 RID: 50
		protected internal string mv_sParameterList;
	}
}
