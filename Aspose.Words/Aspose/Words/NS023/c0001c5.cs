using System;
using System.Collections;
using System.IO;
using System.Reflection;
using Aspose.Words.Drawing;
using Aspose.Words.NS013;
using Aspose.Words.NS014;

namespace Aspose.Words.NS023
{
	// Token: 0x020002AF RID: 687
	internal class c0001c5
	{
		// Token: 0x0600180C RID: 6156 RVA: 0x0006D578 File Offset: 0x0006B778
		private c0001c5()
		{
		}

		// Token: 0x0600180E RID: 6158 RVA: 0x0006D598 File Offset: 0x0006B798
		internal static string m00067f(ShapeType p0)
		{
			return (string)c0001c5.p000136[p0];
		}

		// Token: 0x0600180F RID: 6159 RVA: 0x0006D5B0 File Offset: 0x0006B7B0
		internal static c0001be m000680(ShapeType p0)
		{
			c0001be c0001be;
			lock (c0001c5.f000943.SyncRoot)
			{
				c0001be = (c0001be)c0001c5.f000943[p0];
			}
			if (c0001be == null)
			{
				lock (c0001c5.f000943.SyncRoot)
				{
					if (c0001c5.f000943.ContainsKey(p0))
					{
						c0001be = (c0001be)c0001c5.f000943[p0];
					}
					else
					{
						c0001c5.f000943[p0] = null;
						string text = c0001c5.m00067f(p0);
						if (c0001c3.m00064e(text))
						{
							c0001be = c00019e.m00056d(new c0001c2(text));
							c0001c5.f000943[p0] = c0001be;
						}
					}
				}
			}
			return c0001be;
		}

		// Token: 0x06001810 RID: 6160 RVA: 0x0006D694 File Offset: 0x0006B894
		private static Hashtable m000681()
		{
			Hashtable result;
			using (Stream stream = c0001c3.m000648(Assembly.GetExecutingAssembly(), "Aspose.Words.Resources.ShapeTypes.txt"))
			{
				using (StreamReader streamReader = new StreamReader(stream))
				{
					Hashtable hashtable = new Hashtable(220);
					int num = -2;
					string value;
					while ((value = streamReader.ReadLine()) != null)
					{
						hashtable.Add((ShapeType)num, value);
						num++;
					}
					result = hashtable;
				}
			}
			return result;
		}

		// Token: 0x17000605 RID: 1541
		// (get) Token: 0x06001811 RID: 6161 RVA: 0x0006D71C File Offset: 0x0006B91C
		private static Hashtable p000136
		{
			get
			{
				if (c0001c5.f000941 == null)
				{
					lock (c0001c5.f000942)
					{
						if (c0001c5.f000941 == null)
						{
							c0001c5.f000941 = c0001c5.m000681();
						}
					}
				}
				return c0001c5.f000941;
			}
		}

		// Token: 0x040016D7 RID: 5847
		private static Hashtable f000941;

		// Token: 0x040016D8 RID: 5848
		private static readonly object f000942 = new object();

		// Token: 0x040016D9 RID: 5849
		private static readonly Hashtable f000943 = new Hashtable();
	}
}
