using System;
using Aspose.Words.Properties;

namespace Aspose.Words.NS025
{
	// Token: 0x020002C2 RID: 706
	internal class c0000a9
	{
		// Token: 0x060018DD RID: 6365 RVA: 0x000743B4 File Offset: 0x000725B4
		internal c0000a9(enum0000a5 group, int id, string name, PropertyType type)
		{
			this.f000352 = group;
			this.f000012 = id;
			this.f000353 = name;
			this.f000354 = type;
		}

		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x060018DE RID: 6366 RVA: 0x000743DC File Offset: 0x000725DC
		internal object p000060
		{
			get
			{
				switch (this.f000354)
				{
				case PropertyType.Boolean:
					return false;
				case PropertyType.DateTime:
					return DateTime.MinValue;
				case PropertyType.Double:
					return 0.0;
				case PropertyType.Number:
					return 0;
				case PropertyType.String:
					return string.Empty;
				case PropertyType.StringArray:
					return new string[0];
				case PropertyType.ObjectArray:
					return new object[0];
				case PropertyType.Other:
					return null;
				default:
					throw new Exception(string.Intern("Unknown property type."));
				}
			}
		}

		// Token: 0x04001783 RID: 6019
		internal enum0000a5 f000352;

		// Token: 0x04001784 RID: 6020
		internal int f000012;

		// Token: 0x04001785 RID: 6021
		internal string f000353;

		// Token: 0x04001786 RID: 6022
		internal PropertyType f000354;
	}
}
