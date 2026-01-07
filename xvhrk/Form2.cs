using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace xvhrk
{
	// Token: 0x02000008 RID: 8
	[DesignerGenerated]
	public partial class Form2 : Form
	{
		// Token: 0x06000034 RID: 52 RVA: 0x00015F94 File Offset: 0x00014394
		[DebuggerNonUserCode]
		public Form2()
		{
			Form2.__ENCAddToList(this);
			this.InitializeComponent();
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00015FAC File Offset: 0x000143AC
		[DebuggerNonUserCode]
		private static void __ENCAddToList(object value)
		{
			List<WeakReference> _ENCList = Form2.__ENCList;
			checked
			{
				lock (_ENCList)
				{
					bool flag = Form2.__ENCList.Count == Form2.__ENCList.Capacity;
					if (flag)
					{
						int num = 0;
						int num2 = 0;
						int num3 = Form2.__ENCList.Count - 1;
						int num4 = num2;
						for (;;)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							WeakReference weakReference = Form2.__ENCList[num4];
							flag = weakReference.IsAlive;
							if (flag)
							{
								bool flag2 = num4 != num;
								if (flag2)
								{
									Form2.__ENCList[num] = Form2.__ENCList[num4];
								}
								num++;
							}
							num4++;
						}
						Form2.__ENCList.RemoveRange(num, Form2.__ENCList.Count - num);
						Form2.__ENCList.Capacity = Form2.__ENCList.Count;
					}
					Form2.__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
				}
			}
		}

		// Token: 0x04000016 RID: 22
		private static List<WeakReference> __ENCList = new List<WeakReference>();
	}
}
