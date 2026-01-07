using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;

namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x02000007 RID: 7
	public class _MenuItem : MenuItem
	{
		// Token: 0x06000012 RID: 18 RVA: 0x00002218 File Offset: 0x00000618
		[DebuggerNonUserCode]
		private static void __ENCAddToList(object value)
		{
			List<WeakReference> _ENCList = _MenuItem.__ENCList;
			bool flag = false;
			checked
			{
				try
				{
					Monitor.Enter(_ENCList, ref flag);
					bool flag2 = _MenuItem.__ENCList.Count == _MenuItem.__ENCList.Capacity;
					if (flag2)
					{
						int num = 0;
						int num2 = 0;
						int num3 = _MenuItem.__ENCList.Count - 1;
						int num4 = num2;
						for (;;)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							WeakReference weakReference = _MenuItem.__ENCList[num4];
							flag2 = weakReference.IsAlive;
							if (flag2)
							{
								bool flag3 = num4 != num;
								if (flag3)
								{
									_MenuItem.__ENCList[num] = _MenuItem.__ENCList[num4];
								}
								num++;
							}
							num4++;
						}
						_MenuItem.__ENCList.RemoveRange(num, _MenuItem.__ENCList.Count - num);
						_MenuItem.__ENCList.Capacity = _MenuItem.__ENCList.Count;
					}
					_MenuItem.__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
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

		// Token: 0x06000013 RID: 19 RVA: 0x00002328 File Offset: 0x00000728
		public _MenuItem(string pv_sRoleName) : base(pv_sRoleName)
		{
			_MenuItem.__ENCAddToList(this);
		}

		// Token: 0x04000006 RID: 6
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		// Token: 0x04000007 RID: 7
		protected internal string mv_sDLLName;

		// Token: 0x04000008 RID: 8
		protected internal string mv_sFormName;

		// Token: 0x04000009 RID: 9
		protected internal string mv_sAssemblyName;

		// Token: 0x0400000A RID: 10
		protected internal string mv_sRoleName;

		// Token: 0x0400000B RID: 11
		protected internal int mv_iID;

		// Token: 0x0400000C RID: 12
		protected internal int mv_intShortCutKey;

		// Token: 0x0400000D RID: 13
		protected internal string mv_sInconPath;

		// Token: 0x0400000E RID: 14
		protected internal ImageList mv_objImgList;

		// Token: 0x0400000F RID: 15
		protected internal int mv_intImgIndex;

		// Token: 0x04000010 RID: 16
		protected internal string mv_sParameterList;
	}
}
