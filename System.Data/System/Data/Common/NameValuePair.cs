using System;
using System.Runtime.Serialization;

namespace System.Data.Common
{
	// Token: 0x02000308 RID: 776
	[Serializable]
	internal sealed class NameValuePair
	{
		// Token: 0x0600310F RID: 12559 RVA: 0x001316AC File Offset: 0x00130AAC
		internal NameValuePair(string name, string value, int length)
		{
			this._name = name;
			this._value = value;
			this._length = length;
		}

		// Token: 0x17000813 RID: 2067
		// (get) Token: 0x06003110 RID: 12560 RVA: 0x001316D4 File Offset: 0x00130AD4
		internal int Length
		{
			get
			{
				return this._length;
			}
		}

		// Token: 0x17000814 RID: 2068
		// (get) Token: 0x06003111 RID: 12561 RVA: 0x001316E8 File Offset: 0x00130AE8
		internal string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x17000815 RID: 2069
		// (get) Token: 0x06003112 RID: 12562 RVA: 0x001316FC File Offset: 0x00130AFC
		// (set) Token: 0x06003113 RID: 12563 RVA: 0x00131710 File Offset: 0x00130B10
		internal NameValuePair Next
		{
			get
			{
				return this._next;
			}
			set
			{
				if (this._next != null || value == null)
				{
					throw ADP.InternalError(ADP.InternalErrorCode.NameValuePairNext);
				}
				this._next = value;
			}
		}

		// Token: 0x17000816 RID: 2070
		// (get) Token: 0x06003114 RID: 12564 RVA: 0x00131738 File Offset: 0x00130B38
		internal string Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x04001D68 RID: 7528
		private readonly string _name;

		// Token: 0x04001D69 RID: 7529
		private readonly string _value;

		// Token: 0x04001D6A RID: 7530
		[OptionalField(VersionAdded = 2)]
		private readonly int _length;

		// Token: 0x04001D6B RID: 7531
		private NameValuePair _next;
	}
}
