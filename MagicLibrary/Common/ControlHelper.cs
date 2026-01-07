using System;
using System.Windows.Forms;

namespace Crownwood.Magic.Common
{
	// Token: 0x02000012 RID: 18
	public class ControlHelper
	{
		// Token: 0x060000A3 RID: 163 RVA: 0x00003914 File Offset: 0x00002914
		public static void RemoveAll(Control control)
		{
			if (control != null && control.Controls.Count > 0)
			{
				Button button = null;
				Form form = control.FindForm();
				if (form != null)
				{
					button = new Button();
					button.Visible = false;
					form.Controls.Add(button);
					form.ActiveControl = button;
				}
				control.Controls.Clear();
				if (form != null)
				{
					button.Dispose();
					form.Controls.Remove(button);
				}
			}
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00003980 File Offset: 0x00002980
		public static void Remove(Control.ControlCollection coll, Control item)
		{
			if (coll != null && item != null)
			{
				Button button = null;
				Form form = item.FindForm();
				if (form != null)
				{
					button = new Button();
					button.Visible = false;
					form.Controls.Add(button);
					form.ActiveControl = button;
				}
				coll.Remove(item);
				if (form != null)
				{
					button.Dispose();
					form.Controls.Remove(button);
				}
			}
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x000039DB File Offset: 0x000029DB
		public static void RemoveAt(Control.ControlCollection coll, int index)
		{
			if (coll != null && index >= 0 && index < coll.Count)
			{
				ControlHelper.Remove(coll, coll[index]);
			}
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x000039FC File Offset: 0x000029FC
		public static void RemoveForm(Control source, Form form)
		{
			ContainerControl containerControl = source.FindForm();
			if (containerControl == null)
			{
				containerControl = (source as ContainerControl);
			}
			Button button = new Button();
			if (containerControl != null)
			{
				button.Visible = false;
				containerControl.Controls.Add(button);
				containerControl.ActiveControl = button;
			}
			form.Parent = null;
			if (containerControl != null)
			{
				button.Dispose();
				containerControl.Controls.Remove(button);
			}
		}
	}
}
