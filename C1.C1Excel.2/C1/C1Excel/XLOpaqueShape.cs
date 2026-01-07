using System;
using System.Collections;
using \u009C\u008E\u0004;

namespace C1.C1Excel
{
	// Token: 0x02000019 RID: 25
	public class XLOpaqueShape : XLShape
	{
		// Token: 0x06000154 RID: 340 RVA: 0x0000C1C0 File Offset: 0x000089C0
		internal XLOpaqueShape() : this(null)
		{
		}

		// Token: 0x06000155 RID: 341 RVA: 0x0000C1CC File Offset: 0x000089CC
		internal XLOpaqueShape(XLSheet sheet) : base(sheet)
		{
			this.\u0001 = new Hashtable();
			this.\u0003 = new Hashtable();
			this.\u0002 = \u0018\u008F\u0004.\u0001;
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000156 RID: 342 RVA: 0x0000C1F4 File Offset: 0x000089F4
		public override bool IsEmpty
		{
			get
			{
				return this.\u0001.Count == 0;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000157 RID: 343 RVA: 0x0000C204 File Offset: 0x00008A04
		internal Hashtable Properties
		{
			get
			{
				return this.\u0001;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000158 RID: 344 RVA: 0x0000C20C File Offset: 0x00008A0C
		internal override \u0018\u008F\u0004 ShapeType
		{
			get
			{
				return this.\u0002;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000159 RID: 345 RVA: 0x0000C214 File Offset: 0x00008A14
		internal override bool IsClientTextbox
		{
			get
			{
				\u0018\u008F\u0004 u0018_u008F_u = this.ShapeType;
				switch (u0018_u008F_u)
				{
				case \u0018\u008F\u0004.\u0002:
				case \u0018\u008F\u0004.\u0003:
					break;
				default:
					if (u0018_u008F_u != \u0018\u008F\u0004.\u0081\u0004)
					{
						return false;
					}
					break;
				}
				return true;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600015A RID: 346 RVA: 0x0000C244 File Offset: 0x00008A44
		// (set) Token: 0x0600015B RID: 347 RVA: 0x0000C24C File Offset: 0x00008A4C
		internal byte[] UDefPropData
		{
			get
			{
				return this.\u0004;
			}
			set
			{
				this.\u0004 = value;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x0600015C RID: 348 RVA: 0x0000C258 File Offset: 0x00008A58
		internal Hashtable SubTypes
		{
			get
			{
				return this.\u0003;
			}
		}

		// Token: 0x0600015D RID: 349 RVA: 0x0000C260 File Offset: 0x00008A60
		internal void \u001E\u0099\u0004(\u0018\u008F\u0004 type)
		{
			this.\u0002 = type;
		}

		// Token: 0x0600015E RID: 350 RVA: 0x0000C26C File Offset: 0x00008A6C
		protected internal override IDictionary ParseProperties(IDictionary properties)
		{
			Hashtable result = new Hashtable();
			this.\u0001.Clear();
			foreach (object obj in properties.Keys)
			{
				ushort num = (ushort)obj;
				this.\u0001.Add(num, properties[num]);
			}
			return result;
		}

		// Token: 0x0600015F RID: 351 RVA: 0x0000C2F0 File Offset: 0x00008AF0
		protected internal override void CreateProperties(IDictionary properties)
		{
			foreach (object obj in this.\u0001.Keys)
			{
				ushort num = (ushort)obj;
				properties.Add(num, this.\u0001[num]);
			}
		}

		// Token: 0x0400010A RID: 266
		private new Hashtable \u0001;

		// Token: 0x0400010B RID: 267
		private new \u0018\u008F\u0004 \u0002;

		// Token: 0x0400010C RID: 268
		private new Hashtable \u0003;

		// Token: 0x0400010D RID: 269
		private new byte[] \u0004;
	}
}
