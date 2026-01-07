using System;
using System.Collections;
using System.IO;
using Aspose.Words.Drawing;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS023;
using Aspose.Words.NS038;
using Aspose.Words.NS041;
using Aspose.Words.NS045;

namespace Aspose.Words.NS059
{
	// Token: 0x020004B3 RID: 1203
	internal class c00052a : i0001a4
	{
		// Token: 0x06002B82 RID: 11138 RVA: 0x000F6838 File Offset: 0x000F4A38
		internal c00052a(c000216 saveInfo, c000529 builder)
		{
			this.f001788 = saveInfo;
			this.f00012d = builder;
			this.f0018c9 = new c000368(this.f001788.f000ade.Styles);
		}

		// Token: 0x17000936 RID: 2358
		// (get) Token: 0x06002B83 RID: 11139 RVA: 0x000F6888 File Offset: 0x000F4A88
		internal Document p00001f
		{
			get
			{
				return this.f001788.f000ade;
			}
		}

		// Token: 0x17000937 RID: 2359
		// (get) Token: 0x06002B84 RID: 11140 RVA: 0x000F6898 File Offset: 0x000F4A98
		internal c000529 p000277
		{
			get
			{
				return this.f00012d;
			}
		}

		// Token: 0x06002B85 RID: 11141 RVA: 0x000F68A0 File Offset: 0x000F4AA0
		internal string m000a47(int p0)
		{
			return this.f0018c9.m000a47(p0);
		}

		// Token: 0x17000938 RID: 2360
		// (get) Token: 0x06002B86 RID: 11142 RVA: 0x000F68B0 File Offset: 0x000F4AB0
		internal MemoryStream p0003b2
		{
			get
			{
				if (this.f0018ca == null)
				{
					this.m000dc8();
				}
				return this.f0018ca;
			}
		}

		// Token: 0x06002B87 RID: 11143 RVA: 0x000F68C8 File Offset: 0x000F4AC8
		private void m000dc8()
		{
			c0001f5 c0001f = new c0001f5(Guid.Empty);
			foreach (object obj in this.f001788.f000ae2)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				string p = (string)dictionaryEntry.Key;
				c0001b9 p2 = (c0001b9)dictionaryEntry.Value;
				c0001f.p00016e.m000063(p, c00052a.m000dc9(p2));
			}
			if (c0001f.p00016e.Count > 0)
			{
				this.f0018ca = new MemoryStream();
				c0001f.m00024e(this.f0018ca);
			}
		}

		// Token: 0x06002B88 RID: 11144 RVA: 0x000F6980 File Offset: 0x000F4B80
		private static MemoryStream m000dc9(c0001b9 p0)
		{
			c0001f5 c0001f = new c0001f5(p0);
			MemoryStream memoryStream = new MemoryStream();
			c0001f.m00024e(memoryStream);
			memoryStream.Position = 0L;
			MemoryStream memoryStream2 = new MemoryStream();
			c0001c3.m00063b((uint)memoryStream.Length, memoryStream2);
			c0002c0.m0007a7(memoryStream, memoryStream2);
			return memoryStream2;
		}

		// Token: 0x17000939 RID: 2361
		// (get) Token: 0x06002B89 RID: 11145 RVA: 0x000F69C8 File Offset: 0x000F4BC8
		public c000216 p00012c
		{
			get
			{
				return this.f001788;
			}
		}

		// Token: 0x1700093A RID: 2362
		// (get) Token: 0x06002B8A RID: 11146 RVA: 0x000F69D0 File Offset: 0x000F4BD0
		public string p00012d
		{
			get
			{
				return "src";
			}
		}

		// Token: 0x1700093B RID: 2363
		// (get) Token: 0x06002B8B RID: 11147 RVA: 0x000F69D8 File Offset: 0x000F4BD8
		public string p00012e
		{
			get
			{
				return "o:href";
			}
		}

		// Token: 0x1700093C RID: 2364
		// (get) Token: 0x06002B8C RID: 11148 RVA: 0x000F69E0 File Offset: 0x000F4BE0
		ArrayList i0001a4.p0003b3
		{
			get
			{
				if (this.f0018cb == null)
				{
					this.f0018cb = new ArrayList();
				}
				return this.f0018cb;
			}
		}

		// Token: 0x06002B8D RID: 11149 RVA: 0x000F69FC File Offset: 0x000F4BFC
		string i0001a4.m0005ad(int p0)
		{
			if (this.f0018cd == null)
			{
				this.f0018cd = new Hashtable();
				foreach (object obj in this.p00001f.GetChildNodes(NodeType.Shape, true))
				{
					ShapeBase shapeBase = (ShapeBase)obj;
					string name = shapeBase.Name;
					if (name.StartsWith("_s"))
					{
						this.f0018cd.Add(c0002a1.m000896(name), name);
					}
				}
			}
			return this.f0018cd[p0] as string;
		}

		// Token: 0x1700093D RID: 2365
		// (get) Token: 0x06002B8E RID: 11150 RVA: 0x000F6AB0 File Offset: 0x000F4CB0
		// (set) Token: 0x06002B8F RID: 11151 RVA: 0x000F6AB8 File Offset: 0x000F4CB8
		public bool p00012b
		{
			get
			{
				return this.f00178d;
			}
			set
			{
				this.f00178d = value;
			}
		}

		// Token: 0x06002B90 RID: 11152 RVA: 0x000F6AC4 File Offset: 0x000F4CC4
		string i0001a4.m0005af(string p0)
		{
			return p0;
		}

		// Token: 0x06002B91 RID: 11153 RVA: 0x000F6AC8 File Offset: 0x000F4CC8
		string i0001a4.m0005ae(byte[] p0)
		{
			if (this.f000f87.ContainsKey(p0))
			{
				return (string)this.f000f87[p0];
			}
			enum0002b8 enum0002b = c0001c1.m000607(p0);
			byte[] p = p0;
			string p2;
			string p3;
			switch (enum0002b)
			{
			case enum0002b8.f000b99:
				p2 = "06";
				p3 = "emz";
				p = c0002a1.m000899(p0);
				break;
			case enum0002b8.f000741:
				p2 = "08";
				p3 = "wmz";
				p = c0002a1.m000899(p0);
				break;
			case enum0002b8.f000b9a:
				p2 = "0A";
				p3 = "pcz";
				p = c0002a1.m000897(p0);
				break;
			case enum0002b8.f000b9c:
				p2 = "02";
				p3 = "jpg";
				break;
			case enum0002b8.f000b9b:
				p2 = "03";
				p3 = "png";
				break;
			case enum0002b8.f000b9e:
				p2 = "01";
				p3 = "bmp";
				break;
			case enum0002b8.f000eae:
				p2 = "01";
				p3 = "gif";
				break;
			default:
				throw new InvalidOperationException(string.Intern("Unrecognized image type encountered during WordML export."));
			}
			string text = this.m000dca(p2, p3, p);
			this.f000f87.Add(p0, text);
			return text;
		}

		// Token: 0x06002B92 RID: 11154 RVA: 0x000F6BDC File Offset: 0x000F4DDC
		internal string m000dca(string p0, string p1, MemoryStream p2)
		{
			return this.m000dca(p0, p1, p2.ToArray());
		}

		// Token: 0x06002B93 RID: 11155 RVA: 0x000F6BEC File Offset: 0x000F4DEC
		private string m000dca(string p0, string p1, byte[] p2)
		{
			string arg = this.f0018cc.ToString("X6");
			this.f0018cc++;
			string text = string.Format("wordml://{0}{1}.{2}", p0, arg, p1);
			this.f00012d.m000708("w:binData");
			this.f00012d.m000a3a("w:name", text);
			this.f00012d.m000711(p2, 0, p2.Length);
			this.f00012d.m000709();
			return text;
		}

		// Token: 0x040022EA RID: 8938
		internal Hashtable f000f87 = new Hashtable();

		// Token: 0x040022EB RID: 8939
		private readonly c000216 f001788;

		// Token: 0x040022EC RID: 8940
		private readonly c000529 f00012d;

		// Token: 0x040022ED RID: 8941
		private readonly c000368 f0018c9;

		// Token: 0x040022EE RID: 8942
		private MemoryStream f0018ca;

		// Token: 0x040022EF RID: 8943
		private ArrayList f0018cb;

		// Token: 0x040022F0 RID: 8944
		private int f0018cc = 1;

		// Token: 0x040022F1 RID: 8945
		private Hashtable f0018cd;

		// Token: 0x040022F2 RID: 8946
		private bool f00178d;
	}
}
